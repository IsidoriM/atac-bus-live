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
    [RoutePrefix("ProcedureStep")]
    public class ProcedureStepController : ApiController
    {
        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System")]
        [HttpGet, Route("ProcedureStepGet/{ProcedureStepID}/{ProcedureStepProcedureID}/{PageNumber}/{PageSize}/{ProcedureStepDescr}")]
        public HttpResponseMessage ProcedureStepGetAsync(int ProcedureStepID, int ProcedureStepProcedureID, int PageNumber, int PageSize, String ProcedureStepDescr)
        {
            string command = core.getUrl($"ProcedureStep/ProcedureStepGet/{ProcedureStepID.ToString()}/{ProcedureStepProcedureID.ToString()}/{PageNumber.ToString()}/{PageSize.ToString()}/{ProcedureStepDescr}");
            return bridge.CallGet(command);
        }

        [Authorize(Roles = "Admin, Operator")]
        [HttpPost, Route("ProcedureStepUpd")]
        public HttpResponseMessage ProcedureStepUpdAsync(ProcedureStep Item)
        {
            StringContent parameter = core.Content<ProcedureStep>(Item);
            string command = core.getUrl("ProcedureStep/ProcedureStepUpd");
            return bridge.CallPost(command, parameter);
        }

        [Authorize(Roles = "Admin, Operator")]
        [HttpGet, Route("ProcedureStepDel/{ProcedureStepID}")]
        public HttpResponseMessage ProcedureStepDelAsync(int ProcedureStepID)
        {
            string command = core.getUrl($"ProcedureStep/ProcedureStepDel/{ProcedureStepID.ToString()}");
            return bridge.CallGet(command);
        }

        [Authorize(Roles = "Admin, Operator")]
        [HttpGet, Route("ProcedureStepSwp/{ProcedureStepID1}/{ProcedureStepID2}/{ProcedureStepOrder1}/{ProcedureStepOrder2}")]
        public HttpResponseMessage ProcedureStepSwpAsync(int ProcedureStepID1, int ProcedureStepID2,
                                                    int ProcedureStepOrder1, int ProcedureStepOrder2)
        {
            string command = core.getUrl($"ProcedureStep/ProcedureStepSwp/{ProcedureStepID1.ToString()}/{ProcedureStepID2.ToString()}/{ProcedureStepOrder1.ToString()}/{ProcedureStepOrder2.ToString()}");
            return bridge.CallGet(command);
        }
    }
}