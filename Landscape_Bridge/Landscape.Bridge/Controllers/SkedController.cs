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
    [RoutePrefix("Sked")]
    public class SkedController : ApiController
    {
        [CustomAuthorize]
        [HttpPost, Route("SkedUpd")]
        public HttpResponseMessage SkedUpdAsync(Sked Item)
        {
            try
            {
                StringContent parameter = core.Content<Sked>(Item);
                string command = core.getUrl("Sked/SkedUpd");
                return this.CallPost(command, parameter);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
        }

        [CustomAuthorize]
        [HttpPost, Route("SkedCloneDay")]
        public HttpResponseMessage SkedCloneDayAsync(SkedCloneDay Item)
        {
            try
            {
                StringContent parameter = core.Content<SkedCloneDay>(Item);
                string command = core.getUrl("Sked/SkedCloneDay");
                return this.CallPost(command, parameter);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
        }

        [CustomAuthorize]
        [HttpGet, Route("SkedDel/{SkedID}/{SkedDate}")]
        public HttpResponseMessage SkedDelAsync(int SkedID, String SkedDate)
        {
            try
            {
                string command = core.getUrl($"Sked/SkedDel/{SkedID.ToString()}/{SkedDate}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
        }
    }
}
