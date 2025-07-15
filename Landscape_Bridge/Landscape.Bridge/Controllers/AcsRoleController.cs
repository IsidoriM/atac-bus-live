using CallBridge;
using corespace;
using DocumentFormat.OpenXml.Wordprocessing;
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
    [RoutePrefix("AcsRole")]
    public class AcsRoleController : ApiController
    {
        [Authorize(Roles = "Admin, AcsOperator, Operator")]
        [HttpGet, Route("AcsRoleGet/{AcsRoleID}/{AcsRoleName}/{AcsRoleDescription}/{PageNumber}/{PageSize}")]
        public HttpResponseMessage AcsRoleGetAsync(int AcsRoleID, string AcsRoleName, string AcsRoleDescription, int PageNumber, int PageSize)
        {
            

            try
            {
                string command = core.getUrl($"AcsRole/AcsRoleGet/{AcsRoleID.ToString()}/{AcsRoleName}/{AcsRoleDescription}/{PageNumber.ToString()}/{PageSize.ToString()}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator")]
        [HttpPost, Route("AcsRoleUpd")]
        public HttpResponseMessage AcsRoleUpdAsync(AcsRole Item)
        {

            try
            {
                StringContent parameter = core.Content<AcsRole>(Item);
                string command = core.getUrl("AcsRole/AcsRoleUpd");
                return this.CallPost(command, parameter);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
            
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator")]
        [HttpGet, Route("AcsRoleDel/{AcsRoleID}")]
        public HttpResponseMessage AcsRoleDelAsync(int AcsRoleID)
        {
            try
            {
                string command = core.getUrl($"AcsRole/AcsRoleDel/{AcsRoleID.ToString()}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
            
        }
    }
}