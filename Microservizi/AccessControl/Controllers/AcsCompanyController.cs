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
    [RoutePrefix("AcsCompany")]
    public class AcsCompanyController : ApiController
    {
        //[AllowAnonymous] //[Authorize(Roles = "Admin, AcsOperator, Operator")]
        [HttpGet, Route("AcsCompanyGet/{AcsCompanyID}/{AcsCompanyName}/{AcsCompanyDescription}/{PageNumber}/{PageSize}")]
        public HttpResponseMessage AcsCompanyGet(int AcsCompanyID, string AcsCompanyName, string AcsCompanyDescription,int PageNumber, int PageSize)
        {
            try
            {
                List<AcsCompany> result;
                AcsCompany_BLL AcsCompany_bll = new AcsCompany_BLL();
                result = AcsCompany_bll.AcsCompanyGet(AcsCompanyID, DF.Str(AcsCompanyName), DF.Str(AcsCompanyDescription), PageNumber, PageSize);
                AcsCompany_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL AcsCompany.AcsCompanyGet: " + e.Message, "AcsCompanyGet", "AcsCompany", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR AcsCompany.AcsCompanyGet: " + e.Message, "AcsCompanyGet", "AcsCompany", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

        //[AllowAnonymous] //[Authorize(Roles = "Admin, AcsOperator, Operator")]
        [HttpPost, Route("AcsCompanyUpd")]
        public HttpResponseMessage AcsCompanyUpd(AcsCompany Item)
        {
            try
            {
                int result;
                AcsCompany_BLL AcsCompany_bll = new AcsCompany_BLL();
                result = AcsCompany_bll.AcsCompanyUpd(Item);
                AcsCompany_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL AcsCompany.AcsCompanyUpd: " + e.Message, "AcsCompanyUpd", "AcsCompany", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR AcsCompany.AcsCompanyUpd: " + e.Message, "AcsCompanyUpd", "AcsCompany", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

        //[AllowAnonymous] //[Authorize(Roles = "Admin, AcsOperator, Operator")]
        [HttpGet, Route("AcsCompanyDel/{AcsCompanyID}")]
        public HttpResponseMessage AcsCompanyDel(int AcsCompanyID)
        {
            try
            {
                int result;
                AcsUser_BLL AcsUser_bll = new AcsUser_BLL();
                var user =AcsUser_bll.AcsUserGet(0, null, null, null, null, null, null, null, null, null, null, null, null, null,AcsCompanyID, 0, 0, 0);
                if (user.Count > 0)
                {
                    result = -2;
                    return Request.CreateResponse(HttpStatusCode.OK, result);

                }
                AcsUser_bll.CloseConnection();
                AcsCompany_BLL AcsCompany_bll = new AcsCompany_BLL();
                result = AcsCompany_bll.AcsCompanyDel(AcsCompanyID);
                AcsCompany_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL AcsCompany.AcsCompanyDel: " + e.Message, "AcsCompanyDel", "AcsCompany", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR AcsCompany.AcsCompanyDel: " + e.Message, "AcsCompanyDel", "AcsCompany", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }


    }
}