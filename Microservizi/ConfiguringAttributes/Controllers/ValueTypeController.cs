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
	[RoutePrefix("ValueType")]
	public class ValueTypeController : ApiController
	{
        [HttpGet, Route("ValueTypeGet/{ValueTypeID}/{PageNumber}/{PageSize}/{ValueTypeName}")]
        public HttpResponseMessage ValueTypeGet(int ValueTypeID, int PageNumber, int PageSize, String ValueTypeName)
		{
			try
			{
                List<Landscape.DB.DML.ValueType> result;
				ValueType_BLL valuetype_bll = new ValueType_BLL();
                result = valuetype_bll.ValueTypeGet(ValueTypeID, PageNumber, PageSize, DF.Str(ValueTypeName));
				valuetype_bll.CloseConnection();
				return Request.CreateResponse(HttpStatusCode.OK, result);
			}
			catch (SqlException e)
			{
				Log.WriteError("ERROR SQL ValueType.ValueTypeGet: " + e.Message, "ValueTypeGet", "ValueType", "Landscape.ConfiguringAttributes", e);

				if (ONE_Config.DebugMode)
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
				else
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
			}
			catch (Exception e)
			{
				Log.WriteError("ERROR ValueType.ValueTypeGet: " + e.Message, "ValueTypeGet", "ValueType", "Landscape.ConfiguringAttributes", e);

				if (ONE_Config.DebugMode)
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
				else
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
			}

		}

		[HttpPost, Route("ValueTypeUpd")]
		public HttpResponseMessage ValueTypeUpd(Landscape.DB.DML.ValueType Item)
		{
			try
			{
				Int32 result;
				ValueType_BLL valuetype_bll = new ValueType_BLL();
				result = valuetype_bll.ValueTypeUpd(Item);
				valuetype_bll.CloseConnection();
				return Request.CreateResponse(HttpStatusCode.OK, result);
			}
			catch (SqlException e)
			{
				Log.WriteError("ERROR SQL ValueType.ValueTypeUpd: " + e.Message, "ValueTypeUpd", "ValueType", "Landscape.ConfiguringAttributes", e);

				if (ONE_Config.DebugMode)
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
				else
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
			}
			catch (Exception e)
			{
				Log.WriteError("ERROR ValueType.ValueTypeUpd: " + e.Message, "ValueTypeUpd", "ValueType", "Landscape.ConfiguringAttributes", e);

				if (ONE_Config.DebugMode)
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
				else
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
			}

		}

		[HttpGet, Route("ValueTypeDel/{ValueTypeID}")]
		public HttpResponseMessage ValueTypeDel(int ValueTypeID)
		{
			try
			{
				Int32 result;
				ValueType_BLL valuetype_bll = new ValueType_BLL();
				result = valuetype_bll.ValueTypeDel(ValueTypeID);
				valuetype_bll.CloseConnection();
				return Request.CreateResponse(HttpStatusCode.OK, result);
			}
			catch (SqlException e)
			{
				Log.WriteError("ERROR SQL ValueType.ValueTypeDel: " + e.Message, "ValueTypeDel", "ValueType", "Landscape.ConfiguringAttributes", e);

				if (ONE_Config.DebugMode)
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
				else
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
			}
			catch (Exception e)
			{
				Log.WriteError("ERROR ValueType.ValueTypeDel: " + e.Message, "ValueTypeDel", "ValueType", "Landscape.ConfiguringAttributes", e);

				if (ONE_Config.DebugMode)
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
				else
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
			}

		}


	}
}