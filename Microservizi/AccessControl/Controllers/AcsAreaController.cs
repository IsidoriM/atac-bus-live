using Landscape.DB.BLL;
using Landscape.DB.DAL;
using Landscape.DB.DML;
using Landscape.LogController;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web;
using System.Web.Http;

namespace Landscape.AccessControl.Controllers
{
    [RoutePrefix("AcsArea")]
    public class AcsAreaController : ApiController
    {
        [HttpGet, Route("AcsAreaGet/{AcsAreaID}/{AcsAreaName}/{AcsLocationID}/{AcsAreaIsOutside}/{PageNumber}/{PageSize}/{TenantID}")]
        public HttpResponseMessage AcsAreaGet(int AcsAreaID, string AcsAreaName, int AcsLocationID, string AcsAreaIsOutside, int PageNumber, int PageSize, int TenantID)
        {
            try
            {
                bool? AreaIsOutside = null;
                if (AcsAreaIsOutside != "null") AreaIsOutside = Convert.ToBoolean(AcsAreaIsOutside);

                List<AcsArea> result;
                AcsArea_BLL AcsArea_bll = new AcsArea_BLL();
                result = AcsArea_bll.AcsAreaGet(TenantID, AcsAreaID, DF.Str(AcsAreaName), AcsLocationID, AreaIsOutside, PageNumber, PageSize);
                AcsArea_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }

        }
        //[AllowAnonymous] //[Authorize(Roles = "Admin, Operator")]
        [HttpPost, Route("AcsAreaUpd")]
        public HttpResponseMessage AcsAreaUpd(AcsArea Item)
        { 
            try
            {
                int result;
                AcsArea_BLL AcsArea_bll = new AcsArea_BLL();
                result = AcsArea_bll.AcsAreaUpd(Item);
                AcsArea_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }

        }

        //[AllowAnonymous] //[Authorize(Roles = "Admin,  Operator")]
        [HttpGet, Route("AcsAreaDel/{AcsAreaID}")]
        public HttpResponseMessage AcsAreaDel(int AcsAreaID)
        {
            try
            {
                int result;

                AcsArea_BLL AcsArea_bll = new AcsArea_BLL();
                result = AcsArea_bll.AcsAreaDel(AcsAreaID);
                AcsArea_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }

        }
    }
}