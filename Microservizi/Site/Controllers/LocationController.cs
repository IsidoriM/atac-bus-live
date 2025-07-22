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
using DocumentFormat.OpenXml.Spreadsheet;
using DocumentFormat.OpenXml.Wordprocessing;
using System.Numerics;
using Location = Landscape.DB.DML.Location;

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
                result = location_bll.LocationGet(-1, -1, LocationID, ParentLocationID, SiteID, PlanID, PageNumber, PageSize, DF.Str(LocationName));
                location_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }

        }

        [HttpGet, Route("LocationGet/{LocationID}/{ParentLocationID}/{SiteID}/{PlanID}/{PageNumber}/{PageSize}/{LocationName}/{UserID}/{RoleID}/{TenantID}")]
        public HttpResponseMessage LocationGet(int LocationID, int ParentLocationID, int SiteID, int PlanID, int PageNumber, int PageSize, String LocationName, int UserID, int RoleID, int TenantID)
        {
            try
            {
                List<Location> result;
                Location_BLL location_bll = new Location_BLL();

                result = location_bll.LocationGet(UserID, TenantID, LocationID, ParentLocationID, SiteID, PlanID, PageNumber, PageSize, DF.Str(LocationName));
                location_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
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
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }

        }

        [HttpGet, Route("LocationInfoGet/{LocationID}/{GetThumbs}/{UserID}/{TenantID}")]
        public HttpResponseMessage LocationInfoGet(int LocationID, int GetThumbs, int UserID, int TenantID)
        {
            try
            {
                List<LocationInfo> result;
                Location_BLL location_bll = new Location_BLL();
                result = location_bll.LocationInfoGet(UserID, TenantID, LocationID, GetThumbs == 1);
                location_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }

        }

        [HttpGet, Route("LocationPlanThumbGet/{LocationID}/{ParentLocationID}/{SiteID}/{PlanID}/{UserID}")]
        public HttpResponseMessage LocationPlanThumbGet(int LocationID, int ParentLocationID, int SiteID, int PlanID, int UserID)
        {
            try
            {
                List<Location> result;
                Location_BLL location_bll = new Location_BLL();
                result = location_bll.LocationPlanThumbGet(UserID, LocationID, ParentLocationID, SiteID, PlanID);
                location_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }

        }

        [HttpGet, Route("LocationPlanImageGet/{LocationID}/{SiteID}/{PlanID}/{UserID}")]
        public HttpResponseMessage LocationPlanImageGet(int LocationID, int SiteID, int PlanID, int UserID)
        {
            try
            {
                List<Location> result;
                Location_BLL location_bll = new Location_BLL();

                result = location_bll.LocationPlanImageGet(UserID, LocationID, SiteID, PlanID);
                location_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }

        }

        [HttpPost, Route("LocationUpd")]
        public HttpResponseMessage LocationUpd(location Item)
        {
            try
            {
                Int32 result;
                Location_BLL location_bll = new Location_BLL();
                bool add = Item.UserID == 0;

                result = location_bll.LocationUpd(Item.UserID, Item.item);
                Location location = location_bll.LocationGet(-1, -1, result, 0, 0, 0, 0, 0, null).FirstOrDefault();
                AdtClient.Add(add ? AdtAction.ADD : AdtAction.UPD, AdtType.INFO, location.SiteTenantID, AdtEntityType.LOCATION, Request, location);

                location_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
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
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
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
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }
            finally
            {
                if (location_bll != null)
                    location_bll.CloseConnection(); 
                
            }
        }

        [HttpGet, Route("LocationDel/{LocationID}/{UserID}/{RoleID}")]
        public HttpResponseMessage LocationDel(int LocationID, int UserID, int RoleID)
        {
            try
            {
                Int32 result;
                Location_BLL location_bll = new Location_BLL();

                //LoggerOperator lo = new LoggerOperator(LoggerOperator.Crud.DELETE,
                //    LoggerOperator.Entity.LOCATION,
                //    UserID, RoleID, -1,
                //    location_bll); lo.SetOldValue(LocationID);

                var cancellato = location_bll.LocationGet(UserID, -1, LocationID, 0, 0, 0, 0, 0, null).FirstOrDefault();
                int idPlanimetria = 0;
                if (cancellato != null )
                    idPlanimetria = cancellato.LocationPlanID;

                result = location_bll.LocationDel(UserID, LocationID);

                if (idPlanimetria > 0)
                {
                    Plan_BLL plan_bll = new Plan_BLL();
                    plan_bll.PlanDel(idPlanimetria);
                }

                AdtClient.Add(AdtAction.DEL, AdtType.INFO, cancellato.SiteTenantID, AdtEntityType.LOCATION, Request, cancellato);

                //lo.StoreLog();

                location_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }

        }


    }
}