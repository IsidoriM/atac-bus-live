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
    [RoutePrefix("PatrolView")]
    public class PatrolViewController : ApiController
    {
        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System")]
        [HttpGet, Route("PatrolViewGet/{PatrolID}")]
        public HttpResponseMessage PatrolViewGetAsync(int PatrolID)
        {
            try
            {
                string command = core.getUrl($"PatrolView/PatrolViewGet/{PatrolID.ToString()}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }

           
        }

        [Authorize(Roles = "Admin")]
        [HttpPost, Route("PatrolViewUpd")]
        public HttpResponseMessage PatrolViewUpdAsync(PatrolView Item)
        {
            try
            {
                StringContent parameter = core.Content<PatrolView>(Item);
                string command = core.getUrl("PatrolView/PatrolViewUpd");
                return this.CallPost(command, parameter);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }


            
        }

        [Authorize(Roles = "Admin")]
        [HttpGet, Route("PatrolViewDel/{PatrolViewID}")]
        public HttpResponseMessage PatrolViewDelAsync(int PatrolViewID)
        {
            try
            {
                string command = core.getUrl($"PatrolView/PatrolViewDel/{PatrolViewID.ToString()}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
            
        }

        [Authorize(Roles = "Admin, Operator")]
        [HttpGet, Route("PatrolViewSwp/{PatrolViewID1}/{PatrolViewID2}/{PatrolViewOrder1}/{PatrolViewOrder2}")]
        public HttpResponseMessage PatrolViewSwpAsync(int PatrolViewID1, int PatrolViewID2, int PatrolViewOrder1, int PatrolViewOrder2)
        {
            

            try
            {
                string command = core.getUrl($"PatrolView/PatrolViewSwp/{PatrolViewID1.ToString()}/{PatrolViewID2.ToString()}/{PatrolViewOrder1.ToString()}/{PatrolViewOrder2.ToString()}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
        }
    }
}