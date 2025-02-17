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
			catch (SqlException e)
			{
				Log.WriteError("ERROR SQL Area.AreaGet: " + e.Message, "AreaGet", "Area", "Landscape.ProcessService", e);

				if (ONE_Config.DebugMode)
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
				else
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
			}
			catch (Exception e)
			{
				Log.WriteError("ERROR Area.AreaGet: " + e.Message, "AreaGet", "Area", "Landscape.ProcessService", e);

				if (ONE_Config.DebugMode)
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
				else
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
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
			catch (SqlException e)
			{
				Log.WriteError("ERROR SQL Area.AreaUpd: " + e.Message, "AreaUpd", "Area", "Landscape.ProcessService", e);

				if (ONE_Config.DebugMode)
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
				else
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
			}
			catch (Exception e)
			{
				Log.WriteError("ERROR Area.AreaUpd: " + e.Message, "AreaUpd", "Area", "Landscape.ProcessService", e);

				if (ONE_Config.DebugMode)
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
				else
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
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
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL Area.AreaPolygonUpd: " + e.Message, "AreaPolygonUpd", "Area", "Landscape.ProcessService", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR Area.AreaPolygonUpd: " + e.Message, "AreaPolygonUpd", "Area", "Landscape.ProcessService", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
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
			catch (SqlException e)
			{
				Log.WriteError("ERROR SQL Area.AreaDel: " + e.Message, "AreaDel", "Area", "Landscape.ProcessService", e);

				if (ONE_Config.DebugMode)
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
				else
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
			}
			catch (Exception e)
			{
				Log.WriteError("ERROR Area.AreaDel: " + e.Message, "AreaDel", "Area", "Landscape.ProcessService", e);

				if (ONE_Config.DebugMode)
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
				else
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
			}
		}
	}
}