using Landscape.DB.BLL;
using Landscape.DB.DAL;
using Landscape.DB.DML;
using Landscape.LogController;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace Landscape.ProcessService.Controllers
{
    [RoutePrefix("CamRec")]
    public class CamRecController : ApiController
    {

        [HttpGet, Route("CamRecGet/{DeviceID}")]
        public HttpResponseMessage CamRecGet(int DeviceID)
        {
            try
            {
                List<CamRec> result;
                CamRec_BLL camrecBll = new CamRec_BLL();
                
                result = camrecBll.CamRecGet();
                result = result.Where(x=>x.CamRecDeviceID==DeviceID||DeviceID==0).ToList(); 
                camrecBll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }


        }
    }
}