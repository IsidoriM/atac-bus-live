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
    [RoutePrefix("Procedure")]
    public class ProcedureController : ApiController
    {
        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System")]
        [HttpGet, Route("ProcedureGet/{ProcedureID}/{ProcedureDeviceID}/{ProcedureDeviceTypeID}/" +
                        "{ProcedureDeviceModelID}/{ProcedureMultiAttribStateID}/" +
                        "{PageNumber}/{PageSize}/{ProcedureName}/{ProcedureDescr}")]

        public HttpResponseMessage ProcedureGetAsync(int ProcedureID,
                                                int ProcedureDeviceID,
                                                int ProcedureDeviceTypeID,
                                                int ProcedureDeviceModelID,
                                                int ProcedureMultiAttribStateID,
                                                int PageNumber,
                                                int PageSize,
                                                String ProcedureName,
                                                String ProcedureDescr)
        {
            int UserID = Global.GetCurrentUserID(this);
            string command = core.getUrl($"Procedure/ProcedureGet/{ProcedureID.ToString()}/{ProcedureDeviceID.ToString()}/{ProcedureDeviceTypeID.ToString()}/" +
                        $"{ProcedureDeviceModelID.ToString()}/{ProcedureMultiAttribStateID.ToString()}/" +
                        $"{PageNumber.ToString()}/{PageSize.ToString()}/{ProcedureName}/{ProcedureDescr}/{UserID.ToString()}");
            return bridge.CallGet(command);
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System")]
        [HttpGet, Route("ProcedureAlarmGet/{DeviceID}/{MultiAttribStateID}")]
        public HttpResponseMessage ProcedureAlarmGetAsync(int DeviceID, int MultiAttribStateID)
        {
            string command = core.getUrl($"Procedure/ProcedureAlarmGet/{DeviceID.ToString()}/{MultiAttribStateID.ToString()}");
            return bridge.CallGet(command);
        }

        [Authorize(Roles = "Admin, Operator")]
        [HttpPost, Route("ProcedureUpd")]
        public HttpResponseMessage ProcedureUpdAsync(Procedure Item)
        {
            StringContent parameter = core.Content<Procedure>(Item);
            string command = core.getUrl("Procedure/ProcedureUpd");
            return bridge.CallPost(command, parameter);
        }

        [Authorize(Roles = "Admin, Operator")]
        [HttpGet, Route("ProcedureDel/{ProcedureID}")]
        public HttpResponseMessage ProcedureDelAsync(int ProcedureID)
        {
            string command = core.getUrl($"Procedure/ProcedureDel/{ProcedureID.ToString()}");
            return bridge.CallGet(command);
        }
    }
}