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
using Landscape.Bridge.Helpers;


namespace Landscape.Server.Controllers
{
    [RoutePrefix("SkedJob")]
    public class SkedJobController : ApiController
    {
        [Authorize(Roles = "Admin, Operator, ReadOnly, System")]
        [HttpGet, Route("SkedJobGet/{SkedJobID}/{SkedJobSiteID}/{SkedJobName}/{PageNumber}/{PageSize}")]
        public HttpResponseMessage SkedJobGetAsync(int SkedJobID, int SkedJobSiteID, String SkedJobName, int PageNumber, int PageSize)
        {
            try
            {
                string command = core.getUrl($"SkedJob/SkedJobGet/{SkedJobID.ToString()}/{SkedJobSiteID.ToString()}/{SkedJobName}/{PageNumber.ToString()}/{PageSize.ToString()}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
        }

        [Authorize(Roles = "Admin, Operator, ReadOnly, System")]
        [HttpGet, Route("SkedDayJobGet/{SkedStartDate}/{SkedEndDate}/{SkedJobSiteID}")]
        public HttpResponseMessage SkedDayJobGetAsync(String SkedStartDate, String SkedEndDate, int SkedJobSiteID)
        {
            try
            {
                string command = core.getUrl($"SkedJob/SkedDayJobGet/{SkedStartDate}/{SkedEndDate}/{SkedJobSiteID.ToString()}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
        }

        [CustomAuthorize]
        [HttpPost, Route("SkedJobUpd")]
        public HttpResponseMessage SkedJobUpdAsync(SkedJob Item)
        {
            try
            {
                StringContent parameter = core.Content<SkedJob>(Item);
                string command = core.getUrl("SkedJob/SkedJobUpd");
                return this.CallPost(command, parameter);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
        }

        [CustomAuthorize]
        [HttpGet, Route("SkedJobDel/{SkedJobID}")]
        public HttpResponseMessage SkedJobDelAsync(int SkedJobID)
        {
            try
            {
                string command = core.getUrl($"SkedJob/SkedJobDel/{SkedJobID.ToString()}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
        }
    }
}