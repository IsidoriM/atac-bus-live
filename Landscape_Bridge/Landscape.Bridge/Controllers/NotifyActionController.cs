using System;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Data.SqlClient;
using System.Collections.Generic;
using Landscape.Bridge.Helpers;
using Landscape.DB.BLL;
using Landscape.DB.DML;
using Landscape.DB.DAL;
using CallBridge;
using corespace;
using System.Threading.Tasks;

namespace Landscape.Server.Controllers
{
    [RoutePrefix("NotifyAction")]
    public class NotifyActionController : ApiController
    {
        [CustomAuthorize]
        [HttpGet, Route("NotifyActionGet")]
        public HttpResponseMessage NotifyActionGetAsync()
        {
            try
            {
                string command = core.getUrl($"NotifyAction/NotifyActionGet");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
           
        }

        [CustomAuthorize]
        [HttpGet, Route("NotifyActionLevelGet/{NotifyLevelID}")]
        public HttpResponseMessage NotifyActionLevelGetAsync(int NotifyLevelID)
        {
            try
            {
                string command = core.getUrl($"NotifyAction/NotifyActionLevelGet/{NotifyLevelID.ToString()}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }

           
        }

        [CustomAuthorize]
        [HttpPost, Route("NotifyActionLevelUpd")]
        public HttpResponseMessage NotifyActionLevelUpdAsync(NotifyActionLevelParam Params)
        {

            try
            {
                StringContent parameter = core.Content<NotifyActionLevelParam>(Params);
                string command = core.getUrl("NotifyAction/NotifyActionLevelUpd");
                return this.CallPost(command, parameter);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }


            
        }
    }
}