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
    [RoutePrefix("View")]
    public class ViewController : ApiController
    {
        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System")]
        [HttpGet, Route("ViewGet/{ViewID}/{PageNumber}/{PageSize}/{ViewName}/{Patrol}")]
        public HttpResponseMessage ViewGet(int ViewID, int PageNumber, int PageSize, String ViewName, int Patrol)
        {
            try
            {
                return this.CallGet(core.getUrl($"Streaming/ViewGet/{ViewID}/{PageNumber}/{PageSize}/{ViewName}/{Patrol}"));
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
            
        }

        [Authorize(Roles = "Admin, Operator")]
        [HttpPost, Route("ViewUpd")]
        public HttpResponseMessage ViewUpd(View Item)
        {
            try
            {
                return this.CallPost(core.getUrl($"Streaming/ViewUpd"), core.Content<View>(Item));
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
           
        }

        [Authorize(Roles = "Admin, Operator")]
        [HttpGet, Route("ViewDel/{ViewID}")]
        public HttpResponseMessage ViewDel(int ViewID)
        {
            try
            {
                return this.CallGet(core.getUrl($"Streaming/ViewDel/{ViewID}"));
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }

        }
    }
}