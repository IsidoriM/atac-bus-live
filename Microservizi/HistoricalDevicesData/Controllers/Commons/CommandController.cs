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

namespace Landscape.HistoricalDevicesData.Controllers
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
            AddPmlLastUpdateIfEmpty(PmlDeviceID);
            return Request.CreateResponse(HttpStatusCode.OK, GetPmlLastUpdate(PmlDeviceID));
        }

        // [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System")]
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
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL Command.CommandGet: " + e.Message, "CommandGet", "Command", "Landscape.HistoricalDevicesData", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR Command.CommandGet: " + e.Message, "CommandGet", "Command", "Landscape.HistoricalDevicesData", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

        public static CommandResult CommandRun(Command Item, int UserID)
        {
            Int32 result;
            Int32 PmlDeviceID = -1;
            CommandResult cmdResult = new CommandResult();
            Command_BLL command_bll = new Command_BLL();

            Item.Direct = true; // temporaneo: decidere se serve la tabella dei comandi

            Item.CommandDate = DateTime.Now;
            result = command_bll.CommandAdd(UserID, Item, ref PmlDeviceID);
            command_bll.CloseConnection();
            cmdResult.PmlDeviceID = PmlDeviceID;

            if (Item.Direct)
                result = new Random().Next(1, 1000000);

            Item.CommandID = result;
            Item.CommandPmlDeviceID = PmlDeviceID;
            EventsHub.NotifyCommand(Item);

            cmdResult.CommandID = result;

            return cmdResult;
        }

        [HttpPost, Route("CommandAdd")]
        public HttpResponseMessage CommandAdd(Command Item)
        {
            try
            {
                if (Global.GetCurrentRoleID(this) == (int)Const.UserRoles.ReadOnly && !Global.EnableReadOnlyRoleCommands)
                    return Request.CreateResponse(HttpStatusCode.Unauthorized);

                CommandResult cmdResult = new CommandResult();
                int UserID = Global.GetCurrentUserID(this);
                cmdResult = CommandRun(Item, UserID);

                return Request.CreateResponse(HttpStatusCode.OK, cmdResult);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL Command.CommandUpd: " + e.Message, "CommandAdd", "Command", "Landscape.HistoricalDevicesData", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR Command.CommandUpd: " + e.Message, "CommandAdd", "Command", "Landscape.HistoricalDevicesData", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

        [HttpPost, Route("CommandAddBySystem")]
        public HttpResponseMessage CommandAddBySystem(Command Item)
        {
            try
            {
                CommandResult cmdResult = new CommandResult();
                //int UserID = Global.GetCurrentUserID(this);
                cmdResult = CommandRun(Item, Item.CommandUserID);

                return Request.CreateResponse(HttpStatusCode.OK, cmdResult);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL Command.CommandUpd: " + e.Message, "CommandAddBySystem", "Command", "Landscape.HistoricalDevicesData", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR Command.CommandUpd: " + e.Message, "CommandAddBySystem", "Command", "Landscape.HistoricalDevicesData", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

        [HttpPost, Route("CommandClose")]
        public HttpResponseMessage CommandClose(Command Item)
        {
            try
            {
                if (Global.GetCurrentRoleID(this) == (int)Const.UserRoles.ReadOnly && !Global.EnableReadOnlyRoleCommands)
                    return Request.CreateResponse(HttpStatusCode.Unauthorized);

                EventsHub.NotifyCloseCommand(Item);
                return Request.CreateResponse(HttpStatusCode.OK);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL Command.CommandClose: " + e.Message, "CommandClose", "Command", "Landscape.HistoricalDevicesData", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR Command.CommandClose: " + e.Message, "CommandClose", "Command", "Landscape.HistoricalDevicesData", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }


    }
}