using System;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.BLL;
using Landscape.DB.DML;
using Landscape.DB.DAL;
using CallBridge;
using corespace;
using System.Threading.Tasks;
using CallingClasses;

namespace Landscape.Server.Controllers
{
    [RoutePrefix("TicketUpdate")]
    public class TicketUpdateController : ApiController
    {
        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System, Technician")]
        [HttpGet, Route("TicketUpdateGet/{TicketUpdateID}/{TicketUpdateStatusID}/{TicketUpdateTicketID}/" +
                        "{PageNumber}/{PageSize}/{TicketUpdateComment}")]
        public HttpResponseMessage TicketUpdateGetAsync(int TicketUpdateID,
                                                    int TicketUpdateStatusID,
                                                    int TicketUpdateTicketID,
                                                    int PageNumber,
                                                    int PageSize,
                                                    String TicketUpdateComment)
        {
            int UserID = Global.GetCurrentUserID(this);
            string command = core.getUrl($"TicketUpdate/TicketUpdateGet/{TicketUpdateID.ToString()}/{TicketUpdateStatusID.ToString()}/{TicketUpdateTicketID.ToString()}/" +
                        $"{PageNumber.ToString()}/{PageSize.ToString()}/{TicketUpdateComment}/{UserID.ToString()}");
            return bridge.CallGet(command);
        }

        [Authorize(Roles = "Admin, Operator, Technician")]
        [HttpPost, Route("TicketUpdateUpd")]
        public HttpResponseMessage TicketUpdateUpdAsync(TicketUpdate Item)
        {
            ticketUpdate acs = new ticketUpdate()
            {
                item = Item,
                UserID = Global.GetCurrentUserID(this),
                RoleID = Global.GetCurrentRoleID(this),
                TenantID = Global.GetCurrentTenantID(this),
            };
            StringContent parameter = core.Content<ticketUpdate>(acs);
            string command = core.getUrl("TicketUpdate/TicketUpdateUpd");
            return bridge.CallPost(command, parameter);
        }

        [Authorize(Roles = "Admin, Operator, Technician")]
        [HttpGet, Route("TicketUpdateDel/{TicketUpdateID}")]
        public HttpResponseMessage TicketUpdateDelAsync(int TicketUpdateID)
        {
            int UserID = Global.GetCurrentUserID(this);
            string command = core.getUrl($"TicketUpdate/TicketUpdateDel/{TicketUpdateID.ToString()}/{UserID.ToString()}");
            return bridge.CallGet(command);
        }
    }
}