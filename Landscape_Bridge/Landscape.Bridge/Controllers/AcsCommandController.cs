using CallBridge;
using corespace;
using Landscape.DB.BLL;
using Landscape.DB.DAL;
using Landscape.DB.DML;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.UI.WebControls.WebParts;
using Landscape.Bridge.Helpers;


namespace Landscape.Server.Controllers
{
    [RoutePrefix("AcsCommand")]
    public class AcsCommandController : ApiController
    {
        [CustomAuthorize]
        [HttpGet, Route("AcsCommandGet/{Param}")]
        public HttpResponseMessage AcsCommandGetAsync(int Param)
        {
            try
            {
                string command = core.getUrl($"AcsCommand/AcsCommandGet/{Param.ToString()}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }

            

        }

        [CustomAuthorize]
        [HttpGet, Route("AcsCommandDel/{AcsCommandID}")]
        public HttpResponseMessage AcsCommandDelAsync(int AcsCommandID)
        {
           
            try
            {
                string command = core.getUrl($"AcsCommand/AcsCommandDel/{AcsCommandID.ToString()}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }

        }


    }
}
