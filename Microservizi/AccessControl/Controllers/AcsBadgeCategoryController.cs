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
        [HttpGet, Route("AcsBadgeCategoryGet/{AcsBadgeCategoryID}/{AcsBadgeID}/{AcsCategoryID}/{PageNumber}/{PageSize}/{TenantID}")]
        public HttpResponseMessage AcsBadgeCategoryGet(int AcsBadgeCategoryID, int AcsBadgeID, int AcsCategoryID, int PageNumber, int PageSize, int TenantID)
        {
            try
            {
                List<AcsBadgeCategory> result;
                AcsBadgeCategory_BLL AcsBadgeCategory_bll = new AcsBadgeCategory_BLL();
                result = AcsBadgeCategory_bll.AcsBadgeCategoryGet(TenantID, AcsBadgeCategoryID, AcsBadgeID, AcsCategoryID, PageNumber, PageSize);
                AcsBadgeCategory_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL AcsBadgeCategory.AcsBadgeCategoryGet: " + e.Message, "AcsBadgeCategoryGet", "AcsBadgeCategory", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR AcsBadgeCategory.AcsBadgeCategoryGet: " + e.Message, "AcsBadgeCategoryGet", "AcsBadgeCategory", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

        [HttpPost, Route("AcsBadgeCategoryUpd")]
        public HttpResponseMessage AcsBadgeCategoryUpd(acsBadgeCategory Item)
        {
            try
            {
                int result;
                AcsBadgeCategory_BLL AcsBadgeCategory_bll = new AcsBadgeCategory_BLL();
                result = AcsBadgeCategory_bll.AcsBadgeCategoryUpd(Item.TenantID, Item.item);
                AcsBadgeCategory_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL AcsBadgeCategory.AcsBadgeCategoryUpd: " + e.Message, "AcsBadgeCategoryUpd", "AcsBadgeCategory", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR AcsBadgeCategory.AcsBadgeCategoryUpd: " + e.Message, "AcsBadgeCategoryUpd", "AcsBadgeCategory", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

        [HttpGet, Route("AcsBadgeCategoryDel/{AcsBadgeCategoryID}/{TenantID}")]
        public HttpResponseMessage AcsBadgeCategoryDel(int AcsBadgeCategoryID, int TenantID)
        {
            try
            {
                int result;
                AcsBadgeCategory_BLL AcsBadgeCategory_bll = new AcsBadgeCategory_BLL();
                result = AcsBadgeCategory_bll.AcsBadgeCategoryDel(TenantID, AcsBadgeCategoryID);
                AcsBadgeCategory_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL AcsBadgeCategory.AcsBadgeCategoryDel: " + e.Message, "AcsBadgeCategoryDel", "AcsBadgeCategory", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR AcsBadgeCategory.AcsBadgeCategoryDel: " + e.Message, "AcsBadgeCategoryDel", "AcsBadgeCategory", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }


    }
}
