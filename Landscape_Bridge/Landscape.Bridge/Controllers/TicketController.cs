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
    [RoutePrefix("Ticket")]
    public class TicketController : ApiController
    {
        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System, Technician")]
        [HttpGet, Route("TicketGet/{TicketID}/{SiteID}/{TicketDeviceID}/{TicketAttribID}/{TicketMultiAttribStateID}/{TicketOwnerUserID}/" +
                        "{TicketAssignedUserID}/{TicketTicketMinStatusID}/{TicketTicketMaxStatusID}/{PageNumber}/{PageSize}/{TicketDescr}")]
        public HttpResponseMessage TicketGetAsync(int TicketID,
                                                int SiteID,
                                                int TicketDeviceID,
                                                int TicketAttribID,
                                                int TicketMultiAttribStateID,
                                                int TicketOwnerUserID,
                                                int TicketAssignedUserID,
                                                int TicketTicketMinStatusID,
                                                int TicketTicketMaxStatusID,
                                                int PageNumber,
                                                int PageSize,
                                                String TicketDescr)
        {
            try
            {
                int UserID = Global.GetCurrentUserID(this);
                string command = core.getUrl($"Ticket/TicketGet/{TicketID.ToString()}/{SiteID.ToString()}/{TicketDeviceID.ToString()}/{TicketAttribID.ToString()}/{TicketMultiAttribStateID.ToString()}/{TicketOwnerUserID.ToString()}/" +
                            $"{TicketAssignedUserID.ToString()}/{TicketTicketMinStatusID.ToString()}/{TicketTicketMaxStatusID.ToString()}/{PageNumber.ToString()}/{PageSize.ToString()}/{TicketDescr}/{UserID.ToString()}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
        }

        [Authorize(Roles = "Admin, Operator, Technician")]
        [HttpPost, Route("TicketUpd")]
        public HttpResponseMessage TicketUpdAsync(Ticket Item)
        {
            try
                    {
                     ticket acs = new ticket()
                    {
                        item = Item,
                        UserID = Global.GetCurrentUserID(this),
                        RoleID = Global.GetCurrentRoleID(this)
                    };
                    StringContent parameter = core.Content<ticket>(acs);
                    string command = core.getUrl("Ticket/TicketUpd");
                    return this.CallPost(command, parameter);
                    }

                    catch (Exception e)
                    {
                        return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
                    }
        }

        [Authorize(Roles = "Admin")]
        [HttpGet, Route("TicketDel/{TicketID}")]
        public HttpResponseMessage TicketDelAsync(int TicketID)
        {
            try
            {
                int UserID = Global.GetCurrentUserID(this);
                string command = core.getUrl($"Ticket/TicketDel/{TicketID.ToString()}/{UserID.ToString()}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
            
        }
    }
}