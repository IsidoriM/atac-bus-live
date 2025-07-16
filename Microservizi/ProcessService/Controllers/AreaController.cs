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
using Landscape.LogController;

namespace Landscape.ProcessService.Controllers
{
	[RoutePrefix("Area")]
	public class AreaController : ApiController
	{
        [HttpGet, Route("AreaGet/{AreaID}/{AreaSiteID}/{PageNumber}/{PageSize}/{AreaName}/{UserID}")]
        public HttpResponseMessage AreaGet(int AreaID, int AreaSiteID, int PageNumber, int PageSize, String AreaName, int UserID)
		{
			try
            {
				List<Area> result;
				Area_BLL area_bll = new Area_BLL();
                result = area_bll.AreaGet(UserID, AreaID, AreaSiteID, PageNumber, PageSize, DF.Str(AreaName));
				area_bll.CloseConnection();
				return Request.CreateResponse(HttpStatusCode.OK, result);
			}
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }


        }

        [HttpPost, Route("AreaUpd")]
		public HttpResponseMessage AreaUpd(Area Item)
		{
			try
			{
				Int32 result;
				Area_BLL area_bll = new Area_BLL();
				result = area_bll.AreaUpd(Item);
				area_bll.CloseConnection();
				return Request.CreateResponse(HttpStatusCode.OK, result);
			}
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }


        }

        [HttpPost, Route("AreaPolygonUpd")]
        public HttpResponseMessage AreaPolygonUpd(Area Item)
        {
            try
            {
                Int32 result;
                Area_BLL area_bll = new Area_BLL();
                result = area_bll.AreaPolygonUpd(Item.AreaID, Item.AreaPolygon);
                area_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }


        }

        [HttpGet, Route("AreaDel/{AreaID}")]
		public HttpResponseMessage AreaDel(int AreaID)
		{
			try
			{
				Int32 result;
				Area_BLL area_bll = new Area_BLL();
				result = area_bll.AreaDel(AreaID);
				area_bll.CloseConnection();
				return Request.CreateResponse(HttpStatusCode.OK, result);
			}
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }

        }
    }
}