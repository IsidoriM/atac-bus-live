using CallBridge;
using CallingClasses;
using corespace;
using DocumentFormat.OpenXml.EMMA;
using Landscape.DB.BLL;
using Landscape.DB.DML;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using WriteLog.Core;

namespace Landscape.Server.Controllers
{
    [RoutePrefix("AuditTrail")]
    public class AuditTrailController : ApiController
    {
        [HttpPost, Route("AuditTrailAdd")]
        public HttpResponseMessage AuditTrailAdd(AuditTrail item)
        {

            try
            {
                var log = FromAuditTrail(item);
                Logging.Insert(log);

                AuditTrail_BLL bll = new AuditTrail_BLL();
                bll.AuditTrailAdd(item);

                return Request.CreateResponse(HttpStatusCode.OK, new
                {
                    Success = true,
                    Message = "AuditTrail salvato correttamente"
                });
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, new
                {
                    Success = false,
                    Message = "Errore durante il salvataggio dell'AuditTrail",
                    Details = ex.Message
                });
            }

        }

        public static LogDati FromAuditTrail(AuditTrail item, Exception ex = null)
        {
            return new LogDati
            {
                Tipo = item.AuditTrailTypeID,
                Err = ex,
                App = new LogPar
                {
                    Logger = item.AuditTrailController,
                    Message = item.AuditTrailMessage
                },
                logCom = new LogParCom
                {
                    IpAdress = item.AuditTrailIPAddress,
                    User = item.AuditTrailUserName,
                    Thread = System.Threading.Thread.CurrentThread.ManagedThreadId.ToString(),
                    Microservizio = item.AuditTrailFunction 
                }
            };
        }


    }

}