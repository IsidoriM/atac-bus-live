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
    [RoutePrefix("AcsRole")]
    public class AcsRoleController : ApiController
    {
        //[AllowAnonymous] //[Authorize(Roles = "Admin, AcsOperator, Operator")]
        [HttpGet, Route("AcsRoleGet/{AcsRoleID}/{AcsRoleName}/{AcsRoleDescription}/{PageNumber}/{PageSize}")]
        public HttpResponseMessage AcsRoleGet(int AcsRoleID, string AcsRoleName, string AcsRoleDescription, int PageNumber, int PageSize)
        {
            try
            {
                List<AcsRole> result;
                AcsRole_BLL AcsRole_bll = new AcsRole_BLL();
                result = AcsRole_bll.AcsRoleGet(AcsRoleID, DF.Str(AcsRoleName), DF.Str(AcsRoleDescription), PageNumber, PageSize);
                AcsRole_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL AcsRole.AcsRoleGet: " + e.Message, "AcsRoleGet", "AcsRole", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR AcsRole.AcsRoleGet: " + e.Message, "AcsRoleGet", "AcsRole", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

        //[AllowAnonymous] //[Authorize(Roles = "Admin, AcsOperator, Operator")]
        [HttpPost, Route("AcsRoleUpd")]
        public HttpResponseMessage AcsRoleUpd(AcsRole Item)
        {
            try
            {
                int result;
                AcsRole_BLL AcsRole_bll = new AcsRole_BLL();
                result = AcsRole_bll.AcsRoleUpd(Item);
                AcsRole_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL AcsRole.AcsRoleUpd: " + e.Message, "AcsRoleUpd", "AcsRole", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR AcsRole.AcsRoleUpd: " + e.Message, "AcsRoleUpd", "AcsRole", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

        //[AllowAnonymous] //[Authorize(Roles = "Admin, AcsOperator, Operator")]
        [HttpGet, Route("AcsRoleDel/{AcsRoleID}")]
        public HttpResponseMessage AcsRoleDel(int AcsRoleID)
        {
            try
            {
                int result;
                AcsUser_BLL AcsUser_bll = new AcsUser_BLL();
                var user = AcsUser_bll.AcsUserGet(0, null, null, null, null, null, null, null, null, null, null, null, null, null, 0, AcsRoleID, 0, 0);
                if (user.Count > 0)
                {
                    result = -2;
                    return Request.CreateResponse(HttpStatusCode.OK, result);

                }
                AcsUser_bll.CloseConnection();
                AcsRole_BLL AcsRole_bll = new AcsRole_BLL();
                result = AcsRole_bll.AcsRoleDel(AcsRoleID);
                AcsRole_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL AcsRole.AcsRoleDel: " + e.Message, "AcsRoleDel", "AcsRole", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR AcsRole.AcsRoleDel: " + e.Message, "AcsRoleDel", "AcsRole", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }


    }
}