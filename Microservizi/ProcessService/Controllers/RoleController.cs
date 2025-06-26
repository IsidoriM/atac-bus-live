using System;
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
    [RoutePrefix("Role")]
    public class RoleController : ApiController
    {
        [HttpGet, Route("RoleGet/{RoleID}")]
        public HttpResponseMessage RoleGet(int RoleID)
        {
            try
            {
                List<Role> result;
                Role_BLL role_bll = new Role_BLL();
                result = role_bll.RoleGet(RoleID);
                role_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL Role.RoleGet: " + e.Message, "RoleGet", "Role", "Landscape.ProcessService", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR Role.RoleGet: " + e.Message, "RoleGet", "Role", "Landscape.ProcessService", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

        [HttpGet, Route("RoleGetTags")]
        public HttpResponseMessage RoleGetTags()
        {
            try
            {
                List<AuthTag> result;
                Role_BLL role_bll = new Role_BLL();
                result = role_bll.RoleGetTags();
                role_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL Role.RoleGetTags: " + e.Message, "RoleGetTags", "Role", "Landscape.ProcessService", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR Role.RoleGetTags: " + e.Message, "RoleGetTags", "Role", "Landscape.ProcessService", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

        [HttpGet, Route("RoleGrantGet/{pageNumber}/{pageSize}")]
        public HttpResponseMessage RoleGrantGet(int pageNumber, int pageSize)
        {
            try
            {
                List<AuthGrantRole> result;
                Role_BLL role_bll = new Role_BLL();
                result = role_bll.RoleGrantGet(pageNumber, pageSize);
                role_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL Role.RoleGrantGet: " + e.Message, "RoleGrantGet", "Role", "Landscape.ProcessService", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR Role.RoleGrantGet: " + e.Message, "RoleGrantGet", "Role", "Landscape.ProcessService", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

        [HttpPost, Route("RoleGrantUpd")]
        public HttpResponseMessage RoleGrantUpd([FromBody] AuthGrantRoleUpdt Item)
        {
            try
            {
                Int32 result;
                Role_BLL role_bll = new Role_BLL();
                result = role_bll.RoleGrantUpd(Item);
                role_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL Role.RoleUpd: " + e.Message, "RoleUpd", "Role", "Landscape.ProcessService", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR Role.RoleUpd: " + e.Message, "RoleUpd", "Role", "Landscape.ProcessService", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

        [HttpPost, Route("RoleUpd")]
        public HttpResponseMessage RoleUpd(Role Item)
        {
            try
            {
                Int32 result;
                Role_BLL role_bll = new Role_BLL();
                result = role_bll.RoleUpd(Item);
                role_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL Role.RoleUpd: " + e.Message, "RoleUpd", "Role", "Landscape.ProcessService", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR Role.RoleUpd: " + e.Message, "RoleUpd", "Role", "Landscape.ProcessService", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

        [HttpGet, Route("RoleDel/{RoleID}")]
        public HttpResponseMessage RoleDel(int RoleID)
        {
            try
            {
                Int32 result;
                Role_BLL role_bll = new Role_BLL();
                result = role_bll.RoleDel(RoleID);
                role_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL Role.RoleDel: " + e.Message, "RoleDel", "Role", "Landscape.ProcessService", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR Role.RoleDel: " + e.Message, "RoleDel", "Role", "Landscape.ProcessService", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }


    }
}