using CallBridge;
using corespace;
using DocumentFormat.OpenXml.Wordprocessing;
using Landscape.DB.BLL;
using Landscape.DB.DAL;
using Landscape.DB.DML;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;

using Landscape.DB.BLL;
using Landscape.DB.DML;
using Landscape.DB.DAL;
using CallBridge;
using corespace;
using System.Threading.Tasks;
using Landscape.Bridge.Helpers;


namespace Landscape.Server.Controllers
{
    [RoutePrefix("ProcedureStep")]
    public class ProcedureStepController : ApiController
    {
        [CustomAuthorize]
        [HttpGet, Route("ProcedureStepGet/{ProcedureStepID}/{ProcedureStepProcedureID}/{PageNumber}/{PageSize}/{ProcedureStepDescr}")]
        public HttpResponseMessage ProcedureStepGetAsync(int ProcedureStepID, int ProcedureStepProcedureID, int PageNumber, int PageSize, String ProcedureStepDescr)
        {
            try
            {
                string command = core.getUrl($"ProcedureStep/ProcedureStepGet/{ProcedureStepID.ToString()}/{ProcedureStepProcedureID.ToString()}/{PageNumber.ToString()}/{PageSize.ToString()}/{ProcedureStepDescr}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
        }

        [CustomAuthorize]
        [HttpPost, Route("ProcedureStepUpd")]
        public HttpResponseMessage ProcedureStepUpdAsync(ProcedureStep Item)
        {
            

            try
            {
                StringContent parameter = core.Content<ProcedureStep>(Item);
                string command = core.getUrl("ProcedureStep/ProcedureStepUpd");
                return this.CallPost(command, parameter);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
        }

        [Authorize(Roles = "Admin, Operator")]
        [CustomAuthorize]
        [HttpGet, Route("ProcedureStepDel/{ProcedureStepID}")]
        public HttpResponseMessage ProcedureStepDelAsync(int ProcedureStepID)
        {
            

            try
            {
                string command = core.getUrl($"ProcedureStep/ProcedureStepDel/{ProcedureStepID.ToString()}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
        }

        [Authorize(Roles = "Admin, Operator")]
        [CustomAuthorize]
        [HttpGet, Route("ProcedureStepSwp/{ProcedureStepID1}/{ProcedureStepID2}/{ProcedureStepOrder1}/{ProcedureStepOrder2}")]
        public HttpResponseMessage ProcedureStepSwpAsync(int ProcedureStepID1, int ProcedureStepID2,
                                                    int ProcedureStepOrder1, int ProcedureStepOrder2)
        {
            

            try
            {
                string command = core.getUrl($"ProcedureStep/ProcedureStepSwp/{ProcedureStepID1.ToString()}/{ProcedureStepID2.ToString()}/{ProcedureStepOrder1.ToString()}/{ProcedureStepOrder2.ToString()}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
        }
    }
}