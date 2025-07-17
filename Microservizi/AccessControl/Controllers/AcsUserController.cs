using CsvHelper;
using CsvHelper.Configuration;
using Landscape.DB.BLL;
using Landscape.DB.DAL;
using Landscape.DB.DML;
using Landscape.AccessControl.Models.CSVModels;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using CallingClasses;
using Landscape.LogController;
using Landscape.DB.DML.PersonFilter;

namespace Landscape.AccessControl.Controllers
{
    [RoutePrefix("AcsUser")]
    public class AcsUserController : ApiController
    {
        //[AllowAnonymous] //[Authorize(Roles = "Admin, AcsOperator, Operator, System")]
        [HttpGet, Route("AcsUserGet/{AcsUserID}/{AcsUserName}/{AcsUserLastName}/{AcsUserBirthDate}" +
            "/{AcsUserBirthPlace}/{AcsUserFiscalCode}/{AcsUserDocumentNumber}/{AcsUserNote}" +
            "/{AcsUserEmail}/{AcsUserPhone}/{AcsBadge}/{AcsUserIdentCode}/{AcsUserStartWorkDate}/{AcsUserEndWorkDate}/{AcsUserCompanyID}/{AcsUserRoleID}/{PageNumber}/{PageSize}")]
        public HttpResponseMessage AcsUserGet(int AcsUserID, string AcsUserName, string AcsUserLastName,
            string AcsUserBirthDate, string AcsUserBirthPlace, string AcsUserFiscalCode, string AcsUserDocumentNumber,
            string AcsUserNote, string AcsUserEmail, string AcsUserPhone, string AcsBadge, string AcsUserIdentCode, string AcsUserStartWorkDate, string AcsUserEndWorkDate, int AcsUserCompanyID, int AcsUserRoleID, int PageNumber, int PageSize)
        {
            try
            {
                List<AcsUser> result;
                AcsUser_BLL AcsUser_bll = new AcsUser_BLL();
                result = AcsUser_bll.AcsUserGet(AcsUserID, DF.Str(AcsUserName), DF.Str(AcsUserLastName), DF.Str(AcsUserBirthDate),
                                                DF.Str(AcsUserBirthPlace), DF.Str(AcsUserFiscalCode), DF.Str(AcsUserDocumentNumber), DF.Str(AcsUserNote),
                                                DF.Str(AcsUserEmail), DF.Str(AcsUserPhone), DF.Str(AcsBadge), DF.Str(AcsUserIdentCode), DF.Dt(AcsUserStartWorkDate), DF.Dt(AcsUserEndWorkDate), AcsUserCompanyID, AcsUserRoleID, PageNumber, PageSize);
                AcsUser_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }


        }

        [HttpPost, Route("AcsUserUpd")]
        public HttpResponseMessage AcsUserUpd(acsUser Item)
        {
            try
            {
                int result;
                AcsUser_BLL AcsUser_bll = new AcsUser_BLL();
                result = AcsUser_bll.AcsUserUpd(Item.UserID, Item.item);

                AcsUser_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }

        }

