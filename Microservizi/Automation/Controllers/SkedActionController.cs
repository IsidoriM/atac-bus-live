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
    [RoutePrefix("SkedAction")]
    public class SkedActionController : ApiController
    {

        [HttpGet, Route("SkedActionGet/{SkedActionID}/{SkedActionJobID}/{PageNumber}/{PageSize}")]
        public HttpResponseMessage SkedActionGet(int SkedActionID, int SkedActionJobID, int PageNumber, int PageSize)
        {
            try
            {
                List<SkedAction> result;
                SkedAction_BLL SkedAction_bll = new SkedAction_BLL();
                result = SkedAction_bll.SkedActionGet(SkedActionID, SkedActionJobID, PageNumber, PageSize);
                SkedAction_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }


        }

        [HttpPost, Route("SkedActionUpd")]
        public HttpResponseMessage SkedActionUpd(SkedAction Item)
        {
            try
            {
                Int32 result;
                SkedAction_BLL SkedAction_bll = new SkedAction_BLL();
                result = SkedAction_bll.SkedActionUpd(Item);
                SkedAction_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }


        }

        [HttpGet, Route("SkedActionDel/{SkedActionID}")]
        public HttpResponseMessage SkedActionDel(int SkedActionID)
        {
            try
            {
                Int32 result;
                SkedAction_BLL SkedAction_bll = new SkedAction_BLL();
                result = SkedAction_bll.SkedActionDel(SkedActionID);
                SkedAction_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }


        }


    }
}