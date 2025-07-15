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
    [RoutePrefix("Patrol")]
    public class PatrolController : ApiController
    {
        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System")]
        [HttpGet, Route("PatrolGet/{PageNumber}/{PageSize}")]
        public HttpResponseMessage PatrolGetAsync(int PageNumber, int PageSize)
        {
            try
            {
                string command = core.getUrl($"Patrol/PatrolGet/{PageNumber.ToString()}/{PageSize.ToString()}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }

           
        }

        [Authorize(Roles = "Admin")]
        [HttpPost, Route("PatrolUpd")]
        public HttpResponseMessage PatrolUpdAsync(Patrol Item)
        {
            try
            {
                StringContent parameter = core.Content<Patrol>(Item);
                string command = core.getUrl("Patrol/PatrolUpd");
                return this.CallPost(command, parameter);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }

           
        }

        [Authorize(Roles = "Admin")]
        [HttpGet, Route("PatrolDel/{PatrolID}")]
        public HttpResponseMessage PatrolDelAsync(int PatrolID)
        {
            

            try
            {
                string command = core.getUrl($"Patrol/PatrolDel/{PatrolID.ToString()}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
        }
    }
}