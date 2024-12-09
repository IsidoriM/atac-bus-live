using System;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.BLL;
using Landscape.DB.DML;
using Landscape.DB.DAL;
using System.Linq;
using corespace;
using CallBridge;
using System.Threading.Tasks;
using System.Web.UI.WebControls.WebParts;
using CallingClasses;

namespace Landscape.Server.Controllers
{
    [RoutePrefix("AcsAccess")]
    public class AcsAccessController : ApiController
    {
        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System")]
        [HttpPost, Route("AcsAccessGet")]
        public HttpResponseMessage AcsAccessGet(AcsAccessGetParam Param)
        {
            acsAccess acsParam = new acsAccess()
            {
                param = Param,
                UserID = Global.GetCurrentUserID(this),
            };
            StringContent parameter = core.Content<acsAccess>(acsParam);
            string command = core.getUrl("AcsAccess/AcsAccessGet");
            return bridge.CallPost(command, parameter);
        }

        [Authorize(Roles = "System")]
        [HttpGet, Route("AcsAuthActiveGateGet/{PmlDeviceID}")]
        public HttpResponseMessage AcsAuthActiveGateGet(int PmlDeviceID)
        {
            string command = core.getUrl($"AcsAccess/AcsAuthActiveGateGet/{PmlDeviceID.ToString()}");
            return bridge.CallGet(command);
        }

        [Authorize(Roles = "System")]
        [HttpGet, Route("AcsAccessAuthGet/{DeviceID}/{GroupID}/{AcsBadgeCode}/{AcsAccessNotes}/{SkipInsert}")]
        public HttpResponseMessage AcsAccessAuthGet(int DeviceID, String GroupID, String AcsBadgeCode, String AcsAccessNotes, int SkipInsert)
        {
            string command = core.getUrl($"AcsAccess/AcsAccessAuthGet/{DeviceID.ToString()}/{GroupID}/{AcsBadgeCode}/{AcsAccessNotes}/{SkipInsert.ToString()}");
            return bridge.CallGet(command);
        }

        [Authorize(Roles = "System")]
        [HttpPost, Route("AcsAccessAdd")]
        public HttpResponseMessage AcsAccessAdd(AcsAccessAdd Item)
        {
            StringContent parameter = core.Content<AcsAccessAdd>(Item);
            string command = core.getUrl("AcsAccess/AcsAccessAdd");
            return bridge.CallPost(command, parameter);
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System")]
        [HttpGet, Route("AcsEventGet")]
        public HttpResponseMessage AcsEventGet()
        {
            string command = core.getUrl($"AcsAccess/AcsEventGet");
            return bridge.CallGet(command);
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator")]
        [HttpPost, Route("AcsAreaAccessGet")]
        public HttpResponseMessage AcsAreaAccessGet(AcsAreaAccessGetParam Param)
        {
            acsAccessGet acsParam = new acsAccessGet()
            {
                param = Param,
                UserID = Global.GetCurrentUserID(this),
            };
            StringContent parameter = core.Content<acsAccessGet>(acsParam);
            string command = core.getUrl("AcsAccess/AcsAreaAccessGet");
            return bridge.CallPost(command, parameter);

        }
    }
}