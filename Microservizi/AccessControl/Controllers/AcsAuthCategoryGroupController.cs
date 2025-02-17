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
    [RoutePrefix("AcsAuthCategoryGroup")]
    public class AcsAuthCategoryGroupController : ApiController
    {
        //[AllowAnonymous] //[Authorize(Roles = "Admin, AcsOperator, Operator")]
        [HttpGet, Route("AcsAuthCategoryGroupGet/{AcsAuthCategoryGroupID}/{AcsGateGroupID}/{AcsCategoryID}/{PageNumber}/{PageSize}")]
        public HttpResponseMessage AcsAuthCategoryGroupGet(int AcsAuthCategoryGroupID, int AcsGateGroupID, int AcsCategoryID, int PageNumber, int PageSize)
        {
            try
            {
                List<AcsAuthCategoryGroup> result;
                AcsAuthCategoryGroup_BLL AcsAuthCategoryGroup_bll = new AcsAuthCategoryGroup_BLL();
                result = AcsAuthCategoryGroup_bll.AcsAuthCategoryGroupGet(AcsAuthCategoryGroupID, AcsGateGroupID, AcsCategoryID, PageNumber, PageSize);
                AcsAuthCategoryGroup_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL AcsAuthCategoryGroup.AcsAuthCategoryGroupGet: " + e.Message, "AcsAuthCategoryGroupGet", "AcsAuthCategoryGroup", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR AcsAuthCategoryGroup.AcsAuthCategoryGroupGet: " + e.Message, "AcsAuthCategoryGroupGet", "AcsAuthCategoryGroup", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

        [HttpPost, Route("AcsAuthCategoryGroupUpd")]
        public HttpResponseMessage AcsAuthCategoryGroupUpd(acsAuthCategoryGroup Item)
        {
            try
            {
                int result;
                AcsAuthCategoryGroup_BLL AcsAuthCategoryGroup_bll = new AcsAuthCategoryGroup_BLL();
                result = AcsAuthCategoryGroup_bll.AcsAuthCategoryGroupUpd(Item.TenantID, Item.item);
                AcsAuthCategoryGroup_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL AcsAuthCategoryGroup.AcsAuthCategoryGroupUpd: " + e.Message, "AcsAuthCategoryGroupUpd", "AcsAuthCategoryGroup", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR AcsAuthCategoryGroup.AcsAuthCategoryGroupUpd: " + e.Message, "AcsAuthCategoryGroupUpd", "AcsAuthCategoryGroup", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

    }
}
