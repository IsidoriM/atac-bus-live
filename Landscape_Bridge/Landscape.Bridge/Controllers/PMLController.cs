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
    [RoutePrefix("PML")]
    public class PMLController : ApiController
    {
        [CustomAuthorize]
        [HttpGet, Route("Alive/{DeviceID}")]
        public HttpResponseMessage AliveAsync(int DeviceID)
        {
            try
            {
                string command = core.getUrl($"PML/Alive/{DeviceID.ToString()}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }

            
        }

        [CustomAuthorize]
        [HttpGet, Route("PmlParent/{DeviceID}")]
        public HttpResponseMessage PmlParentAsync(int DeviceID)
        {
            try
            {
                string command = core.getUrl($"PML/PmlParent/{DeviceID.ToString()}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }

           
        }
    }
}