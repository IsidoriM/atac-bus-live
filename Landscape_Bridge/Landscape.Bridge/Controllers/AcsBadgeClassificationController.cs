using CallBridge;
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
using System.Web;
using System.Web.Http;

namespace Landscape.Server.Controllers
{
    [RoutePrefix("AcsBadgeClassification")]
    public class AcsBadgeClassificationController : ApiController
    {
        [Authorize(Roles = "Admin, AcsOperator, Operator")]
        [HttpGet, Route("AcsBadgeClassificationGet/{AcsBadgeClassificationID}/{AcsBadgeClassificationName}/{PageNumber}/{PageSize}")]
        public HttpResponseMessage AcsBadgeClassificationGet(int AcsBadgeClassificationID, string AcsBadgeClassificationName,  int PageNumber, int PageSize)
        {
            try
            {
                int UserID = Global.GetCurrentUserID(this);
                string command = core.getUrl($"AcsBadgeClassification/AcsBadgeClassificationGet/{AcsBadgeClassificationID.ToString()}/{AcsBadgeClassificationName}/{PageNumber.ToString()}/{PageSize.ToString()}/{UserID.ToString()}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }

            
        }

        [Authorize(Roles = "Admin")]
        [HttpGet, Route("AcsUserBadgeClassificationGet/{UserID}")]
        public HttpResponseMessage AcsUserBadgeClassificationGetAsync(int UserID)
        {
            try
            {
                string command = core.getUrl($"AcsBadgeClassification/AcsUserBadgeClassificationGet/{UserID.ToString()}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
            
        }
    }
}