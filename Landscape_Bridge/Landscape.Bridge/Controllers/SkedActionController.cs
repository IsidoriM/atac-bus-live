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
    [RoutePrefix("SkedAction")]
    public class SkedActionController : ApiController
    {
        [Authorize(Roles = "Admin, Operator, ReadOnly, System")]
        [HttpGet, Route("SkedActionGet/{SkedActionID}/{SkedActionJobID}/{PageNumber}/{PageSize}")]
        public HttpResponseMessage SkedActionGetAsync(int SkedActionID, int SkedActionJobID, int PageNumber, int PageSize)
        {
            try
            {
                string command = core.getUrl($"SkedAction/SkedActionGet/{SkedActionID.ToString()}/{SkedActionJobID.ToString()}/{PageNumber.ToString()}/{PageSize.ToString()}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
        }

        [Authorize(Roles = "Admin, Operator")]
        [HttpPost, Route("SkedActionUpd")]
        public HttpResponseMessage SkedActionUpdAsync(SkedAction Item)
        {
            try
            {
                StringContent parameter = core.Content<SkedAction>(Item);
                string command = core.getUrl("SkedAction/SkedActionUpd");
                return this.CallPost(command, parameter);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
        }

        [Authorize(Roles = "Admin, Operator")]
        [HttpGet, Route("SkedActionDel/{SkedActionID}")]
        public HttpResponseMessage SkedActionDelAsync(int SkedActionID)
        {
            try
            {
                string command = core.getUrl($"SkedAction/SkedActionDel/{SkedActionID.ToString()}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
        }
    }
}