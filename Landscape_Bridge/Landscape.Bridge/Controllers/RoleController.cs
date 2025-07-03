using CallBridge;
using corespace;
using Landscape.DB.DML;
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
            string command = core.getUrl($"Role/RoleGet/{RoleID.ToString()}");
            return bridge.CallGet(command);
        }

        //[Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System, Technician")]
        [HttpGet, Route("RoleGetTags")]
        public HttpResponseMessage RoleGetTagsAsync()
        {
            string command = core.getUrl($"Role/RoleGetTags");
            return bridge.CallGet(command);
        }

        //[Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System, Technician")]
        [HttpGet, Route("RoleGrantGet/{pageNumber}/{pageSize}")]
        public HttpResponseMessage RoleGrantGetAsync(int? pageNumber, int? pageSize)
        {
            string command = core.getUrl($"Role/RoleGrantGet/{(pageNumber.HasValue ? pageNumber.Value.ToString() : "1")}/{(pageSize.HasValue ? pageSize.Value.ToString() : "20")}");
            return bridge.CallGet(command);
        }

        [HttpGet, Route("AuthUserFunctionsGet/{AuthEntityTypeID}")]
        public HttpResponseMessage AuthUserFunctionsGet(int AuthEntityTypeID)
        {
            int UserID = Global.GetCurrentUserID(this);
            string command = core.getUrl($"Role/AuthUserFunctionsGet/{UserID.ToString()}/{AuthEntityTypeID.ToString()}");
            return bridge.CallGet(command);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost, Route("RoleUpd")]
        public HttpResponseMessage RoleUpd([FromBody] AuthGrantRoleUpdt item)
        {
            StringContent parameter = core.Content<AuthGrantRoleUpdt>(item);
            string command = core.getUrl($"Role/RoleUpd");
            return bridge.CallPost(command, parameter);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet, Route("RoleDel/{RoleID}")]
        public HttpResponseMessage RoleDelAsync(int RoleID)
        {
            string command = core.getUrl($"Role/RoleDel/{RoleID.ToString()}");
            return bridge.CallGet(command);
        }
    }
}