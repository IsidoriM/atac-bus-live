using CallBridge;
using corespace;
using Landscape.DB.BLL;
using Landscape.DB.DAL;
using Landscape.DB.DML;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;

namespace Landscape.Server.Controllers
{
    [RoutePrefix("AcsCompany")]
    public class AcsCompanyController : ApiController
    {
        [Authorize(Roles = "Admin, AcsOperator, Operator")]
        [HttpGet, Route("AcsCompanyGet/{AcsCompanyID}/{AcsCompanyName}/{AcsCompanyDescription}/{PageNumber}/{PageSize}")]
        public HttpResponseMessage AcsCompanyGetAsync(int AcsCompanyID, string AcsCompanyName, string AcsCompanyDescription,int PageNumber, int PageSize)
        {
            try
            {
                string command = core.getUrl($"AcsCompany/AcsCompanyGet/{AcsCompanyID.ToString()}/{AcsCompanyName}/{AcsCompanyDescription}/{PageNumber.ToString()}/{PageSize.ToString()}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
            
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator")]
        [HttpPost, Route("AcsCompanyUpd")]
        public HttpResponseMessage AcsCompanyUpdAsync(AcsCompany Item)
        {
            try
            {
                StringContent parameter = core.Content<AcsCompany>(Item);
                string command = core.getUrl("AcsCompany/AcsCompanyUpd");
                return this.CallPost(command, parameter);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
           
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator")]
        [HttpGet, Route("AcsCompanyDel/{AcsCompanyID}")]
        public HttpResponseMessage AcsCompanyDelAsync(int AcsCompanyID)
        {
            try
            {
                string command = core.getUrl($"AcsCompany/AcsCompanyDel/{AcsCompanyID.ToString()}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
           
        }


    }
}