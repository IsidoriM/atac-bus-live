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
using Landscape.Bridge.Helpers;

namespace Landscape.Server.Controllers
{
    [RoutePrefix("AcsUserGate")]
    public class AcsUserGateController : ApiController
    {
        [CustomAuthorize]
        [HttpGet, Route("AcsUserGateGet/{AcsUserID}/{AcsBadgeID}/{AcsBadgeCode}/{AcsBadgeSN}")]
        //[HttpGet, Route("AcsUserGateGet/{AcsUserID}/{AcsBadgeID}/{AcsBadgeCode}/{AcsBadgeSN}/{PageNumber}/{PageSize}")]
        public HttpResponseMessage AcsUserGateGetAsync(int AcsUserID, int AcsBadgeID, string AcsBadgeCode, string AcsBadgeSN/*, int PageNumber, int PageSize*/)
        {
            string command = core.getUrl($"AcsUserGate/AcsUserGateGet/{AcsUserID.ToString()}/{AcsBadgeID.ToString()}/{AcsBadgeCode}/{AcsBadgeSN}");
            return this.CallGet(command);
        }

        [CustomAuthorize]
        [HttpGet, Route("AcsUserGatePmlGet/{DeviceParentID}")]
        public HttpResponseMessage AcsUserGatePmlGetAsync(int DeviceParentID)
        {
            string command = core.getUrl($"AcsUserGate/AcsUserGatePmlGet/{DeviceParentID.ToString()}");
            return this.CallGet(command);
        }
    }
}
