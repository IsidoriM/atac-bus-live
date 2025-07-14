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

namespace Landscape.Server.Controllers
{
    [RoutePrefix("ViewLayoutRect")]
    public class ViewLayoutRectController : ApiController
    {
        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System")]
        [HttpGet, Route("ViewLayoutRectGet/{ViewLayoutRectID}")]
        public HttpResponseMessage ViewLayoutRectGetAsync(int ViewLayoutRectID)
        {
            try
            {
                string command = core.getUrl($"ViewLayoutRect/ViewLayoutRectGet/{ViewLayoutRectID.ToString()}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
            
        }

    }
}