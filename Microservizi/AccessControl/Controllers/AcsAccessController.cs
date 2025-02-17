using System;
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
using Landscape.LogController;

namespace Landscape.AccessControl.Controllers
{
    [RoutePrefix("AcsAccess")]
    public class AcsAccessController : ApiController
    {
        //[AllowAnonymous] //[Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System")]
        [HttpPost, Route("AcsAccessGet")]
        public HttpResponseMessage AcsAccessGet(acsAccess Param)
        {
            try
            {
                List<AcsAccess> result;
                AcsAccess_BLL AcsAccess_bll = new AcsAccess_BLL();
                result = AcsAccess_bll.AcsAccessGet(Param.UserID, Param.param);
                AcsAccess_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL AcsAccess.AcsAccessGet: " + e.Message, "AcsAccessGet", "AcsAccess", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR AcsAccess.AcsAccessGet: " + e.Message, "AcsAccessGet", "AcsAccess", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

        //[AllowAnonymous] //[Authorize(Roles = "System")]
        [HttpGet, Route("AcsAuthActiveGateGet/{PmlDeviceID}")]
        public HttpResponseMessage AcsAuthActiveGateGet(int PmlDeviceID)
        {
            try
            {
                List<AcsActiveGate> result;
                AcsAccess_BLL AcsAccess_bll = new AcsAccess_BLL();
                result = AcsAccess_bll.AcsAuthActiveGateGet(PmlDeviceID);
                AcsAccess_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL AcsAccess.AcsAuthActiveGateGet: " + e.Message, "AcsAuthActiveGateGet", "AcsAccess", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR AcsAccess.AcsAuthActiveGateGet: " + e.Message, "AcsAuthActiveGateGet", "AcsAccess", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

        //[AllowAnonymous] //[Authorize(Roles = "System")]
        [HttpGet, Route("AcsAccessAuthGet/{DeviceID}/{GroupID}/{AcsBadgeCode}/{AcsAccessNotes}/{SkipInsert}")]
        public HttpResponseMessage AcsAccessAuthGet(int DeviceID, String GroupID, String AcsBadgeCode, String AcsAccessNotes, int SkipInsert)
        {
            try
            {
                int result;
                AcsAccessAuthResult objResult = new AcsAccessAuthResult();
                DateTime? FreeAccessEnd = null;
                AcsAccess_BLL AcsAccess_bll = new AcsAccess_BLL();
                result = AcsAccess_bll.AcsAccessAuthGet(DeviceID, DF.Str(GroupID), AcsBadgeCode, DF.Str(AcsAccessNotes), SkipInsert, ref FreeAccessEnd);

                objResult.Result = (AcsEventType)result;
                objResult.FreeAccessEnd = FreeAccessEnd;

                AcsAccess_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, objResult);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL AcsAccess.AcsAccessAuthGet: " + e.Message, "AcsAccessAuthGet", "AcsAccess", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR AcsAccess.AcsAccessAuthGet: " + e.Message, "AcsAccessAuthGet", "AcsAccess", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

        //[AllowAnonymous] //[Authorize(Roles = "System")]
        [HttpPost, Route("AcsAccessAdd")]
        public HttpResponseMessage AcsAccessAdd(AcsAccessAdd Item)
        {
            try
            {
                int result;
                AcsAccess_BLL AcsAccess_bll = new AcsAccess_BLL();
                result = AcsAccess_bll.AcsAccessAdd(Item);
                AcsAccess_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL AcsAccess.AcsAccessAdd: " + e.Message, "AcsAccessAdd", "AcsAccess", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR AcsAccess.AcsAccessAdd: " + e.Message, "AcsAccessAdd", "AcsAccess", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

        //[AllowAnonymous] //[Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System")]
        [HttpGet, Route("AcsEventGet")]
        public HttpResponseMessage AcsEventGet()
        {
            try
            {
                List<AcsEvent> result;
                AcsAccessAuthResult objResult = new AcsAccessAuthResult();
                AcsAccess_BLL AcsAccess_bll = new AcsAccess_BLL();
                result = AcsAccess_bll.AcsEventGet();
                AcsAccess_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL AcsAccess.AcsEventGet: " + e.Message, "AcsEventGet", "AcsAccess", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR AcsAccess.AcsEventGet: " + e.Message, "AcsEventGet", "AcsAccess", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

        [HttpPost, Route("AcsAreaAccessGet")]
        public HttpResponseMessage AcsAreaAccessGet(acsAccessGet Param)
        {
            try
            {
                if (Param.param.AcsAreaName == null && Param.param.AcsAreaID == 0)
                {
                    string Text = "ERROR AcsAccess.AcsAreaAccessGet: Miss specific Area to search";
                    Log.WriteError(Text, "AcsAreaAccessGet", "AcsAccess", "Landscape.AccessControl", null);
                    if (ONE_Config.DebugMode)
                        return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, Text));
                    else
                        return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
                }
                List<AcsAreaAccess> result;
                AcsAccess_BLL AcsAccess_bll = new AcsAccess_BLL();
                result = AcsAccess_bll.AcsAreaAccessGet(Param.UserID, Param.param);
                var acsUserInArea = new List<AcsAreaAccess>();
                foreach (var access in result)
                {
                    var exist = acsUserInArea.FirstOrDefault(u => u.AcsUserID == access.AcsUserID);
                    if (exist != null)
                    {
                        acsUserInArea.Remove(exist);
                    }
                    if (access.AcsAreaID == Param.param.AcsAreaID)
                    {
                        acsUserInArea.Add(access);
                    }

                }
                AcsAccess_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, acsUserInArea);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL AcsAccess.AcsAccessGet: " + e.Message, "AcsAreaAccessGet", "AcsAccess", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR AcsAccess.AcsAccessGet: " + e.Message, "AcsAreaAccessGet", "AcsAccess", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
        }
    }
}