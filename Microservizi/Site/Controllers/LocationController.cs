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
using System.Linq;
using CallingClasses;
using Landscape.WebSite;
using Landscape.LogController;
using Landscape.DB.DML.LocationFilter;

namespace Landscape.Placement.Controllers
{
    [RoutePrefix("Location")]
    public class LocationController : ApiController
    {

        [HttpGet, Route("LocationAdminGet/{LocationID}/{ParentLocationID}/{SiteID}/{PlanID}/{PageNumber}/{PageSize}/{LocationName}/{UserID}")]
        public HttpResponseMessage LocationAdminGet(int LocationID, int ParentLocationID, int SiteID, int PlanID, int PageNumber, int PageSize, String LocationName, int UserID)
        {
            try
            {
                List<Location> result;
                Location_BLL location_bll = new Location_BLL();
                result = location_bll.LocationGet(UserID, -1, LocationID, ParentLocationID, SiteID, PlanID, PageNumber, PageSize, DF.Str(LocationName));
                location_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL Location.LocationGet: " + e.Message, "LocationAdminGet", "Location", "Landscape.Site", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR Location.LocationGet: " + e.Message, "LocationAdminGet", "Location", "Landscape.Site", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

        [HttpGet, Route("LocationGet/{LocationID}/{ParentLocationID}/{SiteID}/{PlanID}/{PageNumber}/{PageSize}/{LocationName}/{UserID}/{RoleID}/{GlobalTenantID}")]
        public HttpResponseMessage LocationGet(int LocationID, int ParentLocationID, int SiteID, int PlanID, int PageNumber, int PageSize, String LocationName, int UserID, int RoleID, int GlobalTenantID)
        {
            try
            {
                List<Location> result;
                Location_BLL location_bll = new Location_BLL();
                int TenantID = RoleID == (int)Const.UserRoles.Admin ? -1 : GlobalTenantID;

                result = location_bll.LocationGet(UserID, TenantID, LocationID, ParentLocationID, SiteID, PlanID, PageNumber, PageSize, DF.Str(LocationName));
                location_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL Location.LocationGet: " + e.Message, "LocationGet", "Location", "Landscape.Site", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR Location.LocationGet: " + e.Message, "LocationGet", "Location", "Landscape.Site", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

        [HttpGet, Route("LocationUserGet/{UserID}")]
        public HttpResponseMessage LocationUserGet(int UserID)
        {
            try
            {
                List<Location> result;
                Location_BLL Location_bll = new Location_BLL();
                result = Location_bll.LocationUserGet(UserID);
                Location_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL Location.LocationUserGet: " + e.Message, "LocationUserGet", "Location", "Landscape.Site", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR Location.LocationUserGet: " + e.Message, "LocationUserGet", "Location", "Landscape.Site", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

        [HttpGet, Route("LocationInfoGet/{LocationID}/{GetThumbs}/{TenantID}")]
        public HttpResponseMessage LocationInfoGet(int LocationID, int GetThumbs, int TenantID)
        {
            try
            {
                List<LocationInfo> result;
                Location_BLL location_bll = new Location_BLL();
                result = location_bll.LocationInfoGet(TenantID, LocationID, GetThumbs == 1);
                location_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL Location.LocationInfoGet: " + e.Message, "LocationInfoGet", "Location", "Landscape.Site", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR Location.LocationInfoGet: " + e.Message, "LocationInfoGet", "Location", "Landscape.Site", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

        [HttpGet, Route("LocationPlanThumbGet/{LocationID}/{ParentLocationID}/{SiteID}/{PlanID}/{UserID}/{TenantID}")]
        public HttpResponseMessage LocationPlanThumbGet(int LocationID, int ParentLocationID, int SiteID, int PlanID, int UserID, int TenantID)
        {
            try
            {
                List<Location> result;
                Location_BLL location_bll = new Location_BLL();
                result = location_bll.LocationPlanThumbGet(UserID, TenantID, LocationID, ParentLocationID, SiteID, PlanID);
                location_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL Location.LocationPlanThumbGet: " + e.Message, "LocationPlanThumbGet", "Location", "Landscape.Site", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR Location.LocationPlanThumbGet: " + e.Message, "LocationPlanThumbGet", "Location", "Landscape.Site", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

        [HttpGet, Route("LocationPlanImageGet/{LocationID}/{SiteID}/{PlanID}/{UserID}/{TenantID}")]
        public HttpResponseMessage LocationPlanImageGet(int LocationID, int SiteID, int PlanID, int UserID, int TenantID)
        {
            try
            {
                List<Location> result;
                Location_BLL location_bll = new Location_BLL();

                result = location_bll.LocationPlanImageGet(UserID, TenantID, LocationID, SiteID, PlanID);
                location_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL Location.LocationPlanImageGet: " + e.Message, "LocationPlanImageGet", "Location", "Landscape.Site", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR Location.LocationPlanImageGet: " + e.Message, "LocationPlanImageGet", "Location", "Landscape.Site", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

        [HttpPost, Route("LocationUpd")]
        public HttpResponseMessage LocationUpd(location Item)
        {
            try
            {
                Int32 result;
                Location_BLL location_bll = new Location_BLL();

                LoggerOperator lo = new LoggerOperator(
                    Item.item.LocationID.HasValue ? LoggerOperator.Crud.UPDATE : LoggerOperator.Crud.CREATE,
                    LoggerOperator.Entity.LOCATION,
                    Item.UserID, Item.RoleID, Item.TenantID,
                    location_bll);
                if (Item.item.LocationID.HasValue) lo.SetOldValue(Item.item.LocationID.Value);

                result = location_bll.LocationUpd(Item.item);

                lo.SetNewValue(result);
                lo.StoreLog();

                location_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL Location.LocationUpd: " + e.Message, "LocationUpd", "Location", "Landscape.Site", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR Location.LocationUpd: " + e.Message, "LocationUpd", "Location", "Landscape.Site", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

        [HttpGet, Route("LocationTenantGet/{LocationID}")]
        public HttpResponseMessage LocationTenantGet(int LocationID)
        {
            try
            {
                List<LocationTenant> result;
                Location_BLL location_bll = new Location_BLL();
                result = location_bll.LocationTenantGet(LocationID);
                location_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL Location.LocationTenantsGet: " + e.Message, "LocationTenantGet", "Location", "Landscape.Site", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR Location.LocationTenantsGet: " + e.Message, "LocationTenantGet", "Location", "Landscape.Site", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

        [HttpPost, Route("LocationFilterGet")]
        public HttpResponseMessage LocationFilterGet(LocationFilterRequest request)
        {
            Location_BLL location_bll = new Location_BLL(); ; 

            try
            {
                if (request == null || request.Param == null)
                {
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, "Richiesta non valida. Il corpo della richiesta o i parametri sono mancanti.");
                }

                int totalPages;
                int totalCount;

                List<LocationFilterResultDTO> result = location_bll.LocationFilterGet(
                    request.UserID,
                    request.Param, 
                    out totalPages,
                    out totalCount
                );

                var response = new
                {
                    List = result,
                    _TotalPages = totalPages,
                    _TotalCount = totalCount
                };

                return Request.CreateResponse(HttpStatusCode.OK, response);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL Location.LocationFilterGet: " + e.Message, "LocationFilterGet", "Location", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR Location.LocationFilterGet: " + e.Message, "LocationFilterGet", "Location", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            finally
            {
                if (location_bll != null)
                    location_bll.CloseConnection(); 
                
            }
        }

        [HttpGet, Route("LocationDel/{LocationID}/{UserID}/{RoleID}/{TenantID}")]
        public HttpResponseMessage LocationDel(int LocationID, int UserID, int RoleID, int TenantID)
        {
            try
            {
                Int32 result;
                Location_BLL location_bll = new Location_BLL();

                LoggerOperator lo = new LoggerOperator(LoggerOperator.Crud.DELETE,
                    LoggerOperator.Entity.LOCATION,
                    UserID, RoleID, TenantID,
                    location_bll); lo.SetOldValue(LocationID);

                var cancellato = location_bll.LocationGet(UserID, TenantID, LocationID, -1, -1, -1, 0, 10, DF.Str(string.Empty));
                int idPlanimetria = 0;
                if (cancellato != null && cancellato.Count() > 0)
                    idPlanimetria = cancellato[0].LocationPlanID;

                result = location_bll.LocationDel(LocationID);

                if (idPlanimetria > 0)
                {
                    Plan_BLL plan_bll = new Plan_BLL();
                    plan_bll.PlanDel(idPlanimetria);
                }

                lo.StoreLog();

                location_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL Location.LocationDel: " + e.Message, "LocationDel", "Location", "Landscape.Site", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR Location.LocationDel: " + e.Message, "LocationDel", "Location", "Landscape.Site", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }


    }
}