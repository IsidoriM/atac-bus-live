using System;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.BLL;
using Landscape.DB.DML;
using Landscape.DB.DAL;
using CallBridge;
using corespace;
using System.Threading.Tasks;
using Landscape.Bridge.Helpers;

namespace Landscape.Server.Controllers
{
    [RoutePrefix("Config")]
    public class ConfigController : ApiController
    {
        [Authorize(Roles = "Admin, System")]
        [HttpGet, Route("ConfigGet/{ConfigID}/{ConfigIDMin}/{ConfigIDMax}")]
        public HttpResponseMessage ConfigGetAsync(int ConfigID, int ConfigIDMin, int ConfigIDMax)
        {
            try
            {
                string command = core.getUrl($"Config/ConfigGet/{ConfigID.ToString()}/{ConfigIDMin.ToString()}/{ConfigIDMax.ToString()}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }

           
        }

        [Authorize(Roles = "Admin, System")]
        [HttpGet, Route("ConfigGetByName/{ConfigName}")]
        public HttpResponseMessage ConfigGetByNameAsync(String ConfigName)
        {
            try
            {
                string command = core.getUrl($"Config/ConfigGetByName/{ConfigName}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }

            
        }

        [CustomAuthorize]
        [HttpPost, Route("ConfigUpd")]
        public HttpResponseMessage ConfigUpdAsync(Config Item)
        {
            try
            {
                try
                {
                    StringContent parameter = core.Content<Config>(Item);
                    string command = core.getUrl("Config/ConfigUpd");
                    return this.CallPost(command, parameter);
                }

                catch (Exception e)
                {
                    return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
                }

                
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
            
        }
    }
}