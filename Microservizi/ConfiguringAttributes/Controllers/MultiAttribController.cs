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
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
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
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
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
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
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
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }

        }


	}
}