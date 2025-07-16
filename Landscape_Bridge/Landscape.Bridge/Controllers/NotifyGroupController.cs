using CallBridge;
using CallingClasses;
using corespace;
using DocumentFormat.OpenXml.Wordprocessing;
using Landscape.DB.BLL;
using Landscape.DB.DAL;
using Landscape.DB.DML;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;
using System.Data.SqlClient;
using System.Collections.Generic;
using Landscape.Bridge.Helpers;

using Landscape.DB.BLL;
using Landscape.DB.DML;
using Landscape.DB.DAL;
using System.Linq;
using CallBridge;
using corespace;
using System.Threading.Tasks;
using CallingClasses;

namespace Landscape.Server.Controllers
{
    [RoutePrefix("NotifyGroup")]
    public class NotifyGroupController : ApiController
    {
        [CustomAuthorize]
        [HttpGet, Route("NotifyGroupGet/{PageNumber}/{PageSize}")]
        public HttpResponseMessage NotifyGroupGetAsync(int PageNumber, int PageSize)
        {
            try
            {
                string command = core.getUrl($"NotifyGroup/NotifyGroupGet/{PageNumber}/{PageSize}/{Global.GetCurrentUserID(this)}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }

            
        }

        [Authorize(Roles = "Admin, Operator")]
        [HttpGet, Route("NotifyLevelGroupGet/{NotifyLevelID}")]
        public HttpResponseMessage NotifyLevelGroupGetAsync(int NotifyLevelID)
        {
           

            try
            {
                string command = core.getUrl($"NotifyGroup/NotifyLevelGroupGet/{NotifyLevelID}/{Global.GetCurrentUserID(this)}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
        }

        // DA IMPLEMANTARE AGGIUNGENDO NELLA PAGINA LA SCELTA DEL TENANT
        //[CustomAuthorize]
        //[HttpPost, Route("NotifyGroupUpd")]
        //public HttpResponseMessage NotifyGroupUpdAsync(NotifyGroup_ALL Item)
        //{
        //    notifyGroup_ALL acs = new notifyGroup_ALL()
        //    {
        //        item = Item,
        //        UserID = Global.GetCurrentUserID(this),
        //        RoleID = Global.GetCurrentRoleID(this)
        //    };
        //    StringContent parameter = core.Content<notifyGroup_ALL>(acs);
        //    string command = core.getUrl("NotifyGroup/NotifyGroupUpd");
        //    return this.CallPost(command, parameter);
        //}

        //[CustomAuthorize]
        //[HttpGet, Route("NotifyGroupDel/{NotifyGroupID}")]
        //public HttpResponseMessage NotifyGroupDelAsync(int NotifyGroupID)
        //{
        //    int UserID = Global.GetCurrentUserID(this);
        //    int RoleID = Global.GetCurrentRoleID(this);
        //    int TenantID = Global.GetCurrentTenantID(this);
        //    string command = core.getUrl($"NotifyGroup/NotifyGroupDel/{NotifyGroupID.ToString()}/{UserID.ToString()}/{RoleID.ToString()}/{TenantID.ToString()}");
        //    return this.CallGet(command);

        //}


    }
}