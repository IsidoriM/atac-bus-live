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

namespace Landscape.ConfiguringAttributes.Controllers
{
	[RoutePrefix("MultiAttrib")]
	public class MultiAttribController : ApiController
	{
        [HttpGet, Route("MultiAttribGet/{MultiAttribID}/{PageNumber}/{PageSize}/{MultiAttribName}")]
        public HttpResponseMessage MultiAttribGet(int MultiAttribID, int PageNumber, int PageSize, String MultiAttribName)
		{
			try
			{
				List<MultiAttrib> result;
				MultiAttrib_BLL multiattrib_bll = new MultiAttrib_BLL();
                result = multiattrib_bll.MultiAttribGet(MultiAttribID, PageNumber, PageSize, DF.Str(MultiAttribName));
				multiattrib_bll.CloseConnection();
				return Request.CreateResponse(HttpStatusCode.OK, result);
			}
			catch (SqlException e)
			{
				Log.WriteError("ERROR SQL MultiAttrib.MultiAttribGet: " + e.Message, "MultiAttribGet", "MultiAttrib", "Landscape.ConfiguringAttributes", e);

				if (ONE_Config.DebugMode)
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
				else
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
			}
			catch (Exception e)
			{
				Log.WriteError("ERROR MultiAttrib.MultiAttribGet: " + e.Message, "MultiAttribGet", "MultiAttrib", "Landscape.ConfiguringAttributes", e);

				if (ONE_Config.DebugMode)
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
				else
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
			}

		}

		[HttpPost, Route("MultiAttribUpd")]
		public HttpResponseMessage MultiAttribUpd(MultiAttrib Item)
		{
			try
			{
				Int32 result;
				MultiAttrib_BLL multiattrib_bll = new MultiAttrib_BLL();
				result = multiattrib_bll.MultiAttribUpd(Item);
				multiattrib_bll.CloseConnection();
				return Request.CreateResponse(HttpStatusCode.OK, result);
			}
			catch (SqlException e)
			{
				Log.WriteError("ERROR SQL MultiAttrib.MultiAttribUpd: " + e.Message, "MultiAttribUpd", "MultiAttrib", "Landscape.ConfiguringAttributes", e);

				if (ONE_Config.DebugMode)
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
				else
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
			}
			catch (Exception e)
			{
				Log.WriteError("ERROR MultiAttrib.MultiAttribUpd: " + e.Message, "MultiAttribUpd", "MultiAttrib", "Landscape.ConfiguringAttributes", e);

				if (ONE_Config.DebugMode)
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
				else
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
			}

		}

        [HttpGet, Route("MultiAttribDel/{MultiAttribID}")]
		public HttpResponseMessage MultiAttribDel(int MultiAttribID)
		{
			try
			{
				Int32 result;
				MultiAttrib_BLL multiattrib_bll = new MultiAttrib_BLL();
				result = multiattrib_bll.MultiAttribDel(MultiAttribID);
				multiattrib_bll.CloseConnection();
				return Request.CreateResponse(HttpStatusCode.OK, result);
			}
			catch (SqlException e)
			{
				Log.WriteError("ERROR SQL MultiAttrib.MultiAttribDel: " + e.Message, "MultiAttribDel", "MultiAttrib", "Landscape.ConfiguringAttributes", e);

				if (ONE_Config.DebugMode)
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
				else
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
			}
			catch (Exception e)
			{
				Log.WriteError("ERROR MultiAttrib.MultiAttribDel: " + e.Message, "MultiAttribDel", "MultiAttrib", "Landscape.ConfiguringAttributes", e);

				if (ONE_Config.DebugMode)
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
				else
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
			}

		}

        [HttpGet, Route("MultiAttribChkAdd/{MultiAttribID}/{AttribID}")]
        public HttpResponseMessage MultiAttribChkAdd(int MultiAttribID, int AttribID)
        {
            try
            {
                Int32 result;
                MultiAttrib_BLL multiattrib_bll = new MultiAttrib_BLL();
                result = multiattrib_bll.MultiAttribChkAdd(MultiAttribID, AttribID);
                multiattrib_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL MultiAttrib.MultiAttribChkAdd: " + e.Message, "MultiAttribChkAdd", "MultiAttrib", "Landscape.ConfiguringAttributes", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR MultiAttrib.MultiAttribChkAdd: " + e.Message, "MultiAttribChkAdd", "MultiAttrib", "Landscape.ConfiguringAttributes", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }


	}
}