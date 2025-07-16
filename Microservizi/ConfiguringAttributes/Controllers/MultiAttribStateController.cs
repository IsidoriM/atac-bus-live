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
	[RoutePrefix("MultiAttribState")]
	public class MultiAttribStateController : ApiController
	{
        [HttpGet, Route("MultiAttribStateGet/{MultiAttribStateID}/{MultiAttribID}/{IconID}/{PageNumber}/{PageSize}/{MultiAttribStateName}/{MultiAttribName}")]
        public HttpResponseMessage MultiAttribStateGet(int MultiAttribStateID, int MultiAttribID, int IconID, int PageNumber, int PageSize, String MultiAttribStateName, String MultiAttribName)
		{
			try
			{
				List<MultiAttribState> result;
				MultiAttribState_BLL multiattribstate_bll = new MultiAttribState_BLL();
                result = multiattribstate_bll.MultiAttribStateGet(MultiAttribStateID, MultiAttribID, IconID, PageNumber, PageSize, DF.Str(MultiAttribStateName), DF.Str(MultiAttribName));
				multiattribstate_bll.CloseConnection();
				return Request.CreateResponse(HttpStatusCode.OK, result);
			}
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }

        }

		[HttpPost, Route("MultiAttribStateUpd")]
		public HttpResponseMessage MultiAttribStateUpd(MultiAttribState Item)
		{
			try
			{
				Int32 result;
				MultiAttribState_BLL multiattribstate_bll = new MultiAttribState_BLL();
				result = multiattribstate_bll.MultiAttribStateUpd(Item);
				multiattribstate_bll.CloseConnection();
				return Request.CreateResponse(HttpStatusCode.OK, result);
			}
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }

        }

		[HttpGet, Route("MultiAttribStateDel/{MultiAttribStateID}")]
		public HttpResponseMessage MultiAttribStateDel(int MultiAttribStateID)
		{
			try
			{
				Int32 result;
				MultiAttribState_BLL multiattribstate_bll = new MultiAttribState_BLL();
				result = multiattribstate_bll.MultiAttribStateDel(MultiAttribStateID);
				multiattribstate_bll.CloseConnection();
				return Request.CreateResponse(HttpStatusCode.OK, result);
			}
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }

        }
		

	}
}