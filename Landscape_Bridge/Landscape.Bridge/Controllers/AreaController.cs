using System;
using System.Web;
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
	[RoutePrefix("Area")]
	public class AreaController : ApiController
	{
		[Authorize(Roles= "Admin, AcsOperator, Operator, ReadOnly, System")]
        [HttpGet, Route("AreaGet/{AreaID}/{AreaSiteID}/{PageNumber}/{PageSize}/{AreaName}")]
        public HttpResponseMessage AreaGetAsync(int AreaID, int AreaSiteID, int PageNumber, int PageSize, String AreaName)
		{
            int UserID = Global.GetCurrentUserID(this);
            string command = core.getUrl($"Area/AreaGet/{AreaID.ToString()}/{AreaSiteID.ToString()}/{PageNumber.ToString()}/{PageSize.ToString()}/{AreaName}/{UserID.ToString()}");
            return bridge.CallGet(command);

        }

        [Authorize(Roles = "Admin")]
		[HttpPost, Route("AreaUpd")]
		public HttpResponseMessage AreaUpdAsync(Area Item)
		{
            StringContent parameter = core.Content<Area>(Item);
            string command = core.getUrl("Area/");
            return bridge.CallPost(command, parameter);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost, Route("AreaPolygonUpd")]
        public HttpResponseMessage AreaPolygonUpdAsync(Area Item)
        {
            StringContent parameter = core.Content<Area>(Item);
            string command = core.getUrl("Area/AreaPolygonUpd");
            return bridge.CallPost(command, parameter);

        }

        [Authorize(Roles="Admin")]
		[HttpGet, Route("AreaDel/{AreaID}")]
		public HttpResponseMessage AreaDelAsync(int AreaID)
		{
            string command = core.getUrl($"Area/AreaDel/{AreaID.ToString()}");
            return bridge.CallGet(command);
        }


    }
}