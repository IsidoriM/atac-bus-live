using System;
using System.Web;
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
	[RoutePrefix("StatePriorityColor")]
	public class StatePriorityColorController : ApiController
	{
        [HttpGet, Route("StatePriorityColorGet/{StatePriorityColorID}/{PageNumber}/{PageSize}/{StatePriorityName}/{UserID}")]
        public HttpResponseMessage StatePriorityColorGet(int StatePriorityColorID, int PageNumber, int PageSize, String StatePriorityName, int UserID)
		{
			try
			{
				List<StatePriorityColor> result;
				StatePriorityColor_BLL stateprioritycolor_bll = new StatePriorityColor_BLL();
                result = stateprioritycolor_bll.StatePriorityColorGet(UserID, StatePriorityColorID, PageNumber, PageSize, DF.Str(StatePriorityName));
				stateprioritycolor_bll.CloseConnection();
				return Request.CreateResponse(HttpStatusCode.OK, result);
			}
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }


        }

        [HttpPost, Route("StatePriorityColorUpd")]
		public HttpResponseMessage StatePriorityColorUpd(StatePriorityColor Item)
		{
			try
			{
				Int32 result;
				StatePriorityColor_BLL stateprioritycolor_bll = new StatePriorityColor_BLL();
				result = stateprioritycolor_bll.StatePriorityColorUpd(Item);
				stateprioritycolor_bll.CloseConnection();
				return Request.CreateResponse(HttpStatusCode.OK, result);
			}
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }


        }

        [HttpGet, Route("StatePriorityColorDel/{StatePriorityColorID}")]
		public HttpResponseMessage StatePriorityColorDel(int StatePriorityColorID)
		{
			try
			{
				Int32 result;
				StatePriorityColor_BLL stateprioritycolor_bll = new StatePriorityColor_BLL();
				result = stateprioritycolor_bll.StatePriorityColorDel(StatePriorityColorID);
				stateprioritycolor_bll.CloseConnection();
				return Request.CreateResponse(HttpStatusCode.OK, result);
			}
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }

        }
    }
}