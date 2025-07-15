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
using Landscape.Server;
using CallBridge;
using corespace;
using Newtonsoft.Json;
using System.Web.Helpers;

namespace Landscape.WebSite.Controllers
{
	[RoutePrefix("Command")]
	public class CommandController : ApiController
	{
        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System")]
        [HttpGet, Route("GetLastUpdate/{PmlDeviceID}")]
        public HttpResponseMessage GetLastUpdate(int PmlDeviceID)
        {
            try
            {
                return this.CallGet(core.getUrl($"Command/GetLastUpdate/{PmlDeviceID}"));
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }

            
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System")]
		[HttpGet, Route("CommandGet/{CommandID}/{PmlDeviceID}")]
		public HttpResponseMessage CommandGet(int CommandID, int PmlDeviceID)
		{
			
            try
            {
                return this.CallGet(core.getUrl($"Command/CommandGet/{CommandID}/{PmlDeviceID}"));
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }

        }

        [Authorize(Roles = "Admin, AcsOperator, Operator, System, ReadOnly")]
        [HttpPost, Route("CommandAdd")]
        public HttpResponseMessage CommandAdd(Command Item)
        {
            try
            {
                string content;
                CommandResult cmdResult;
                HttpResponseMessage response = null;

                Item.CommandUserID = Global.GetCurrentUserID(this);
                Item.RoleID = Global.GetCurrentRoleID(this);
                response = this.CallPost(core.getUrl($"Command/CommandAdd"), core.Content<Command>(Item));
                
                content = response.Content.ReadAsStringAsync().Result;
                cmdResult = JsonConvert.DeserializeObject<CommandResult>(content);

                Item.CommandID = cmdResult.CommandID;
                Item.CommandPmlDeviceID = cmdResult.PmlDeviceID;

                EventsHub.NotifyCommand(Item);

                return response;

            }

           

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
        }

        [Authorize(Roles = "System")]
        [HttpPost, Route("CommandAddBySystem")]
        public HttpResponseMessage CommandAddBySystem(Command Item)
        {
           try
            {
                string content;
                CommandResult cmdResult;
                HttpResponseMessage response = null;

                Item.CommandUserID = Global.GetCurrentUserID(this);
                Item.RoleID = Global.GetCurrentRoleID(this);
                response = this.CallPost(core.getUrl($"Command/CommandAddBySystem"), core.Content<Command>(Item));
                
                content = response.Content.ReadAsStringAsync().Result;
                cmdResult = JsonConvert.DeserializeObject<CommandResult>(content);

                Item.CommandID = cmdResult.CommandID;
                Item.CommandPmlDeviceID = cmdResult.PmlDeviceID;

                EventsHub.NotifyCommand(Item);

                return response;

            }
            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator, System")]
        [HttpPost, Route("CommandClose")]
        public HttpResponseMessage CommandClose(Command Item)
        {
            try
            {
                if (Item.RoleID == (int)Const.UserRoles.ReadOnly && !Global.EnableReadOnlyRoleCommands)
                    return Request.CreateResponse(HttpStatusCode.Unauthorized);

                EventsHub.NotifyCloseCommand(Item);
                return Request.CreateResponse(HttpStatusCode.OK);
            }
            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }

        }

	}
}