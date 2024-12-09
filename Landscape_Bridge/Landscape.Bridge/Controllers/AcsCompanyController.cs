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
            string command = core.getUrl($"AcsCompany/AcsCompanyGet/{AcsCompanyID.ToString()}/{AcsCompanyName}/{AcsCompanyDescription}/{PageNumber.ToString()}/{PageSize.ToString()}");
            return bridge.CallGet(command);
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator")]
        [HttpPost, Route("AcsCompanyUpd")]
        public HttpResponseMessage AcsCompanyUpdAsync(AcsCompany Item)
        {
            StringContent parameter = core.Content<AcsCompany>(Item);
            string command = core.getUrl("AcsCompany/AcsCompanyUpd");
            return bridge.CallPost(command, parameter);
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator")]
        [HttpGet, Route("AcsCompanyDel/{AcsCompanyID}")]
        public HttpResponseMessage AcsCompanyDelAsync(int AcsCompanyID)
        {
            string command = core.getUrl($"AcsCompany/AcsCompanyDel/{AcsCompanyID.ToString()}");
            return bridge.CallGet(command);
        }


    }
}