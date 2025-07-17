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

namespace Landscape.Automation.Controllers
{
    [RoutePrefix("Sked")]
    public class SkedController : ApiController
    {

        [HttpPost, Route("SkedUpd")]
        public HttpResponseMessage SkedUpd(Sked Item)
        {
            try
            {
                Int32 result;
                Sked_BLL Sked_bll = new Sked_BLL();
                result = Sked_bll.SkedUpd(Item);
                Sked_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }


        }

        [HttpPost, Route("SkedCloneDay")]
        public HttpResponseMessage SkedCloneDay(SkedCloneDay Item)
        {
            try
            {
                Int32 result;
                SkedJob_BLL SkedJob_bll = new SkedJob_BLL();
                result = SkedJob_bll.SkedCloneDay(Item);
                SkedJob_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }


        }

        [HttpGet, Route("SkedDel/{SkedID}/{SkedDate}")]
        public HttpResponseMessage SkedDel(int SkedID, String SkedDate)
        {
            try
            {
                Int32 result;
                Sked_BLL Sked_bll = new Sked_BLL();
                result = Sked_bll.SkedDel(SkedID, DF.Dt(SkedDate));
                Sked_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }


        }


    }
}