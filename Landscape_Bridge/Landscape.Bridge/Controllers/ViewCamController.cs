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

namespace Landscape.Server.Controllers
{
    [RoutePrefix("ViewCam")]
    public class ViewCamController : ApiController
    {
        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System")]
        [HttpGet, Route("ViewCamGet/{ViewID}")]
        public HttpResponseMessage ViewCamGet(int ViewID)
        {
            try
            {
                return this.CallGet(core.getUrl($"Streaming/ViewCamGet/{ViewID}"));
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
        }

        [Authorize(Roles = "Admin, Operator")]
        [HttpPost, Route("ViewCamUpd")]
        public HttpResponseMessage ViewCamUpd(ViewCam Item)
        {
            try
            {
                return this.CallPost(core.getUrl($"Streaming/ViewUpd"), core.Content<ViewCam>(Item));
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
        }

        [Authorize(Roles = "Admin, Operator")]
        [HttpGet, Route("ViewCamDel/{ViewCamID}")]
        public HttpResponseMessage ViewCamDel(int ViewCamID)
        {
            try
            {
                return this.CallGet(core.getUrl($"Streaming/ViewCamDel/{ViewCamID}"));
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
        }
    }
}