using CallBridge;
using CallingClasses;
using corespace;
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
using System.Data.SqlClient;
using System.Collections.Generic;
using Landscape.Bridge.Helpers;

namespace Landscape.Server.Controllers
{
    [RoutePrefix("Procedure")]
    public class ProcedureController : ApiController
    {
        [CustomAuthorize]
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
            try
            {
                int UserID = Global.GetCurrentUserID(this);
                string command = core.getUrl($"Procedure/ProcedureGet/{ProcedureID.ToString()}/{ProcedureDeviceID.ToString()}/{ProcedureDeviceTypeID.ToString()}/" +
                            $"{ProcedureDeviceModelID.ToString()}/{ProcedureMultiAttribStateID.ToString()}/" +
                            $"{PageNumber.ToString()}/{PageSize.ToString()}/{ProcedureName}/{ProcedureDescr}/{UserID.ToString()}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }


        }

        [CustomAuthorize]
        [HttpGet, Route("ProcedureAlarmGet/{DeviceID}/{MultiAttribStateID}")]
        public HttpResponseMessage ProcedureAlarmGetAsync(int DeviceID, int MultiAttribStateID)
        {
            try
            {
                string command = core.getUrl($"Procedure/ProcedureAlarmGet/{DeviceID.ToString()}/{MultiAttribStateID.ToString()}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }

           
        }

        [Authorize(Roles = "Admin, Operator")]
        [CustomAuthorize]
        [HttpPost, Route("ProcedureUpd")]
        public HttpResponseMessage ProcedureUpdAsync(Procedure Item)
        {
            try
            {
                StringContent parameter = core.Content<Procedure>(Item);
                string command = core.getUrl("Procedure/ProcedureUpd");
                return this.CallPost(command, parameter);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }

           
        }

        [Authorize(Roles = "Admin, Operator")]
        [HttpGet, Route("ProcedureDel/{ProcedureID}")]
        public HttpResponseMessage ProcedureDelAsync(int ProcedureID)
        {
            try
            {
                string command = core.getUrl($"Procedure/ProcedureDel/{ProcedureID.ToString()}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }

            
        }
    }
}