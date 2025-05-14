using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web;
using System.Web.Http;
using CallingClasses;
using Landscape.DB.BLL;
using Landscape.DB.DAL;
using Landscape.DB.DML;
using Landscape.LogController;
namespace Landscape.AccessControl.Controllers
{
    [RoutePrefix("AcsUserBadgeDelivery")]
    public class AcsUserBadgeDeliveryController : ApiController
    {
        // GET: AcsUserBadgeDelivery
        //[AllowAnonymous] //[Authorize(Roles = "Admin, AcsOperator, Operator")]
        [HttpGet, Route("AcsUserBadgeDeliveryGet/{TenantID}/{AcsUserBadgeDeliveryID}/{AcsBadgeID}/{AcsBadgeCode}/{AcsUserName}/{AcsUserID}/{AcsUserLastName}/{AcsUserEmail}" +
            "/{AcsDeliveryToken}/{DateFrom}/{DateTo}/{PageNumber}/{PageSize}")]
        public HttpResponseMessage AcsUserBadgeDeliveryGet(int TenantID, int AcsUserBadgeDeliveryID, int AcsBadgeID, string AcsBadgeCode, string AcsUserName,
            int AcsUserID, string AcsUserLastName, string AcsUserEmail, string AcsDeliveryToken, string DateFrom, string DateTo, int PageNumber, int PageSize)
        {

            try
            {
                List<AcsUserBadgeDelivery> result;
                AcsUserBadgeDelivery_BLL AcsUserBadgeDelivery_BLL = new AcsUserBadgeDelivery_BLL();
                result = AcsUserBadgeDelivery_BLL.AcsUserBadgeDeliveryGet(TenantID, AcsUserBadgeDeliveryID, AcsBadgeID, DF.Str(AcsBadgeCode), DF.Str(AcsUserName), AcsUserID
                    , DF.Str(AcsUserLastName), DF.Str(AcsUserEmail), DF.Str(AcsDeliveryToken), DF.Dt(DateFrom), DF.Dt(DateTo), null, PageNumber, PageSize);
                AcsUserBadgeDelivery_BLL.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL AcsBadge.AcsUserBadgeDeliveryGet: " + e.Message, "AcsUserBadgeDeliveryGet", "AcsUserBadgeDelivery", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR AcsBadge.AcsUserBadgeDeliveryGet: " + e.Message, "AcsUserBadgeDeliveryGet", "AcsUserBadgeDelivery", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
        }

        [Route]
        [HttpGet, Route("AcsUserBadgeDeliveryGet/{AcsUserDeviceMobileInfo}/{AcsDeliveryToken}/{TenantID}")]
        public HttpResponseMessage AcsUserBadgeDeliveryGetBadge(string AcsUserDeviceMobileInfo, string AcsDeliveryToken, int TenantID)
        {
            try
            {
                if (!Global.EnableTokenMobile)
                {
                    return Request.CreateResponse(HttpStatusCode.MethodNotAllowed);
                }
                AcsUserBadgeDelivery result;
                AcsUserBadgeDelivery_BLL AcsUserBadgeDelivery_BLL = new AcsUserBadgeDelivery_BLL();
                //controllo l'esistenza del token
                result = AcsUserBadgeDelivery_BLL.AcsUserBadgeDeliveryGet(0, 0, 0, null, null, 0
                    , null, null, DF.Str(AcsDeliveryToken), null, null, DateTime.UtcNow, 0, 0).FirstOrDefault();
                //inserisce informazioni telefono e la data di utilizzo del token sul db e ritorno ok se si può fare
                if (result != null && (result.AcsDeliveryTokenExpiredDate > DateTime.UtcNow || result.AcsDeliveryTokenExpiredDate == null))
                {
                    result.AcsUserDeviceMobileInfo = AcsUserDeviceMobileInfo;
                    result.AcsDeliveryTokenUsedDate = DateTime.UtcNow;
                    AcsUserBadgeDelivery_BLL.AcsUserBadgeDeliveryUpd(TenantID, result);
                    AcsUserBadgeDelivery_BLL.CloseConnection();
                    return Request.CreateResponse(HttpStatusCode.OK, result);
                }
                else
                {
                    AcsUserBadgeDelivery_BLL.CloseConnection();
                    return Request.CreateResponse(HttpStatusCode.BadRequest);
                }

            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL AcsBadge.AcsUserBadgeDeliveryGet: " + e.Message, "AcsUserBadgeDeliveryGet", "AcsUserBadgeDelivery", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR AcsBadge.AcsUserBadgeDeliveryGet: " + e.Message, "AcsUserBadgeDeliveryGet", "AcsUserBadgeDelivery", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
        }

        [HttpPost, Route("AcsUserBadgeDeliveryUpd")]
        public HttpResponseMessage AcsUserBadgeDeliveryUpd(acsUserBadgeDelivery Item)
        {
            try
            {
                var okSendemail = false;
                if (!Global.EnableTokenMobile)
                {
                    return Request.CreateResponse(HttpStatusCode.MethodNotAllowed);
                }
                int result;
                AcsUserBadgeDelivery_BLL AcsUserBadgeDelivery_bll = new AcsUserBadgeDelivery_BLL();
                #region RDD LoggerOperator
                LoggerOperator lo = new LoggerOperator(
                   Item.item.AcsUserBadgeDeliveryID > 0 ? LoggerOperator.Crud.UPDATE : LoggerOperator.Crud.CREATE,
                   LoggerOperator.Entity.ACS_BADGE,
                   Item.UserID, Item.RoleID, Item.TenantID,
                   AcsUserBadgeDelivery_bll);
                #endregion


                AcsBadge badge;
                AcsBadge_BLL AcsBadge_bll = new AcsBadge_BLL();
                badge = AcsBadge_bll.AcsBadgeGet(0, Item.TenantID, Item.item.AcsBadgeID, null, null, null, 6, null, 0, 0, 0).FirstOrDefault();
                if (badge == null)
                {
                    return Request.CreateResponse(HttpStatusCode.BadRequest);
                }
                //RDD qui c'è il troncamento dei primi due zeri che non servono per l'invio badge via app ma servono al controllore per verificare, su Landscape, il badge letto dove aggiunge di default due zeri
                if (!badge.AcsBadgeCode.StartsWith("00"))
                {
                    var msg = "mobile badge non inzia con due zeri: " + badge.AcsBadgeCode;
                    Log.WriteError("ERROR SQL AcsBadge.AcsUserBadgeDeliveryUpd: " + msg, "AcsUserBadgeDeliveryUpd", "AcsUserBadgeDelivery", "Landscape.AccessControl", null);
                    if (ONE_Config.DebugMode)
                        return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, msg);
                    else
                        return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, msg);
                }
                Item.item.AcsBadgeCode = badge.AcsBadgeCode.Substring(2);

                AcsBadge_bll.CloseConnection();

                if (Item.item.AcsUserBadgeDeliveryID > 0) lo.SetOldValue(Item.item.AcsUserBadgeDeliveryID);
                else
                {
                    var olds = AcsUserBadgeDelivery_bll.AcsUserBadgeDeliveryGet(0, 0, 0, null, null, 0
                   , null, DF.Str(Item.item.AcsUserEmail), null, null, null, DateTime.UtcNow, 0, 0);
                    foreach (var old in olds)
                    {
                        old.AcsDeliveryTokenExpiredDate = DateTime.UtcNow;
                        AcsUserBadgeDelivery_bll.AcsUserBadgeDeliveryUpd(Item.TenantID, old);
                    }

                    var ubdValid = AcsUserBadgeDelivery_bll.AcsUserBadgeDeliveryGet(0, 0, 0, null, null, 0
                  , null, null, null, null, null, DateTime.UtcNow, 0, 0).Select(y => y.AcsDeliveryToken).ToList();
                    var tokenValido = false;
                    var numIter = 100000;
                    var iIter = 0;
                    string tok = null;
                    while (!tokenValido && iIter < numIter)
                    {
                        Random r = new Random();
                        var x = r.Next(0, 1000000);
                        var s = x.ToString("000000");
                        if (!ubdValid.Contains(s))
                        {
                            tokenValido = true;
                            tok = s;
                        }
                        iIter++;
                    }
                    if (!tokenValido)
                    {
                        Log.WriteError("ERROR SQL AcsBadge.AcsUserBadgeDeliveryUpd: " + "nessun token generato è senza conflitto", "AcsUserBadgeDeliveryUpd", "AcsUserBadgeDelivery", "Landscape.AccessControl", null);
                        if (ONE_Config.DebugMode)
                            return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, "nessun token generato è senza conflitto"));
                        else
                            return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, "nessun token generato è senza conflitto"));
                    }
                    Item.item.AcsDeliveryToken = tok;
                    Item.item.AcsDeliveryDate = DateTime.UtcNow;
                    if (Global.TokenMobileExpirationInHours > 0)
                        Item.item.AcsDeliveryTokenExpiredDate = DateTime.UtcNow.AddHours(Global.TokenMobileExpirationInHours);

