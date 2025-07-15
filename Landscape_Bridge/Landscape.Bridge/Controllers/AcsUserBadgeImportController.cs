using CallBridge;
using corespace;
using Landscape.DB.DAL;
using Landscape.DB.DML;
using System;
using System.Net.Http;
using System.Web.Http;


namespace Landscape.Server.Controllers
{
    [RoutePrefix("AcsUserBadgeImport")]
    public class AcsUserBadgeImportController : ApiController
    {
        [Authorize(Roles = "Admin, AcsOperator, Operator")]
        [HttpGet, Route("GetResponse/{RequestID}")]
        public HttpResponseMessage GetResponse(string RequestID)
        {
            try
            {
                string command = core.getUrl($"AcsUserBadgeImport/GetResponse/{RequestID}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
            
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator")]
        [HttpPost, Route("ImportFile")]
        public HttpResponseMessage ImportFile(AcsFile Item)
        {
            try
            {
                Item.UserID = Global.GetCurrentUserID(this);
                string command = core.getUrl("AcsUserBadgeImport/ImportFile");
                return this.CallPost(command, core.Content<AcsFile>(Item));
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }


            

        }
    }
}
