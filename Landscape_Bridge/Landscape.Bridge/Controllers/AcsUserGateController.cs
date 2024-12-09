using Landscape.DB.BLL;
using Landscape.DB.DAL;
using Landscape.DB.DML;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Linq;
using CallBridge;
using corespace;
using System.Threading.Tasks;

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
            string command = core.getUrl($"AcsUserGate/AcsUserGateGet/{AcsUserID.ToString()}/{AcsBadgeID.ToString()}/{AcsBadgeCode}/{AcsBadgeSN}");
            return bridge.CallGet(command);
        }

        [Authorize(Roles = "System")]
        [HttpGet, Route("AcsUserGatePmlGet/{DeviceParentID}")]
        public HttpResponseMessage AcsUserGatePmlGetAsync(int DeviceParentID)
        {
            string command = core.getUrl($"AcsUserGate/AcsUserGatePmlGet/{DeviceParentID.ToString()}");
            return bridge.CallGet(command);
        }
    }
}
