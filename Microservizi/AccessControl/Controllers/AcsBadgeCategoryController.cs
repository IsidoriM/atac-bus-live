using CallingClasses;
using Landscape.DB.BLL;
using Landscape.DB.DAL;
using Landscape.DB.DML;
using Landscape.LogController;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace Landscape.AccessControl.Controllers
{
    [RoutePrefix("AcsBadgeCategory")]
    public class AcsBadgeCategoryController : ApiController
    {
        [HttpGet, Route("AcsBadgeCategoryGet/{AcsBadgeCategoryID}/{AcsBadgeID}/{AcsCategoryID}/{PageNumber}/{PageSize}/{UserID}")]
        public HttpResponseMessage AcsBadgeCategoryGet(int AcsBadgeCategoryID, int AcsBadgeID, int AcsCategoryID, int PageNumber, int PageSize, int UserID)
        {
            try
            {
                List<AcsBadgeCategory> result;
                AcsBadgeCategory_BLL AcsBadgeCategory_bll = new AcsBadgeCategory_BLL();
                result = AcsBadgeCategory_bll.AcsBadgeCategoryGet(UserID, AcsBadgeCategoryID, AcsBadgeID, AcsCategoryID, PageNumber, PageSize);
                AcsBadgeCategory_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }

        }

        [HttpPost, Route("AcsBadgeCategoryUpd")]
        public HttpResponseMessage AcsBadgeCategoryUpd(acsBadgeCategory Item)
        {
            try
            {
                int result;
                AcsBadgeCategory_BLL AcsBadgeCategory_bll = new AcsBadgeCategory_BLL();
                result = AcsBadgeCategory_bll.AcsBadgeCategoryUpd(Item.UserID, Item.item);
                AcsBadgeCategory_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }

        }

        [HttpGet, Route("AcsBadgeCategoryDel/{AcsBadgeCategoryID}/{UserID}")]
        public HttpResponseMessage AcsBadgeCategoryDel(int AcsBadgeCategoryID, int UserID)
        {
            try
            {
                int result;
                AcsBadgeCategory_BLL AcsBadgeCategory_bll = new AcsBadgeCategory_BLL();
                result = AcsBadgeCategory_bll.AcsBadgeCategoryDel(UserID, AcsBadgeCategoryID);
                AcsBadgeCategory_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }

        }


    }
}
