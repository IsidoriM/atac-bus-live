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
using CallingClasses;
using Landscape.DB.DAL;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;
using System.Dynamic;
using Landscape.DB.DML.Dashboard.Request;
using Landscape.DB.DML.AuditTrailFilter;
using DocumentFormat.OpenXml.Office2016.Excel;

namespace Landscape.Server.Controllers
{
    [RoutePrefix("AuditTrail")]
    public class AuditTrailController : ApiController
    {
        static void AddTrail(AuditTrail item)
        {

            var log = FromAuditTrail(item);
            Logging.Insert(log);

            AuditTrail_BLL bll = new AuditTrail_BLL();
            bll.AuditTrailAdd(item);
            bll.CloseConnection();
        }

        
        public static void Add(ApiController api,
                            AdtAction AuditTrailActionTypeID,
                            AdtType AuditTrailTypeID,
                            int TenantID,
                            AdtEntityType AuditTrailEntityTypeID,
                            HttpRequestMessage request,
                            dynamic item,
                            string AuditTrailGroupID = "")
        {
           Add((System.Security.Claims.ClaimsIdentity)api.User.Identity,
                AuditTrailActionTypeID,
                AuditTrailTypeID,
                TenantID,
                AuditTrailEntityTypeID,
                request,
                item,
                AuditTrailGroupID);
        }

        public static void Add(System.Security.Claims.ClaimsIdentity claims,
                            AdtAction AuditTrailActionTypeID,
                            AdtType AuditTrailTypeID,
                            int TenantID,
                            AdtEntityType AuditTrailEntityTypeID,
                            HttpRequestMessage request,
                            dynamic item,
                            string AuditTrailGroupID = "")
        {
            dynamic auditTrailDml = new ExpandoObject();

            if(claims == null)
                throw new Exception("AuditTrail.Add : il parametro claims non può essere null");
            
            int userID = Convert.ToInt32(claims?.FindFirst("OneUserID")?.Value ?? "0");
            int roleid = Convert.ToInt32(claims?.FindFirst("OneRoleID")?.Value ?? "0");
            string ipAddr = claims?.FindFirst("OneClientIP")?.Value ?? string.Empty;
            string sessId = claims?.FindFirst("OneSessionID")?.Value ?? string.Empty;
            string userName = claims?.FindFirst("OneUserName")?.Value ?? string.Empty;
            string givenName = claims?.FindFirst("OneUserGivenName")?.Value ?? string.Empty;
            string surname = claims?.FindFirst("OneUserSurname")?.Value ?? string.Empty;

            AdtClient.PrepareDML(request, ref auditTrailDml, item, AuditTrailActionTypeID, AuditTrailTypeID, AuditTrailEntityTypeID,
                                TenantID, userID, userName, givenName,
                                surname, ipAddr,
                                sessId, AuditTrailGroupID);

            AddTrail(JsonConvert.DeserializeObject<AuditTrail>(JsonConvert.SerializeObject(auditTrailDml)));
        }

        [HttpPost, Route("AuditTrailAdd")]
        public HttpResponseMessage AuditTrailAdd(AuditTrail item)
        {
            try
            {
                AddTrail(item);
             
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
            string user = $"{item.AuditTrailUserGivenName} {item.AuditTrailUserSurname}";
            user = user.Length < 2 ? "" : $"({user})";

            return new LogDati
            {
                Tipo = (AdtType)item.AuditTrailTypeID,
                App = new LogPar
                {
                    Logger = item.AuditTrailController,
                    Message = item.AuditTrailMessage
                },
                logCom = new LogParCom
                {
                    IpAdress = item.AuditTrailIPAddress,
                    User = $"{item.AuditTrailUserName}{user}",
                    Thread = $"{((AdtEntityType)item.AuditTrailEntityID)}.{((AdtAction)item.AuditTrailActionTypeID)}",
                    Microservizio = $"{item.AuditTrailController}.{item.AuditTrailFunction}"
                }
            };
        }

        [HttpPost, Route("AuditTrailFilterGet")]
        public HttpResponseMessage AuditTrailFilterGet(AuditTrailFilter param)
        {

            AuditTrailFilterRequest request = new AuditTrailFilterRequest()
            {
                Param = param,
                UserID = Global.GetCurrentUserID(this)
            };

            StringContent parameter = core.Content<AuditTrailFilterRequest>(request);

            string command = core.getUrl($"AuditTrail/AuditTrailFilterGet");
            return this.CallPost(command, parameter);
        }


    }

}