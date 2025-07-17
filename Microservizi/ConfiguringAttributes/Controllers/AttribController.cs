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
	[RoutePrefix("Attrib")]
	public class AttribController : ApiController
	{
        [HttpGet, Route("AttribGet/{AttribID}/{FromPmlOnly}/{PageNumber}/{PageSize}/{AttribName}")]
        public HttpResponseMessage AttribGet(int AttribID, int FromPmlOnly, int PageNumber, int PageSize, String AttribName)
		{
			try
			{
				List<Attrib> result;
				Attrib_BLL attrib_bll = new Attrib_BLL();
                result = attrib_bll.AttribGet(AttribID, FromPmlOnly == 1, PageNumber, PageSize, DF.Str(AttribName));
				attrib_bll.CloseConnection();
				return Request.CreateResponse(HttpStatusCode.OK, result);
			}
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }


        }

        [HttpPost, Route("AttribUpd")]
		public HttpResponseMessage AttribUpd(Attrib Item)
		{
			try
			{
				Int32 result;
				Attrib_BLL attrib_bll = new Attrib_BLL();
				result = attrib_bll.AttribUpd(Item);
				attrib_bll.CloseConnection();
				return Request.CreateResponse(HttpStatusCode.OK, result);
			}
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }


        }

        [HttpGet, Route("AttribDel/{AttribID}")]
		public HttpResponseMessage AttribDel(int AttribID)
		{
			try
			{
				Int32 result;
				Attrib_BLL attrib_bll = new Attrib_BLL();
				result = attrib_bll.AttribDel(AttribID);
				attrib_bll.CloseConnection();
				return Request.CreateResponse(HttpStatusCode.OK, result);
			}
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }


        }


    }
}