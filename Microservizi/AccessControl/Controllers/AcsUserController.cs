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
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL AcsUser.AcsUserGet: " + e.Message, "AcsUserGet", "AcsUser", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR AcsUser.AcsUserGet: " + e.Message, "AcsUserGet", "AcsUser", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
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
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL AcsUser.AcsUserUpd: " + e.Message, "AcsUserUpd", "AcsUser", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR AcsUser.AcsUserUpd: " + e.Message, "AcsUserUpd", "AcsUser", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

        [HttpPost, Route("AcsUserUpd_ALL")]
        public HttpResponseMessage AcsUserUpd_ALL(acsUser_ALL Item)
        {
            string adtGroupID = AdtClient.NewGroupID();
            AcsUser_BLL AcsUser_bll = new AcsUser_BLL();
            var Tran = AcsUser_bll.BeginTran();

            AcsUserBadge_BLL AcsUserBadge_bll = new AcsUserBadge_BLL();
            AcsUserBadge_bll.SetTran(Tran);

            AcsBadge_BLL AcsBadge_bll = new AcsBadge_BLL();
            AcsBadge_bll.SetTran(Tran);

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
                #region RDD LoggerOperator

                //AcsUserBadge_BLL AcsUserBadge_bll = new AcsUserBadge_BLL();
                //AcsUserBadge_bll.SetTran(Tran);
                //List<AcsUserBadge> aubOld = new List<AcsUserBadge>();
                //if (Item.item.AcsUserID > 0) aubOld = AcsUserBadge_bll.AcsUserBadgeGet(0, Item.item.AcsUserID, 0, null, null, null, null, 0, 0);
                //AcsBadge_BLL AcsBadge_bll = new AcsBadge_BLL();
                //AcsBadge_bll.SetTran(Tran);
                //List<LoggerOperatorAcsUserBadge> ubNew = new List<LoggerOperatorAcsUserBadge>();
                //List<LoggerOperatorAcsUserBadge> ubDel = new List<LoggerOperatorAcsUserBadge>();
                //List<Dictionary<String, LoggerOperatorAcsUserBadge>> ubEdit = new List<Dictionary<String, LoggerOperatorAcsUserBadge>>();

                ////foreach (var item in Item.item.AcsUserBadges)
                ////{
                ////    if (!aubOld.Exists(x => x.AcsBadgeID == item.AcsBadgeID))
                ////    {
                ////        AdtClient.Add(AdtAction.ADD, AdtType.INFO, Au.AcsUserTenantID, 2, Request, item);

                ////        //var b = AcsBadge_bll.AcsBadgeGet(0, item.AcsBadgeID, null, null, null, 0, null, 0, 0, 0)[0];
                ////        //LoggerOperatorAcsUserBadge l = new LoggerOperatorAcsUserBadge()
                ////        //{
                ////        //    aub = item,
                ////        //    ab = b
                ////        //};
                ////        //ubNew.Add(l);
                ////    }
                ////    else
                ////    {
                ////        AdtClient.Add(AdtAction.UPD, AdtType.INFO, Au.AcsUserTenantID, 2, Request, item);
                ////    }
                ////}

                //foreach (var ubOld in aubOld)
                //{
                //    if (!Item.item.AcsUserBadges.Exists(x => x.AcsBadgeID == ubOld.AcsBadgeID))
                //    {
                //        var b = AcsBadge_bll.AcsBadgeGet(0, ubOld.AcsBadgeID, null, null, null, 0, null, 0, 0, 0)[0];
                //        LoggerOperatorAcsUserBadge l = new LoggerOperatorAcsUserBadge()
                //        {
                //            aub = ubOld,
                //            ab = b
                //        };
                //        ubDel.Add(l);
                //    }
                //    else
                //    {
                //        var b = AcsBadge_bll.AcsBadgeGet(0, ubOld.AcsBadgeID, null, null, null, 0, null, 0, 0, 0)[0];
                //        LoggerOperatorAcsUserBadge l = new LoggerOperatorAcsUserBadge()
                //        {
                //            aub = Item.item.AcsUserBadges.Find(x => x.AcsBadgeID == ubOld.AcsBadgeID),
                //            ab = b
                //        };
                //        LoggerOperatorAcsUserBadge ll = new LoggerOperatorAcsUserBadge()
                //        {
                //            aub = ubOld,
                //            ab = b
                //        };
                //        var d = new Dictionary<String, LoggerOperatorAcsUserBadge>();
                //        d.Add("NEW", l);
                //        d.Add("OLD", ll);
                //        ubEdit.Add(d);
                //    }
                //}
                //LoggerOperator lo = new LoggerOperator(
                //   Item.item.AcsUserID > 0 ? LoggerOperator.Crud.UPDATE : LoggerOperator.Crud.CREATE,
                //   LoggerOperator.Entity.ACS_USER,
                //   Item.UserID, Item.RoleID, Item.TenantID,
                //   AcsUser_bll);
                //if (Item.item.AcsUserID > 0) lo.SetOldValue(Item.item.AcsUserID);
                #endregion
                result = AcsUser_bll.AcsUserUpd(Item.UserID, Au);
                //#region RDD LoggerOperator
                //lo.SetNewValue(result);
                //lo.StoreLog();
                //#endregion
                if (result > 0)
                {
                    #region RDD LoggerOperator
                    //var userLog = AcsUser_bll.AcsUserGet(result, null, null, null, null, null, null, null, null, null, null, null, null, null, 0, 0, 0, 0)[0];
                    //foreach (var item in ubNew)
                    //{
                    //    LoggerOperator loN = new LoggerOperator(
                    //       LoggerOperator.Crud.CREATE,
                    //       LoggerOperator.Entity.ACS_USER,
                    //       Item.UserID, Item.RoleID, Item.TenantID,
                    //       AcsUserBadge_bll);
                    //    item.au = userLog;
                    //    loN.SetNewValue(0, ubNew: item);
                    //    loN.StoreLog();
                    //}
                    //foreach (var item in ubEdit)
                    //{
                    //    LoggerOperator loN = new LoggerOperator(
                    //       LoggerOperator.Crud.UPDATE,
                    //       LoggerOperator.Entity.ACS_USER,
                    //       Item.UserID, Item.RoleID, Item.TenantID,
                    //       AcsUserBadge_bll);
                    //    LoggerOperatorAcsUserBadge n, o;
                    //    item.TryGetValue("OLD", out o);
                    //    item.TryGetValue("NEW", out n);
                    //    o.au = userLog;
                    //    n.au = userLog;
                    //    loN.SetOldValue(0, ubOld: o);
                    //    loN.SetNewValue(0, ubNew: n);
                    //    loN.StoreLog();
                    //}
                    //foreach (var item in ubDel)
                    //{
                    //    LoggerOperator loN = new LoggerOperator(
                    //       LoggerOperator.Crud.DELETE,
                    //       LoggerOperator.Entity.ACS_USER,
                    //       Item.UserID, Item.RoleID, Item.TenantID,
                    //       AcsUserBadge_bll);
                    //    item.au = userLog;
                    //    loN.SetOldValue(0, ubOld: item);
                    //    loN.StoreLog();
                    //}
                    #endregion

                    //AcsUserBadge_BLL AcsUserBadge_bll = new AcsUserBadge_BLL();
                    //AcsUserBadge_bll.SetTran(Tran);
                    foreach (var userBadge in Item.item.AcsUserBadges)
                    {
                        userBadge.AcsUserID = result;
                        int AcsBadgeID = userBadge.AcsBadgeID;
                        int resultUb = AcsUserBadge_bll.AcsUserBadgeUpd(Item.UserID, userBadge);

                        if (resultUb > 0)
                        {
                            if (Item.item.AcsUserBadge_AcsCategory.TryGetValue(AcsBadgeID, out List<int> lCat))
                            {
                                AcsBadgeCategory_BLL AcsBadgeCategory_bll = new AcsBadgeCategory_BLL();
                                AcsBadgeCategory_bll.SetTran(Tran);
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
                                        AcsBadgeCategory_bll.RollbackTran();
                                        AcsBadgeCategory_bll.CloseConnection();
                                        return Request.CreateResponse(HttpStatusCode.OK, resultBc);
                                    }
                                };
                            }
                            if (Item.item.AcsUserBadge_AcsGateGroup_AcsTime.TryGetValue(AcsBadgeID, out Dictionary<int, List<int>> dicGateGroup))
                            {
                                AcsAuthBadgeGroup_BLL AcsAuthBadgeGroup_bll = new AcsAuthBadgeGroup_BLL();
                                AcsAuthBadgeGroup_bll.SetTran(Tran);
                                foreach (var gt_kvPair in dicGateGroup)
                                {
                                    AcsAuthBadgeGroup abc = new AcsAuthBadgeGroup()
                                    {
                                        AcsGateGroupID = gt_kvPair.Key,
                                        AcsBadgeID = AcsBadgeID
                                    };
                                    int resultAbg = AcsAuthBadgeGroup_bll.AcsAuthBadgeGroupUpd(Item.TenantID, abc);
                                    if (resultAbg > 0)
                                    {
                                        AcsTimeBadgeGroup_BLL AcsTimeBadgeGroup_bll = new AcsTimeBadgeGroup_BLL();
                                        AcsTimeBadgeGroup_bll.SetTran(Tran);
                                        foreach (var time in gt_kvPair.Value)
                                        {
                                            AcsTimeBadgeGroup tbg = new AcsTimeBadgeGroup()
                                            {
                                                AcsAuthBadgeGroupID = resultAbg,
                                                AcsTimeID = time
                                            };
                                            int resultTbg = AcsTimeBadgeGroup_bll.AcsTimeBadgeGroupUpd(Item.TenantID, tbg);
                                            if (resultTbg > 0)
                                            {

                                            }
                                            else
                                            {
                                                AcsTimeBadgeGroup_bll.RollbackTran();
                                                AcsTimeBadgeGroup_bll.CloseConnection();
                                                return Request.CreateResponse(HttpStatusCode.OK, resultTbg);
                                            }
                                        }
                                    }
                                    else
                                    {
                                        AcsAuthBadgeGroup_bll.RollbackTran();
                                        AcsAuthBadgeGroup_bll.CloseConnection();
                                        return Request.CreateResponse(HttpStatusCode.OK, resultAbg);
                                    }
                                };
                            }
                        }
                        else
                        {
                            AcsUserBadge_bll.RollbackTran();
                            AcsUserBadge_bll.CloseConnection();
                            return Request.CreateResponse(HttpStatusCode.OK, resultUb);
                        }
                    }


                    List<AcsUserBadge> assignedBadges = AcsUserBadge_bll.AcsUserBadgeGet(0, Au.AcsUserID,  0, null, null, null, null, 0, 0);

                    foreach(AcsUserBadge b in assignedBadges)
                    {
                        b.AcsUserBadgeRevalHours = b.AcsUserBadgeRevalHours / 60;
                        AdtClient.Add(AdtAction.UPD, AdtType.INFO, Au.AcsUserTenantID, 2, Request, b, adtGroupID);

                       // List<AcsBadgeCategory> assignedCat = 


                    }

                    AcsUserBadge_bll.CommitTran();
                    AcsUserBadge_bll.CloseConnection();
                    return Request.CreateResponse(HttpStatusCode.OK, result);
                }
                else
                {
                    AcsUser_bll.RollbackTran();
                    AcsUser_bll.CloseConnection();
                    return Request.CreateResponse(HttpStatusCode.OK, result);
                }

            }
            catch (SqlException e)
            {
                AcsUser_bll.RollbackTran();
                AcsUser_bll.CloseConnection();
                Log.WriteError("ERROR SQL AcsUser.AcsUserUpd: " + e.Message, "AcsUserUpd_ALL", "AcsUser", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                AcsUser_bll.RollbackTran();
                AcsUser_bll.CloseConnection();
                Log.WriteError("ERROR AcsUser.AcsUserUpd: " + e.Message, "AcsUserUpd_ALL", "AcsUser", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

        [HttpGet, Route("AcsUserDel/{AcsUserID}/{UserID}/{RoleID}")]
        public HttpResponseMessage AcsUserDel(int AcsUserID, int UserID, int RoleID)
        {
            try
            {
                int result;
                AcsUser_BLL AcsUser_bll = new AcsUser_BLL();

                LoggerOperator lo = new LoggerOperator(LoggerOperator.Crud.DELETE,
                    LoggerOperator.Entity.ACS_USER,
                    UserID, RoleID, -1,
                    AcsUser_bll); lo.SetOldValue(AcsUserID);

                result = AcsUser_bll.AcsUserDel(UserID, AcsUserID);

                lo.StoreLog();

                AcsUser_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL AcsUser.AcsUserDel: " + e.Message, "AcsUserDel", "AcsUser", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR AcsUser.AcsUserDel: " + e.Message, "AcsUserDel", "AcsUser", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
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
            catch (SqlException e)
            {
                AcsUser_bll.RollbackTran();
                Log.WriteError("ERROR SQL AcsUser.AcsUserCSVUpload: " + e.Message, "AcsUserCSVUpload", "AcsUser", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                AcsUser_bll.RollbackTran();
                Log.WriteError("ERROR AcsUser.AcsUserCSVUpload: " + e.Message, "AcsUserCSVUpload", "AcsUser", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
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
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL AcsUser.AcsUserFilterGet: " + e.Message, "AcsUserFilterGet", "AcsUser", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR AcsUser.AcsUserFilterGet: " + e.Message, "AcsUserFilterGet", "AcsUser", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            finally
            {
                if (AcsUser_bll != null)
                    AcsUser_bll.CloseConnection(); 
            }

        }

    }
}