        [HttpPost, Route("AcsUserUpd_ALL")]
        public HttpResponseMessage AcsUserUpd_ALL(acsUser_ALL Item)
        {
            string adtGroupID = AdtClient.NewGroupID();
            bool add = Item.item.AcsUserID == 0;
            AcsUser_BLL AcsUser_bll = new AcsUser_BLL();
            var Tran = AcsUser_bll.BeginTran();

            AcsUserBadge_BLL AcsUserBadge_bll = new AcsUserBadge_BLL();
            AcsUserBadge_bll.SetTran(Tran);

            AcsBadge_BLL AcsBadge_bll = new AcsBadge_BLL();
            AcsBadge_bll.SetTran(Tran);

            AcsBadgeCategory_BLL AcsBadgeCategory_bll = new AcsBadgeCategory_BLL();
            AcsBadgeCategory_bll.SetTran(Tran);

            try
            {
                int result;
                result = 200;
                AcsUser Au = new AcsUser
                {
                    AcsUserID = Item.item.AcsUserID,
                    AcsUserName = Item.item.AcsUserName,
                    AcsUserLastName = Item.item.AcsUserLastName,
                    AcsUserBirthDate = Item.item.AcsUserBirthDate,
                    AcsUserBirthPlace = Item.item.AcsUserBirthPlace,
                    AcsUserFiscalCode = Item.item.AcsUserFiscalCode,
                    AcsUserDocumentNumber = Item.item.AcsUserDocumentNumber,
                    AcsUserNote = Item.item.AcsUserNote,
                    AcsUserEmail = Item.item.AcsUserEmail,
                    AcsUserPhone = Item.item.AcsUserPhone,
                    AcsUserIdentCode = Item.item.AcsUserIdentCode,
                    AcsUserStartWorkDate = Item.item.AcsUserStartWorkDate,
                    AcsUserEndWorkDate = Item.item.AcsUserEndWorkDate,
                    AcsUserCompanyID = Item.item.AcsUserCompanyID,
                    AcsUserRoleID = Item.item.AcsUserRoleID,
                    GenderID = Item.item.GenderID,
                    AcsUserTypeID = Item.item.AcsUserTypeID,
                    AcsUserOperUnit = Item.item.AcsUserOperUnit,
                    AcsUserTenantID = Item.item.AcsUserTenantID
                };

                result = AcsUser_bll.AcsUserUpd(Item.UserID, Au);
                AcsUser u = AcsUser_bll.AcsUserGet(result, null, null, null, null, null, null, null, null, null, null, null, null, null, 0, 0, 0, 0).FirstOrDefault();
                AdtClient.Add(add ? AdtAction.ADD : AdtAction.UPD, AdtType.INFO, u.AcsUserTenantID, AdtEntityType.ACS_USER, Request, u, adtGroupID);

                if (result > 0)
                {
                    foreach (var userBadge in Item.item.AcsUserBadges)
                    {
                        userBadge.AcsUserID = result;
                        int AcsBadgeID = userBadge.AcsBadgeID;
                        int resultUb = AcsUserBadge_bll.AcsUserBadgeUpd(Item.UserID, userBadge);

                        if (resultUb > 0)
                        {
                            if (Item.item.AcsUserBadge_AcsCategory.TryGetValue(AcsBadgeID, out List<int> lCat))
                            {
                                foreach (var cat in lCat)
                                {
                                    AcsBadgeCategory abc = new AcsBadgeCategory()
                                    {
                                        AcsCategoryID = cat,
                                        AcsBadgeID = AcsBadgeID
                                    };
                                    int resultBc = AcsBadgeCategory_bll.AcsBadgeCategoryUpd(-1, abc);
                                    if (resultBc > 0)
                                    {
                                    }
                                    else
                                    {
                                        AdtClient.Add(AdtAction.UPD, AdtType.ERROR, u.AcsUserTenantID, AdtEntityType.ACS_BADGE_CATEGORY, Request, abc, adtGroupID);
                                        AcsBadgeCategory_bll.RollbackTran();
                                        AcsBadgeCategory_bll.CloseConnection();
                                        return Request.CreateResponse(HttpStatusCode.OK, resultBc);
                                    }
                                };
                            }
                        }
                        else
                        {
                            AdtClient.Add(AdtAction.UPD, AdtType.ERROR, u.AcsUserTenantID, AdtEntityType.ACS_USER_BADGE, Request, userBadge, adtGroupID);
                            AcsUserBadge_bll.RollbackTran();
                            AcsUserBadge_bll.CloseConnection();
                            return Request.CreateResponse(HttpStatusCode.OK, resultUb);
                        }
                    }

                    List<AcsUserBadge> assignedBadges = AcsUserBadge_bll.AcsUserBadgeGet(0, Au.AcsUserID,  0, null, null, null, null, 0, 0);

                    foreach(AcsUserBadge b in assignedBadges)
                    {
                        b.AcsUserBadgeRevalHours = b.AcsUserBadgeRevalHours / 60;
                        AdtClient.Add(AdtAction.UPD, AdtType.INFO, u.AcsUserTenantID, AdtEntityType.ACS_USER_BADGE, Request, b, adtGroupID);

                        List<AcsBadgeCategory> assignedCat = AcsBadgeCategory_bll.AcsBadgeCategoryGet(-1, 0, b.AcsBadgeID, 0, 0, 0);

                        foreach (AcsBadgeCategory c in assignedCat)
                        {
                            AdtClient.Add(AdtAction.UPD, AdtType.INFO, u.AcsUserTenantID, AdtEntityType.ACS_BADGE_CATEGORY, Request, c, adtGroupID);
                        }
                    }

                    AcsUserBadge_bll.CommitTran();
                    AcsUserBadge_bll.CloseConnection();
                    return Request.CreateResponse(HttpStatusCode.OK, result);
                }
                else
                {
                    AdtClient.Add(add ? AdtAction.ADD : AdtAction.UPD, AdtType.ERROR, u.AcsUserTenantID, AdtEntityType.ACS_USER, Request, u, adtGroupID);
                    AcsUser_bll.RollbackTran();
                    AcsUser_bll.CloseConnection();
                    return Request.CreateResponse(HttpStatusCode.OK, result);
                }

            }
            catch (Exception e)
            {
                AcsUser_bll.RollbackTran();
                AcsUser_bll.CloseConnection();

               return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }


        }

