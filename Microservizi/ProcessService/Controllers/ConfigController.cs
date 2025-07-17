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

namespace Landscape.ProcessService.Controllers
{
    [RoutePrefix("Config")]
    public class ConfigController : ApiController
    {
        [HttpGet, Route("ConfigGet/{ConfigID}/{ConfigIDMin}/{ConfigIDMax}")]
        public HttpResponseMessage ConfigGet(int ConfigID, int ConfigIDMin, int ConfigIDMax)
        {
            try
            {
                List<Config> result;
                Config_BLL Config_bll = new Config_BLL();
                result = Config_bll.ConfigGet(ConfigID, ConfigIDMin, ConfigIDMax, null);
                Config_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }


        }

        [HttpGet, Route("ConfigGetByName/{ConfigName}")]
        public HttpResponseMessage ConfigGetByName(String ConfigName)
        {
            try
            {
                List<Config> result;
                Config_BLL Config_bll = new Config_BLL();
                result = Config_bll.ConfigGet(0, 0, 0, ConfigName);
                Config_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }


        }

        [HttpPost, Route("ConfigUpd")]
        public HttpResponseMessage ConfigUpd(Config Item)
        {
            try
            {
                Int32 result;
                Config_BLL Config_bll = new Config_BLL();
                result = Config_bll.ConfigUpd(Item);
                Config_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }

        }
    }
}