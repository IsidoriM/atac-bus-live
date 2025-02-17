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
    [RoutePrefix("TicketUpdate")]
    public class TicketUpdateController : ApiController
    {
        [HttpGet, Route("TicketUpdateGet/{TicketUpdateID}/{TicketUpdateStatusID}/{TicketUpdateTicketID}/" +
                        "{PageNumber}/{PageSize}/{TicketUpdateComment}/{UserID}")]
        public HttpResponseMessage TicketUpdateGet(int TicketUpdateID,
                                                    int TicketUpdateStatusID,
                                                    int TicketUpdateTicketID,
                                                    int PageNumber,
                                                    int PageSize,
                                                    String TicketUpdateComment,
                                                    int UserID)
        {
            try
            {
                List<TicketUpdate> result;
                TicketUpdate_BLL TicketUpdate_bll = new TicketUpdate_BLL();

                result = TicketUpdate_bll.TicketUpdateGet(UserID,
                                                            TicketUpdateID,
                                                            TicketUpdateTicketID,
                                                            DF.Str(TicketUpdateComment),
                                                            TicketUpdateStatusID,
                                                            PageNumber,
                                                            PageSize);
                TicketUpdate_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL TicketUpdate.TicketUpdateGet: " + e.Message, "TicketUpdateGet", "TicketUpdate", "Landscape.TicketManagement", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR TicketUpdate.TicketUpdateGet: " + e.Message, "TicketUpdateGet", "TicketUpdate", "Landscape.TicketManagement", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
        }

        [HttpPost, Route("TicketUpdateUpd")]
        public HttpResponseMessage TicketUpdateUpd(ticketUpdate Item)
        {
            try
            {
                Int32 result;
                TicketUpdate_BLL TicketUpdate_bll = new TicketUpdate_BLL();
                int UserID = Item.UserID;
                Item.item.TicketUpdateUserID = Item.UserID;
                result = TicketUpdate_bll.TicketUpdateUpd(Item.item);
                TicketUpdate_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL TicketUpdate.TicketUpdateUpd: " + e.Message, "TicketUpdateUpd", "TicketUpdate", "Landscape.TicketManagement", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR TicketUpdate.TicketUpdateUpd: " + e.Message, "TicketUpdateUpd", "TicketUpdate", "Landscape.TicketManagement", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

        [HttpGet, Route("TicketUpdateDel/{TicketUpdateID}/{UserID}")]
        public HttpResponseMessage TicketUpdateDel(int TicketUpdateID, int UserID)
        {
            try
            {
                Int32 result;
                TicketUpdate_BLL TicketUpdate_bll = new TicketUpdate_BLL();
                result = TicketUpdate_bll.TicketUpdateDel(UserID, TicketUpdateID);
                TicketUpdate_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL TicketUpdate.TicketUpdateDel: " + e.Message, "TicketUpdateDel", "TicketUpdate", "Landscape.TicketManagement", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR TicketUpdate.TicketUpdateDel: " + e.Message, "TicketUpdateDel", "TicketUpdate", "Landscape.TicketManagement", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }
    }
}