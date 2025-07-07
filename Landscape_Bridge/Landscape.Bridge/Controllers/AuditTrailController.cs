using CallBridge;
using CallingClasses;
using corespace;
using DocumentFormat.OpenXml.EMMA;
using Landscape.DB.BLL;
using Landscape.DB.DML;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace Landscape.Server.Controllers
{
    [RoutePrefix("AuditTrail")]
    public class AuditTrailController : ApiController
    {
        [HttpPost, Route("AuditTrailAdd")]
        public HttpResponseMessage AuditTrailAdd(AuditTrail item)
        {
            //AuditTrail request = new AuditTrail()
            //{
            //    AuditTrailUserID = Global.GetCurrentUserID(this),
            //};

            try
            {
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
    }

}