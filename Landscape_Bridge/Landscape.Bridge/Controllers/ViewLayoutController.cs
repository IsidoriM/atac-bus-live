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
    [RoutePrefix("ViewLayout")]
    public class ViewLayoutController : ApiController
    {
        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System")]
        [HttpGet, Route("ViewLayoutGet/{ViewLayoutID}/{ViewLayoutName}/{PageNumber}/{PageSize}")]
        public HttpResponseMessage ViewLayoutGetAsync(int ViewLayoutID, String ViewLayoutName, int PageNumber, int PageSize)
        {
            try
            {
                string command = core.getUrl($"ViewLayout/ViewLayoutGet/{ViewLayoutID.ToString()}/{ViewLayoutName}/{PageNumber.ToString()}/{PageSize.ToString()}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }

            
        }
    }
}