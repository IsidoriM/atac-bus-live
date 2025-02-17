
using Landscape.DB.BLL;
using Landscape.DB.DAL;
using Landscape.DB.DML;
using Landscape.AccessControl.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using Landscape.LogController;

namespace Landscape.AccessControl.Controllers
{
    [RoutePrefix("AcsMDG")]
    public class AcsMDGController : ApiController
    {

        //[AllowAnonymous] //[Authorize(Roles = "System")]
        [HttpPost, Route("AcsMDGUserBadgeUpd")]
        public HttpResponseMessage AcsMDGUserBadgeUpd(ModelMDGUserBadge Param)
        {
            AcsUser_BLL AcsUser_bll = new AcsUser_BLL();
            var Tran = AcsUser_bll.BeginTran();
            try
            {

                Tenant_BLL auth_bll = new Tenant_BLL();
                var tenant = auth_bll.TenantGet(0, 0, DF.Str(Param.TenantName), 0, 0).Where(x => x.TenantName.Equals(Param.TenantName, StringComparison.InvariantCultureIgnoreCase)).FirstOrDefault();
                if (tenant == null) return ReturnRollBack(AcsUser_bll, "Tenant non Esiste");
                int compId = 0;
                //verifico se esiste una AcsCompany e se non esista la creo
                if (!string.IsNullOrEmpty(Param.AcsUserCompanyName))
                {
                    AcsCompany_BLL AcsCompany_bll = new AcsCompany_BLL();
                    var acsCompany = AcsCompany_bll.AcsCompanyGet(0, DF.Str(Param.AcsUserCompanyName), null, 0, 0).Where(x => x.AcsCompanyName.Equals(Param.AcsUserCompanyName, StringComparison.InvariantCultureIgnoreCase)).FirstOrDefault();
                    AcsCompany_bll.SetTran(Tran);

                    if (acsCompany == null)
                    {
                        acsCompany = new AcsCompany { AcsCompanyID = 0, AcsCompanyName = Param.AcsUserCompanyName };
                        compId = AcsCompany_bll.AcsCompanyUpd(acsCompany);
                        if (compId < 0) return ReturnRollBack(AcsUser_bll, " Errore Creazione Azienda in ACSCompany");
                        //acsCompany.AcsCompanyID = compId;
                    }
                    else
                    {
                        compId = acsCompany.AcsCompanyID;
                    }
                }
                int roleId = 0;
                //verifico se esiste un AcsRole e se non esiste lo creo
                if (!string.IsNullOrEmpty(Param.AcsUserRoleName))
                {
                    AcsRole_BLL AcsRole_bll = new AcsRole_BLL();
                    var acsRole = AcsRole_bll.AcsRoleGet(0, DF.Str(Param.AcsUserRoleName), null, 0, 0).Where(x => x.AcsRoleName.Equals(Param.AcsUserRoleName, StringComparison.InvariantCultureIgnoreCase)).FirstOrDefault();
                    AcsRole_bll.SetTran(Tran);

                    if (acsRole == null)
                    {
                        acsRole = new AcsRole() { AcsRoleID = 0, AcsRoleName = Param.AcsUserRoleName };
                        roleId = AcsRole_bll.AcsRoleUpd(acsRole);
                        //acsRole.AcsRoleID = roleId;
                        if (roleId < 0) return ReturnRollBack(AcsUser_bll, " Errore Creazione Ruolo in ACSRole");

                    }
                    else
                    {
                        roleId = acsRole.AcsRoleID;
                    }
                }
                //controllo tramite cofice fiscale se esiste un utente e se non esiste lo creo
                //se invece esiste aggiorno le informazione che lo riguardano
                var acsUser = AcsUser_bll.AcsUserGet(0, null, null, null, null, DF.Str(Param.AcsUserFiscalCode), null, null,
                                              null, null, null, null, null, null, 0, 0, 0, 0).Where(x => x.AcsUserFiscalCode.Equals(Param.AcsUserFiscalCode, StringComparison.InvariantCultureIgnoreCase)).FirstOrDefault();
                if (acsUser == null)
                {
                    acsUser = new AcsUser
                    {
                        AcsUserID = 0,
                    };

                }

                acsUser.AcsUserName = Param.AcsUserName;
                acsUser.AcsUserLastName = Param.AcsUserLastName;
                acsUser.AcsUserBirthDate = Param.AcsUserBirthDate;
                acsUser.AcsUserBirthPlace = Param.AcsUserBirthPlace;
                acsUser.AcsUserFiscalCode = Param.AcsUserFiscalCode;
                acsUser.AcsUserDocumentNumber = Param.AcsUserDocumentNumber;
                acsUser.AcsUserNote = Param.AcsUserNote;
                acsUser.AcsUserEmail = Param.AcsUserEmail;
                acsUser.AcsUserPhone = Param.AcsUserPhone;
                acsUser.AcsUserIdentCode = Param.AcsUserIdentCode;
                acsUser.AcsUserStartWorkDate = Param.AcsUserStartWorkDate;
                acsUser.AcsUserEndWorkDate = Param.AcsUserEndWorkDate;
                acsUser.AcsUserCompanyID = compId;
                acsUser.AcsUserRoleID = roleId;

                var userId = AcsUser_bll.AcsUserMDGUpd((int)tenant.TenantID, acsUser);
                if (userId < 0)
                {
                    string message = "Errore Creazione Utente ";
                    return ReturnRollBack(AcsUser_bll, message);
                }


                //controllo se esiste il badge e se non esiste lo creo altrimenti lo aggiorno
                AcsBadge_BLL AcsBadge_bll = new AcsBadge_BLL();
                var acsBadge = AcsBadge_bll.AcsBadgeGet(0, (int)tenant.TenantID, 0, null, null, Param.AcsBadgeSN, 0, null, 0, 0, 0).Where(x => x.AcsBadgeSN.Equals(Param.AcsBadgeSN, StringComparison.InvariantCultureIgnoreCase)).FirstOrDefault();
                AcsBadge_bll.SetTran(Tran);


                if (acsBadge == null)
                {

                    acsBadge = new AcsBadge()
                    {
                        AcsBadgeID = 0,
                        AcsBadgeTypeID = 3,//tipo badge
                        AcsBadgeSN = Param.AcsBadgeSN,

                        AcsBadgeTenantID = (int)tenant.TenantID,
                    };

                }

                acsBadge.AcsBadgeCode = Param.AcsBadgeCode;
                acsBadge.AcsBadgeCode2 = Param.AcsBadgeCode2;
                acsBadge.AcsBadgeClassificationID = 1;//Calssificazione DIPENDENTE

                var badgeid = AcsBadge_bll.AcsBadgeUpd((int)tenant.TenantID, acsBadge);
                if (badgeid < 0) return ReturnRollBack(AcsUser_bll, " Errore Creazione badge in ACSBadge");

                //controllo se esiste il collegamento fra badge e user. se non esiste lo creo altrimenti lo aggiorno
                AcsUserBadge_BLL AcsUserBadge_bll = new AcsUserBadge_BLL();
                AcsUserBadge_bll.SetTran(Tran);
                var aub = AcsUserBadge_bll.AcsUserBadgeGet(0, userId, badgeid, null, null, null, null, 0, 0).FirstOrDefault();



                if (aub == null)
                {
                    aub = new AcsUserBadge()
                    {
                        AcsBadgeID = badgeid,
                        AcsUserBadgeActive = true,
                        AcsUserID = userId,
                        //AcsUserBadgeID = 0
                    };
                }
                else
                {
                    var aubDel = AcsUserBadge_bll.AcsUserBadgeDel(aub.AcsUserBadgeID);
                    if (aubDel < 0) return ReturnRollBack(AcsUser_bll, " Errore Eliminazione Collegameto User Badge in ACSUserBadge");
                }
                aub.AcsUserBadgeID = 0;
                aub.AcsUserBadgeDateStart = Param.AcsUserBadgeDateStart;
                aub.AcsUserBadgeDateEnd = Param.AcsUserBadgeDateEnd;

                var aubId = AcsUserBadge_bll.AcsUserBadgeUpd((int)tenant.TenantID, aub);
                if (aubId < 0) return ReturnRollBack(AcsUser_bll, " Errore Creazione Collegameto User Badge in ACSUserBadge");

                AcsUserBadge_bll.CommitTran();
                AcsUserBadge_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, 1);

            }
            catch (SqlException e)
            {
                AcsUser_bll.RollbackTran();
                AcsUser_bll.CloseConnection();
                Log.WriteError("ERROR SQL AcsMDG.AcsMDGUserBadgeUpd: " + e.Message, "AcsMDGUserBadgeUpd", "AcsMDG", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                AcsUser_bll.RollbackTran();
                AcsUser_bll.CloseConnection();
                Log.WriteError("ERROR AcsMDG.AcsMDGUserBadgeUpd: " + e.Message, "AcsMDGUserBadgeUpd", "AcsMDG", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }


        }

        private HttpResponseMessage ReturnRollBack(AcsUser_BLL AcsUser_bll, string message)
        {
            AcsUser_bll.RollbackTran();
            AcsUser_bll.CloseConnection();
            return Request.CreateResponse(HttpStatusCode.BadRequest, message);
        }
    }
}
