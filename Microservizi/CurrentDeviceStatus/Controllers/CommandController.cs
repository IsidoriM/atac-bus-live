using System;
using System.Web;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Data.SqlClient;
using System.Collections.Generic;
using System.Collections.Concurrent;

using Landscape.DB.BLL;
using Landscape.DB.DML;
using Landscape.DB.DAL;
using Landscape.LogController;

namespace Landscape.CurrentDeviceStatus.Controllers
{
    [RoutePrefix("Command")]
    public class CommandController : ApiController
    {
        static ConcurrentDictionary<int, DateTime?> PmlLastUpdate = new ConcurrentDictionary<int, DateTime?>();

        DateTime? GetPmlLastUpdate(int PmlDeviceID)
        {
            DateTime? LastUpdate = null;
            PmlLastUpdate.TryGetValue(PmlDeviceID, out LastUpdate);
            return LastUpdate;
        }

        public static void SetPmlLastUpdate(int PmlDeviceID)
        {
            DateTime now = DateTime.Now;
            PmlLastUpdate.AddOrUpdate(PmlDeviceID, now, (key, old) => now);
        }

        void AddPmlLastUpdateIfEmpty(int PmlDeviceID)
        {
            if (PmlDeviceID > 0 && !PmlLastUpdate.ContainsKey(PmlDeviceID))
                SetPmlLastUpdate(PmlDeviceID);
        }

        [HttpGet, Route("GetLastUpdate/{PmlDeviceID}")]
        public HttpResponseMessage GetLastUpdate(int PmlDeviceID)
        {
            try
            {
                AddPmlLastUpdateIfEmpty(PmlDeviceID);
                return Request.CreateResponse(HttpStatusCode.OK, GetPmlLastUpdate(PmlDeviceID));
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }

        }

        [HttpGet, Route("CommandGet/{CommandID}/{PmlDeviceID}")]
        public HttpResponseMessage CommandGet(int CommandID, int PmlDeviceID)
        {
            try
            {
                List<Command> result;
                Command_BLL command_bll = new Command_BLL();
                result = command_bll.CommandGet(CommandID, PmlDeviceID);
                command_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }
        }

        public static CommandResult CommandRun(Command Item, int UserID)
        {
            Int32 result;
            Int32 PmlDeviceID = -1;
            CommandResult cmdResult = new CommandResult();
            Command_BLL command_bll = new Command_BLL();

            Item.Direct = true;
            Item.CommandDate = DateTime.Now;
            result = command_bll.CommandAdd(UserID, Item, ref PmlDeviceID);
            command_bll.CloseConnection();

            cmdResult.PmlDeviceID = PmlDeviceID;
            cmdResult.CommandID = new Random().Next(1, 1000000);

            //EventsHub.NotifyCommand(Item); // lo fa il Bridge

            return cmdResult;
        }

        [HttpPost, Route("CommandAdd")]
        public HttpResponseMessage CommandAdd(Command Item)
        {
            try
            {
                if (Item.RoleID == (int)Const.UserRoles.ReadOnly && !Global.EnableReadOnlyRoleCommands)
                    return Request.CreateResponse(HttpStatusCode.Unauthorized);

                CommandResult cmdResult = new CommandResult();
                cmdResult = CommandRun(Item, Item.CommandUserID);

                return Request.CreateResponse(HttpStatusCode.OK, cmdResult);
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }
        }

        [HttpPost, Route("CommandAddBySystem")]
        public HttpResponseMessage CommandAddBySystem(Command Item)
        {
            try
            {
                CommandResult cmdResult = new CommandResult();
                cmdResult = CommandRun(Item, Item.CommandUserID);
                return Request.CreateResponse(HttpStatusCode.OK, cmdResult);
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }
        }
    }
}