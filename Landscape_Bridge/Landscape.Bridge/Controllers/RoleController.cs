using CallBridge;
using corespace;
using DocumentFormat.OpenXml.Wordprocessing;
using Landscape.DB.DAL;
using Landscape.DB.DML;
using System;
using System.Net.Http;
using System.Web.Http;

namespace Landscape.Server.Controllers
{
    [RoutePrefix("Role")]
    public class RoleController : ApiController
    {
        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System, Technician")]
        [HttpGet, Route("RoleGet/{RoleID}")]
        public HttpResponseMessage RoleGetAsync(int RoleID)
        {
          

            try
            {
                string command = core.getUrl($"Role/RoleGet/{RoleID.ToString()}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
        }

        //[Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System, Technician")]
        [HttpGet, Route("RoleGetTags")]
        public HttpResponseMessage RoleGetTagsAsync()
        {
           

            try
            {
                string command = core.getUrl($"Role/RoleGetTags");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
        }

        //[Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System, Technician")]
        [HttpGet, Route("RoleGrantGet/{pageNumber}/{pageSize}")]
        public HttpResponseMessage RoleGrantGetAsync(int? pageNumber, int? pageSize)
        {
           

            try
            {
                string command = core.getUrl($"Role/RoleGrantGet/{(pageNumber.HasValue ? pageNumber.Value.ToString() : "1")}/{(pageSize.HasValue ? pageSize.Value.ToString() : "20")}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
        }

        [HttpGet, Route("AuthUserFunctionsGet/{AuthEntityTypeID}")]
        public HttpResponseMessage AuthUserFunctionsGet(int AuthEntityTypeID)
        {
            

            try
            {
                int UserID = Global.GetCurrentUserID(this);
                string command = core.getUrl($"Role/AuthUserFunctionsGet/{UserID.ToString()}/{AuthEntityTypeID.ToString()}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpPost, Route("RoleUpd")]
        public HttpResponseMessage RoleUpd([FromBody] AuthGrantRoleUpdt item)
        {
            

            try
            {
                StringContent parameter = core.Content<AuthGrantRoleUpdt>(item);
                string command = core.getUrl($"Role/RoleUpd");
                return this.CallPost(command, parameter);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpGet, Route("RoleDel/{RoleID}")]
        public HttpResponseMessage RoleDelAsync(int RoleID)
        {
           

            try
            {
                string command = core.getUrl($"Role/RoleDel/{RoleID.ToString()}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
        }
    }
}