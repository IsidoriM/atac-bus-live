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
using System.Web.Http;

namespace Landscape.ConfiguringAttributes.Controllers
{
    [RoutePrefix("MultiAttribStateClass")]
    public class MultiAttribStateClassController : ApiController
    {
        [HttpGet, Route("MultiAttribStateClassGet/{MultiAttribStateClassID}/{MultiAttribStateClassName}/{PageNumber}/{PageSize}")]
        public HttpResponseMessage MultiAttribStateClassGet(int MultiAttribStateClassID, String MultiAttribStateClassName, int PageNumber, int PageSize)
        {
            try
            {
                List<MultiAttribStateClass> result;
                MultiAttribStateClass_BLL multiattribstateclass_bll = new MultiAttribStateClass_BLL();
                result = multiattribstateclass_bll.MultiAttribStateClassGet(MultiAttribStateClassID, DF.Str(MultiAttribStateClassName), PageNumber, PageSize);
                multiattribstateclass_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL MultiAttribStateClass.MultiAttribStateClassGet: " + e.Message, "MultiAttribStateClassGet", "MultiAttribStateClass", "Landscape.ConfiguringAttributes", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR MultiAttribStateClass.MultiAttribStateClassGet: " + e.Message, "MultiAttribStateClassGet", "MultiAttribStateClass", "Landscape.ConfiguringAttributes", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

        [HttpPost, Route("MultiAttribStateClassUpd")]
        public HttpResponseMessage MultiAttribStateClassUpd(MultiAttribStateClass Item)
        {
            try
            {
                Int32 result;
                MultiAttribStateClass_BLL multiattribstateclass_bll = new MultiAttribStateClass_BLL();
                result = multiattribstateclass_bll.MultiAttribStateClassUpd(Item);
                multiattribstateclass_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL MultiAttribStateClass.MultiAttribStateClassUpd: " + e.Message, "MultiAttribStateClassUpd", "MultiAttribStateClass", "Landscape.ConfiguringAttributes", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR MultiAttribStateClass.MultiAttribStateClassUpd: " + e.Message, "MultiAttribStateClassUpd", "MultiAttribStateClass", "Landscape.ConfiguringAttributes", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

        [HttpGet, Route("MultiAttribStateClassDel/{MultiAttribStateClassID}")]
        public HttpResponseMessage MultiAttribStateClassDel(int MultiAttribStateClassID)
        {
            try
            {
                Int32 result;
                MultiAttribStateClass_BLL multiattribstateclass_bll = new MultiAttribStateClass_BLL();
                result = multiattribstateclass_bll.MultiAttribStateClassDel(MultiAttribStateClassID);
                multiattribstateclass_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL MultiAttribStateClass.MultiAttribStateClassDel: " + e.Message, "MultiAttribStateClassDel", "MultiAttribStateClass", "Landscape.ConfiguringAttributes", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR MultiAttribStateClass.MultiAttribStateClassDel: " + e.Message, "MultiAttribStateClassDel", "MultiAttribStateClass", "Landscape.ConfiguringAttributes", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }


    }
}
