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
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;

namespace Landscape.Server.Controllers
{
    [RoutePrefix("NotifyTime")]
    public class NotifyTimeController : ApiController
    {
        [Authorize(Roles = "Admin, Operator")]
        [HttpGet, Route("NotifyTimeGet/{NotifyTimeID}/{NotifyTimeName}/{NotifyTimeHourStart}/{NotifyTimeHourEnd}/{PageNumber}/{PageSize}")]
        public HttpResponseMessage NotifyTimeGetAsync(int NotifyTimeID, string NotifyTimeName, string NotifyTimeHourStart, string NotifyTimeHourEnd,
            int PageNumber, int PageSize)
        {
            try
            {
                string command = core.getUrl($"NotifyTime/NotifyTimeGet/{NotifyTimeID.ToString()}/{NotifyTimeName}/{NotifyTimeHourStart}/{NotifyTimeHourEnd}/{PageNumber.ToString()}/{PageSize.ToString()}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
           
        }

        [Authorize(Roles = "Admin, Operator")]
        [HttpPost, Route("NotifyTimeUpd")]
        public HttpResponseMessage NotifyTimeUpdAsync(NotifyTime Item)
        {
            try
            {
                notifyTime acs = new notifyTime()
                {
                    item = Item,
                    UserID = Global.GetCurrentUserID(this),
                    RoleID = Global.GetCurrentRoleID(this)
                };
                StringContent parameter = core.Content<notifyTime>(acs);
                string command = core.getUrl("NotifyTime/NotifyTimeUpd");
                return this.CallPost(command, parameter);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }


           
        }

        [Authorize(Roles = "Admin, Operator")]
        [HttpGet, Route("NotifyTimeDel/{NotifyTimeID}")]
        public HttpResponseMessage NotifyTimeDelAsync(int NotifyTimeID)
        {
            try
            {
                int UserID = Global.GetCurrentUserID(this);
                int RoleID = Global.GetCurrentRoleID(this);
                string command = core.getUrl($"NotifyTime/NotifyTimeDel/{NotifyTimeID.ToString()}/{UserID.ToString()}/{RoleID.ToString()}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }

           
        }
    }
}
