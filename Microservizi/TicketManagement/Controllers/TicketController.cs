using System;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.BLL;
using Landscape.DB.DML;
using Landscape.DB.DAL;
using CallingClasses;
using Landscape.LogController;

namespace Landscape.TicketManagement.Controllers
{
    [RoutePrefix("Ticket")]
    public class TicketController : ApiController
    {
        [HttpGet, Route("TicketGet/{TicketID}/{SiteID}/{TicketDeviceID}/{TicketAttribID}/{TicketMultiAttribStateID}/{TicketOwnerUserID}/" +
                        "{TicketAssignedUserID}/{TicketTicketMinStatusID}/{TicketTicketMaxStatusID}/{PageNumber}/{PageSize}/{TicketDescr}/{UserID}")]
        public HttpResponseMessage TicketGet(int TicketID,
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
                                                String TicketDescr,
                                                int UserID)
        {
            try
            {
                List<Ticket> result;
                Ticket_BLL Ticket_bll = new Ticket_BLL();

                result = Ticket_bll.TicketGet(UserID,
                                                TicketID,
                                                SiteID,
                                                TicketDeviceID,
                                                TicketAttribID,
                                                TicketMultiAttribStateID,
                                                TicketOwnerUserID,
                                                TicketAssignedUserID,
                                                TicketTicketMinStatusID,
                                                TicketTicketMaxStatusID,
                                                PageNumber,
                                                PageSize,
                                                DF.Str(TicketDescr));
                Ticket_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL Ticket.TicketGet: " + e.Message, "TicketGet", "Ticket", "Landscape.TicketManagement", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR Ticket.TicketGet: " + e.Message, "TicketGet", "Ticket", "Landscape.TicketManagement", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
        }

        [HttpPost, Route("TicketUpd")]
        public HttpResponseMessage TicketUpd(ticket Item)
        {
            try
            {
                Int32 result;
                bool StatusChanged = false;
                Ticket_BLL Ticket_bll = new Ticket_BLL();
                int UserID = Item.UserID;
                result = Ticket_bll.TicketUpd(UserID, Item.item, ref StatusChanged);
                Ticket_bll.CloseConnection();

                if (result > 0)
                {
                    //StatusController.SetSiteLastUpdate(Item.item.SiteID); // save the last update date for the device site
                    new System.Threading.Thread(() =>
                    {
                        //NON GESTITO AL MOMENTO
                      //  if (StatusChanged)
                      //      Notifier.NotifyTicket(Item.item.TicketID); // send notifications
                    }).Start();
                }

                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL Ticket.TicketUpd: " + e.Message, "TicketUpd", "Ticket", "Landscape.TicketManagement", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR Ticket.TicketUpd: " + e.Message, "TicketUpd", "Ticket", "Landscape.TicketManagement", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

        [HttpGet, Route("TicketDel/{TicketID}/{UserID}")]
        public HttpResponseMessage TicketDel(int TicketID, int UserID)
        {
            try
            {
                Int32 result;
                Ticket_BLL Ticket_bll = new Ticket_BLL();
                result = Ticket_bll.TicketDel(UserID, TicketID);
                Ticket_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL Ticket.TicketDel: " + e.Message, "TicketDel", "Ticket", "Landscape.TicketManagement", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR Ticket.TicketDel: " + e.Message, "TicketDel", "Ticket", "Landscape.TicketManagement", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }
    }
}