        [HttpGet, Route("AcsUserDel/{AcsUserID}/{UserID}/{RoleID}")]
        public HttpResponseMessage AcsUserDel(int AcsUserID, int UserID, int RoleID)
        {
            try
            {
                int result;
                AcsUser_BLL AcsUser_bll = new AcsUser_BLL();

                AcsUser u = AcsUser_bll.AcsUserGet(AcsUserID, null, null, null, null, null, null, null, null, null, null, null, null, null, 0, 0, 0, 0).FirstOrDefault();
                AdtClient.Add(AdtAction.DEL, AdtType.INFO, u.AcsUserTenantID, AdtEntityType.ACS_USER, Request, u);

                result = AcsUser_bll.AcsUserDel(UserID, AcsUserID);

                AcsUser_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }


        }

        [HttpPost, Route("AcsUserCSVUpload")]
        public HttpResponseMessage AcsUserCSVUpload(badgeCSVUpl fileCsv)
        {

            AcsUser_BLL AcsUser_bll = new AcsUser_BLL();
            CsvResponse response = new CsvResponse() { Code = 0, Message = "", Value = "" };
            try
            {
                Log.WriteInfo("Start call AcsUserCSVUpload", "AcsUserCSVUpload", "AcsUser", "Landscape.AccessControl");
                if (!Global.EnableImport)
                {
                    Log.WriteError("ERROR Not Enable AcsBadge.AcsBadgeCSVUpload ", "AcsUserCSVUpload", "AcsUser", "Landscape.AccessControl", null);
                    return Request.CreateResponse(HttpStatusCode.MethodNotAllowed);
                }
                CsvConfiguration config = new CsvConfiguration(CultureInfo.InvariantCulture);
                AcsUser_bll.BeginTran();
                config.Delimiter = ";";
                AcsCompany_BLL AcsCompany_bll = new AcsCompany_BLL();
                var companies = AcsCompany_bll.AcsCompanyGet(0, null, null, 0, 0);

                AcsRole_BLL AcsRole_bll = new AcsRole_BLL();
                var roles = AcsRole_bll.AcsRoleGet(0, null, null, 0, 0);

                using (var ms = new MemoryStream(fileCsv.file))
                using (var reader = new StreamReader(ms))
                //using (var reader = new StringReader(fileCsv as string))

                using (var csv = new CsvReader(reader, config))
                {
                    csv.Read();
                    var headers = csv.ReadHeader();
                    if (csv.HeaderRecord.Length != 15)
                    {
                        AcsUser_bll.RollbackTran();
                        response.Code = -2;
                        return Request.CreateResponse(HttpStatusCode.OK, response);
                    }
                    var records = csv.GetRecords<CsvAcsUser>().ToList();

                    if (records.Count > 102)
                    {

                        AcsUser_bll.RollbackTran();
                        response.Code = -1;
                        return Request.CreateResponse(HttpStatusCode.OK, response);
                    }
                    foreach (var User in records)
                    {
                        if (string.IsNullOrEmpty(User.AcsUserFiscalCode) || string.IsNullOrEmpty(User.AcsUserName) || string.IsNullOrEmpty(User.AcsUserLastName))
                        {
                            AcsUser_bll.RollbackTran();
                            int nRow = records.FindIndex(a => a.AcsUserFiscalCode == User.AcsUserFiscalCode) + 2;
                            response.Code = nRow;

                            if (string.IsNullOrEmpty(User.AcsUserFiscalCode)) response.Message = csv.HeaderRecord[3];
                            else if (string.IsNullOrEmpty(User.AcsUserName)) response.Message = csv.HeaderRecord[2];
                            else response.Message = csv.HeaderRecord[1];
                            Log.WriteError("ERROR AcsUser.AcsUserCSVUpload: " + $"Miss a fondal element at row {nRow} colum name {response.Message}", "AcsUserCSVUpload", "AcsUser", "Landscape.AccessControl", null);
                            return Request.CreateResponse(HttpStatusCode.OK, response);

                        }
                        var OldUser = AcsUser_bll.AcsUserGet(0, null, null, null, null, User.AcsUserFiscalCode, null, null, null, null, null, null, null, null, 0, 0, 0, 0).FirstOrDefault();
                        #region FG LoggerOperator
                        LoggerOperator loB = new LoggerOperator(
                           OldUser != null ? LoggerOperator.Crud.UPDATE : LoggerOperator.Crud.CREATE,
                           LoggerOperator.Entity.IMPORT_ACS_USER,
                           fileCsv.UserID, fileCsv.RoleID, fileCsv.TenantID,
                           AcsUser_bll);
                        #endregion
                        if (OldUser == null || !OldUser.AcsUserFiscalCode.Equals(User.AcsUserFiscalCode))
                        {
                            OldUser = new AcsUser();
                            OldUser.AcsUserID = 0;
                            OldUser.AcsUserFiscalCode = User.AcsUserFiscalCode;

                        }
                        else
                        {
                            loB.SetOldValue(OldUser.AcsUserID);
                            if (OldUser.AcsUserTenantID != fileCsv.TenantID)
                            {
                                AcsUser_bll.RollbackTran();
                                response.Code = records.FindIndex(a => a.AcsUserFiscalCode == User.AcsUserFiscalCode) + 2;
                                response.Message = csv.HeaderRecord[3];
                                response.Value = User.AcsUserFiscalCode + " exist an element with same code in another tenant";
                                Log.WriteError("ERROR AcsUser.AcsUserCSVUpload: " + $"FiscalCode exist in another tenant at row {response.Code}  value{response.Value}", "AcsUserCSVUpload", "AcsUser", "Landscape.AccessControl", null);
                                return Request.CreateResponse(HttpStatusCode.OK, response);
                            }
                        }
                        OldUser.AcsUserName = User.AcsUserName;
                        OldUser.AcsUserLastName = User.AcsUserLastName;
                        OldUser.AcsUserEmail = User.AcsUserEmail;
                        OldUser.AcsUserBirthDate = User.AcsUserBirthDate;
                        OldUser.AcsUserBirthPlace = User.AcsUserBirthPlace;
                        OldUser.AcsUserDocumentNumber = User.AcsUserDocumentNumber;
                        OldUser.AcsUserNote = User.AcsUserNote;
                        OldUser.AcsUserPhone = User.AcsUserPhone;
                        OldUser.AcsUserIdentCode = User.AcsUserIdentCode;
                        OldUser.AcsUserStartWorkDate = User.AcsUserStartWorkDate;
                        OldUser.AcsUserEndWorkDate = User.AcsUserEndWorkDate;
                        AcsCompany acsCompany = companies.FirstOrDefault(c => c.AcsCompanyName == User.AcsUserCompanyName);
                        if (!string.IsNullOrEmpty(User.AcsUserCompanyName))
                        {
                            if (acsCompany != null) OldUser.AcsUserCompanyID = acsCompany.AcsCompanyID;
                            else
                            {

                                AcsUser_bll.RollbackTran();
                                response.Code = records.FindIndex(a => a.AcsUserFiscalCode == User.AcsUserFiscalCode) + 2;
                                response.Message = csv.HeaderRecord[4];
                                response.Value = User.AcsUserCompanyName;
                                Log.WriteError("ERROR AcsBadge.AcsBadgeCSVUpload: " + $"wrong element at row {response.Code} colum name {response.Message}, value{response.Value}", "AcsUserCSVUpload", "AcsUser", "Landscape.AccessControl", null);
                                return Request.CreateResponse(HttpStatusCode.OK, response);
                            }
                        }
                        else OldUser.AcsUserCompanyID = 0;
                        AcsRole acsRole = roles.FirstOrDefault(c => c.AcsRoleName == User.AcsUserRoleName);
                        if (!string.IsNullOrEmpty(User.AcsUserRoleName))
                        {
                            if (acsRole != null) OldUser.AcsUserRoleID = acsRole.AcsRoleID;
                            else
                            {

                                AcsUser_bll.RollbackTran();
                                response.Code = records.FindIndex(a => a.AcsUserFiscalCode == User.AcsUserFiscalCode) + 2;
                                response.Message = csv.HeaderRecord[5];
                                response.Value = User.AcsUserRoleName;
                                Log.WriteError("ERROR AcsBadge.AcsBadgeCSVUpload: " + $"wrong element at row {response.Code} colum name {response.Message}, value{response.Value}", "AcsUserCSVUpload", "AcsUser", "Landscape.AccessControl", null);
                                return Request.CreateResponse(HttpStatusCode.OK, response);
                            }
                        }
                        else OldUser.AcsUserRoleID = 0;
                        var result = AcsUser_bll.AcsUserMDGUpd(fileCsv.TenantID, OldUser);
                        #region RDD LoggerOperator
                        loB.SetNewValue(result);
                        loB.StoreLog();
                        #endregion
                    }
                }

                AcsUser_bll.CommitTran();
                //RDD LoggerOperator Finish
                AcsUser_bll.CloseConnection();
                Log.WriteInfo("End sucessufully AcsUserCSVUpload", "AcsUserCSVUpload", "AcsUser", "Landscape.AccessControl");
                return Request.CreateResponse(HttpStatusCode.OK, response);
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }

        }

        [HttpPost, Route("AcsUserFilterGet")]
        public HttpResponseMessage AcsUserFilterGet(AcsUserFilterRequest request)
        {
            AcsUser_BLL AcsUser_bll = new AcsUser_BLL();
            try
            {

                if (request == null || request.Param == null)
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, "Richiesta non valida.");

                int totalPages;
                int totalCount;

                List<AcsUserFilterResultDTO> result = AcsUser_bll.AcsUserFilterGet(
                    request.UserID,
                    request.Param,
                    out totalPages,
                    out totalCount
                );

                var response = new
                {
                    List = result,
                    _TotalPages = totalPages,
                    _TotalCount = totalCount
                };

                return Request.CreateResponse(HttpStatusCode.OK, response);
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }

            finally
            {
                if (AcsUser_bll != null)
                    AcsUser_bll.CloseConnection(); 
            }

        }

    }
}