                    //chiamare l'api nel microservizio AlarmNotifications
                    //okSendemail = Notifier.NotifyUserBadgeMobileUrl(Item.item);

                    okSendemail = false;
                }

                if (okSendemail)
                {

                    result = AcsUserBadgeDelivery_bll.AcsUserBadgeDeliveryUpd(Item.TenantID, Item.item);
                    #region RDD LoggerOperator
                    lo.SetNewValue(result);
                    lo.StoreLog();
                    #endregion
                    AcsUserBadgeDelivery_bll.CloseConnection();
                    return Request.CreateResponse(HttpStatusCode.OK, result);
                }
                else
                {
                    if (ONE_Config.DebugMode)
                        return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, "Invio email fallito"));
                    else
                        return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
                }
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL AcsBadge.AcsUserBadgeDeliveryUpd: " + e.Message, "AcsUserBadgeDeliveryUpd", "AcsUserBadgeDelivery", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR AcsBadge.AcsUserBadgeDeliveryUpd: " + e.Message, "AcsUserBadgeDeliveryUpd", "AcsUserBadgeDelivery", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

        [HttpGet, Route("AcsUserBadgeDeliveryDel/{AcsUserBadgeDeliveryID}/{UserID}/{RoleID}/{TenantID}")]
        public HttpResponseMessage AcsUserBadgeDeliveryDel(int AcsUserBadgeDeliveryID, int UserID, int RoleID, int TenantID)
        {
            try
            {
                if (!Global.EnableTokenMobile)
                {
                    return Request.CreateResponse(HttpStatusCode.MethodNotAllowed);
                }
                int result;
                AcsUserBadgeDelivery_BLL AcsUserBadgeDelivery_bll = new AcsUserBadgeDelivery_BLL();
                //RDD LoggerOperator Start
                LoggerOperator lo = new LoggerOperator(LoggerOperator.Crud.DELETE,
                    LoggerOperator.Entity.ACS_BADGE,
                    UserID, RoleID, TenantID,
                    AcsUserBadgeDelivery_bll); lo.SetOldValue(AcsUserBadgeDeliveryID);
                //RDD LoggerOperator Finish
                result = AcsUserBadgeDelivery_bll.AcsUserBadgeDeliveryDel(TenantID, AcsUserBadgeDeliveryID);
                //RDD LoggerOperator Start
                lo.StoreLog();
                //RDD LoggerOperator Finish
                AcsUserBadgeDelivery_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL AcsUserBadgeDelivery.AcsUserBadgeDeliveryDel: " + e.Message, "AcsUserBadgeDeliveryDel", "AcsUserBadgeDelivery", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR AcsUserBadgeDelivery.AcsUserBadgeDeliveryDel: " + e.Message, "AcsUserBadgeDeliveryDel", "AcsUserBadgeDelivery", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
        }
    }
}