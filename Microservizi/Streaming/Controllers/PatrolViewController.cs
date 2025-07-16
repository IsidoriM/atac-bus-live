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
    [RoutePrefix("PatrolView")]
    public class PatrolViewController : ApiController
    {
        [HttpGet, Route("PatrolViewGet/{PatrolID}")]
        public HttpResponseMessage PatrolViewGet(int PatrolID)
        {
            try
            {
                List<PatrolView> result;
                PatrolView_BLL PatrolView_bll = new PatrolView_BLL();
                result = PatrolView_bll.PatrolViewGet(PatrolID);
                PatrolView_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }


        }

        [HttpPost, Route("PatrolViewUpd")]
        public HttpResponseMessage PatrolViewUpd(PatrolView Item)
        {
            try
            {
                Int32 result;
                PatrolView_BLL PatrolView_bll = new PatrolView_BLL();
                result = PatrolView_bll.PatrolViewUpd(Item);
                PatrolView_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }


        }

        [HttpGet, Route("PatrolViewDel/{PatrolViewID}")]
        public HttpResponseMessage PatrolViewDel(int PatrolViewID)
        {
            try
            {
                Int32 result;
                PatrolView_BLL PatrolView_bll = new PatrolView_BLL();
                result = PatrolView_bll.PatrolViewDel(PatrolViewID);
                PatrolView_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }


        }

        [HttpGet, Route("PatrolViewSwp/{PatrolViewID1}/{PatrolViewID2}/{PatrolViewOrder1}/{PatrolViewOrder2}")]
        public HttpResponseMessage PatrolViewSwp(int PatrolViewID1, int PatrolViewID2, int PatrolViewOrder1, int PatrolViewOrder2)
        {
            try
            {
                Int32 result;
                PatrolView_BLL PatrolView_bll = new PatrolView_BLL();
                result = PatrolView_bll.PatrolViewSwp(PatrolViewID1, PatrolViewID2, PatrolViewOrder1, PatrolViewOrder2);
                PatrolView_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }


        }


    }
}