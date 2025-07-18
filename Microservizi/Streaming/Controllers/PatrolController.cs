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

namespace Landscape.Streaming.Controllers
{
    [RoutePrefix("Patrol")]
    public class PatrolController : ApiController
    {
        [HttpGet, Route("PatrolGet/{PageNumber}/{PageSize}")]
        public HttpResponseMessage PatrolGet(int PageNumber, int PageSize)
        {
            try
            {
                List<Patrol> result;
                Patrol_BLL Patrol_bll = new Patrol_BLL();
                result = Patrol_bll.PatrolGet(PageNumber, PageSize);
                Patrol_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }


        }

        [HttpPost, Route("PatrolUpd")]
        public HttpResponseMessage PatrolUpd(Patrol Item)
        {
            try
            {
                Int32 result;
                Patrol_BLL Patrol_bll = new Patrol_BLL();
                result = Patrol_bll.PatrolUpd(Item);
                Patrol_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }


        }

        [HttpGet, Route("PatrolDel/{PatrolID}")]
        public HttpResponseMessage PatrolDel(int PatrolID)
        {
            try
            {
                Int32 result;
                Patrol_BLL Patrol_bll = new Patrol_BLL();
                result = Patrol_bll.PatrolDel(PatrolID);
                Patrol_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }


        }


    }
}