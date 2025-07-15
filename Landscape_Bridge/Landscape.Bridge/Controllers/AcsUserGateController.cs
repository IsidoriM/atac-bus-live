using CallBridge;
using CallingClasses;
using corespace;
using Landscape.DB.BLL;
using Landscape.DB.DAL;
using Landscape.DB.DML;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;

namespace Landscape.Server.Controllers
{
    [RoutePrefix("AcsUserGate")]
    public class AcsUserGateController : ApiController
    {
        [Authorize(Roles = "Admin, AcsOperator, Operator, System")]
        [HttpGet, Route("AcsUserGateGet/{AcsUserID}/{AcsBadgeID}/{AcsBadgeCode}/{AcsBadgeSN}")]
        //[HttpGet, Route("AcsUserGateGet/{AcsUserID}/{AcsBadgeID}/{AcsBadgeCode}/{AcsBadgeSN}/{PageNumber}/{PageSize}")]
        public HttpResponseMessage AcsUserGateGetAsync(int AcsUserID, int AcsBadgeID, string AcsBadgeCode, string AcsBadgeSN/*, int PageNumber, int PageSize*/)
        {
           
            try
            {
                string command = core.getUrl($"AcsUserGate/AcsUserGateGet/{AcsUserID.ToString()}/{AcsBadgeID.ToString()}/{AcsBadgeCode}/{AcsBadgeSN}");
                return this.CallGet(command);

            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
        }

        [Authorize(Roles = "System")]
        [HttpGet, Route("AcsUserGatePmlGet/{DeviceParentID}")]
        public HttpResponseMessage AcsUserGatePmlGetAsync(int DeviceParentID)
        {
            

            try
            {
                string command = core.getUrl($"AcsUserGate/AcsUserGatePmlGet/{DeviceParentID.ToString()}");
                return this.CallGet(command);

            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
        }
    }
}
