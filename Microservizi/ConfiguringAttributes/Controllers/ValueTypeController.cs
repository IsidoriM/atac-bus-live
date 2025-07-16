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
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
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
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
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
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }

        }


	}
}