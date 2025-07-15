using CallBridge;
using corespace;
using DocumentFormat.OpenXml.Wordprocessing;
using Landscape.DB.DAL;
using Landscape.DB.DML;
using System;
using System.Net.Http;
using System.Web.Http;
using Landscape.Bridge.Helpers;

namespace Landscape.Server.Controllers
{
    [RoutePrefix("Area")]
	public class AreaController : ApiController
	{
		[Authorize(Roles= "Admin, AcsOperator, Operator, ReadOnly, System")]
        [HttpGet, Route("AreaGet/{AreaID}/{AreaSiteID}/{PageNumber}/{PageSize}/{AreaName}")]
        public HttpResponseMessage AreaGetAsync(int AreaID, int AreaSiteID, int PageNumber, int PageSize, String AreaName)
		{
            try
            {
                int UserID = Global.GetCurrentUserID(this);
                string command = core.getUrl($"Area/AreaGet/{AreaID.ToString()}/{AreaSiteID.ToString()}/{PageNumber.ToString()}/{PageSize.ToString()}/{AreaName}/{UserID.ToString()}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }

          

        }

        [CustomAuthorize]
		[HttpPost, Route("AreaUpd")]
		public HttpResponseMessage AreaUpdAsync(Area Item)
		{
            

            try
            {
                StringContent parameter = core.Content<Area>(Item);
                string command = core.getUrl("Area/");
                return this.CallPost(command, parameter);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
        }

        [CustomAuthorize]
        [HttpPost, Route("AreaPolygonUpd")]
        public HttpResponseMessage AreaPolygonUpdAsync(Area Item)
        {
           

            try
            {
                StringContent parameter = core.Content<Area>(Item);
                string command = core.getUrl("Area/AreaPolygonUpd");
                return this.CallPost(command, parameter);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }

        }

        [Authorize(Roles="Admin")]
		[HttpGet, Route("AreaDel/{AreaID}")]
		public HttpResponseMessage AreaDelAsync(int AreaID)
		{
            

            try
            {
                string command = core.getUrl($"Area/AreaDel/{AreaID.ToString()}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
        }


    }
}