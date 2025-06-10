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
using System.Web;
using System.Web.Http;
using CallingClasses;
using Landscape.LogController;
using Landscape.DB.DML.AcsBadgeFilter;

namespace Landscape.AccessControl.Controllers
{
    [RoutePrefix("AcsBadge")]
    public class AcsBadgeController : ApiController
    {
        [HttpGet, Route("AcsBadgeGet/{TenantID}/{AcsBadgeID}/{AcsBadgeCode}/{AcsBadgeCode2}/{AcsBadgeSN}/{AcsBadgeTypeID}/{AcsBadgeTypeName}/{AcsBadgeClassificationID}/{PageNumber}/{PageSize}/{UserID}")]
        public HttpResponseMessage AcsBadgeGet(int TenantID, int AcsBadgeID, string AcsBadgeCode, string AcsBadgeCode2, string AcsBadgeSN, int AcsBadgeTypeID, string AcsBadgeTypeName, int AcsBadgeClassificationID, int PageNumber, int PageSize, int UserID)
        {
            try
            {
                List<AcsBadge> result;
                AcsBadge_BLL AcsBadge_bll = new AcsBadge_BLL();

                // se mi è stato chiesto di filtrare per uno specifico tenant
                // allora imposto la UserID così da escludere i badge con classi
                // che l'utente non può gestire

                result = AcsBadge_bll.AcsBadgeGet(UserID, TenantID, AcsBadgeID, DF.Str(AcsBadgeCode), DF.Str(AcsBadgeCode2), DF.Str(AcsBadgeSN), AcsBadgeTypeID, DF.Str(AcsBadgeTypeName), AcsBadgeClassificationID, PageNumber, PageSize);
                AcsBadge_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL AcsBadge.AcsBadgeGet: " + e.Message, "AcsBadgeGet", "AcsBadge", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR AcsBadge.AcsBadgeGet: " + e.Message, "AcsBadgeGet", "AcsBadge", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

        [HttpGet, Route("AcsBadgeExists/{AcsBadgeID}/{AcsBadgeCode}/{AcsBadgeSN}")]
        public HttpResponseMessage AcsBadgeExists(int AcsBadgeID, string AcsBadgeCode, string AcsBadgeSN)
        {
            try
            {
                int result;
                AcsBadge_BLL AcsBadge_bll = new AcsBadge_BLL();
                result = AcsBadge_bll.AcsBadgeExists(AcsBadgeID, DF.Str(AcsBadgeCode), DF.Str(AcsBadgeSN));
                AcsBadge_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL AcsBadge.AcsBadgeExists: " + e.Message, "AcsBadgeExists", "AcsBadge", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR AcsBadge.AcsBadgeExists: " + e.Message, "AcsBadgeExists", "AcsBadge", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

        [HttpPost, Route("AcsBadgeUpd")]
        public HttpResponseMessage AcsBadgeUpd(acsBadge Item)
        {
            try
            {
                int result;
                AcsBadge_BLL AcsBadge_bll = new AcsBadge_BLL();
                #region RDD LoggerOperator
                LoggerOperator lo = new LoggerOperator(
                   Item.item.AcsBadgeID > 0 ? LoggerOperator.Crud.UPDATE : LoggerOperator.Crud.CREATE,
                   LoggerOperator.Entity.ACS_BADGE,
                   Item.UserID, Item.RoleID, Item.TenantID,
                   AcsBadge_bll);
                if (Item.item.AcsBadgeID > 0) lo.SetOldValue(Item.item.AcsBadgeID);
                #endregion
                result = AcsBadge_bll.AcsBadgeUpd(Item.TenantID, Item.item);
                #region RDD LoggerOperator
                lo.SetNewValue(result);
                lo.StoreLog();
                #endregion
                AcsBadge_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL AcsBadge.AcsBadgeUpd: " + e.Message, "AcsBadgeUpd", "AcsBadge", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR AcsBadge.AcsBadgeUpd: " + e.Message, "AcsBadgeUpd", "AcsBadge", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

        [HttpGet, Route("AcsBadgePendingUpdatesGet/{AcsBadgeID}")]
        public HttpResponseMessage AcsBadgePendingUpdatesGet(int AcsBadgeID)
        {
            try
            {
                int result;
                AcsBadge_BLL AcsBadge_bll = new AcsBadge_BLL();
                result = AcsBadge_bll.AcsBadgePendingUpdatesGet(AcsBadgeID);
                AcsBadge_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL AcsBadge.AcsBadgePendingUpdatesGet: " + e.Message, "AcsBadgePendingUpdatesGet", "AcsBadge", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR AcsBadge.AcsBadgePendingUpdatesGet: " + e.Message, "AcsBadgePendingUpdatesGet", "AcsBadge", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

        [HttpGet, Route("AcsBadgePendingUpdatesUpd/{AcsBadgeID}/{PendingUpdates}")]
        public HttpResponseMessage AcsBadgePendingUpdatesUpd(int AcsBadgeID, int PendingUpdates)
        {
            try
            {
                int result;
                AcsBadge_BLL AcsBadge_bll = new AcsBadge_BLL();
                result = AcsBadge_bll.AcsBadgePendingUpdatesUpd(AcsBadgeID, PendingUpdates == 1);
                AcsBadge_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL AcsBadge.AcsBadgePendingUpdatesUpd: " + e.Message, "AcsBadgePendingUpdatesUpd", "AcsBadge", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR AcsBadge.AcsBadgePendingUpdatesUpd: " + e.Message, "AcsBadgePendingUpdatesUpd", "AcsBadge", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

        [HttpGet, Route("AcsBadgeDel/{AcsBadgeID}/{UserID}/{RoleID}/{TenantID}")]
        public HttpResponseMessage AcsBadgeDel(int AcsBadgeID, int UserID, int RoleID, int TenantID)
        {
            try
            {
                int result;
                AcsBadge_BLL AcsBadge_bll = new AcsBadge_BLL();
                //RDD LoggerOperator Start
                LoggerOperator lo = new LoggerOperator(LoggerOperator.Crud.DELETE,
                    LoggerOperator.Entity.ACS_BADGE,
                    UserID, RoleID, TenantID,
                    AcsBadge_bll); lo.SetOldValue(AcsBadgeID);
                //RDD LoggerOperator Finish
                result = AcsBadge_bll.AcsBadgeDel(TenantID, AcsBadgeID);
                //RDD LoggerOperator Start
                lo.StoreLog();
                //RDD LoggerOperator Finish
                AcsBadge_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL AcsBadge.AcsBadgeDel: " + e.Message, "AcsBadgeDel", "AcsBadge", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR AcsBadge.AcsBadgeDel: " + e.Message, "AcsBadgeDel", "AcsBadge", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
        }

        [HttpPost, Route("AcsBadgeCSVUpload")]
        public HttpResponseMessage AcsBadgeCSVUpload(badgeCSVUpl fileBadge)
        {
            AcsBadge_BLL AcsBadge_bll = new AcsBadge_BLL();
            CsvResponse response = new CsvResponse() { Code = 0, Message = "", Value = "" };
            try
            {

                Log.WriteInfo("Start call AcsBadgeCSVUpload", "AcsBadgeCSVUpload", "AcsBadge", "Landscape.AccessControl");
                if (!Global.EnableImport)
                {
                    Log.WriteError("ERROR Not Enable AcsBadge.AcsBadgeCSVUpload ", "AcsBadgeCSVUpload", "AcsBadge", "Landscape.AccessControl", null);
                    return Request.CreateResponse(HttpStatusCode.MethodNotAllowed);
                }
                CsvConfiguration config = new CsvConfiguration(CultureInfo.InvariantCulture);
                AcsBadge_bll.BeginTran();
                config.Delimiter = ";";
                AcsBadgeClassification_BLL AcsBadgeClassification_bll = new AcsBadgeClassification_BLL();
                var classifications = AcsBadgeClassification_bll.AcsBadgeClassificationGet(0, 0, null, 0, 0);

                AcsBadgeType_BLL AcsBadgeType_bll = new AcsBadgeType_BLL();
                var types = AcsBadgeType_bll.AcsBadgeTypeGet(0, null, 0, 0);
                using (var ms = new MemoryStream(fileBadge.file))
                using (var reader = new StreamReader(ms))
                using (var csv = new CsvReader(reader, config))
                {
                    csv.Read();
                    var headers = csv.ReadHeader();
                    var records = csv.GetRecords<CSVAcsBadge>().ToList();
                    if (csv.HeaderRecord.Length != 5)
                    {
                        AcsBadge_bll.RollbackTran();
                        response.Code = -2;
                        return Request.CreateResponse(HttpStatusCode.OK, response);
                    }
                    if (records.Count > 102)
                    {

                        AcsBadge_bll.RollbackTran();
                        response.Code = -1;
                        return Request.CreateResponse(HttpStatusCode.OK, response);
                    }
                    foreach (var badge in records)
                    {
                        if (string.IsNullOrEmpty(badge.AcsBadgeCode) || string.IsNullOrEmpty(badge.AcsBadgeTypeName) || string.IsNullOrEmpty(badge.AcsBadgeSN))
                        {
                            AcsBadge_bll.RollbackTran();
                            int nRow = records.FindIndex(a => a.AcsBadgeSN == badge.AcsBadgeSN) + 2;
                            response.Code = nRow;

                            if (string.IsNullOrEmpty(badge.AcsBadgeCode)) response.Message = csv.HeaderRecord[0];
                            else if (string.IsNullOrEmpty(badge.AcsBadgeTypeName)) response.Message = csv.HeaderRecord[3];
                            else response.Message = csv.HeaderRecord[2];
                            Log.WriteError("ERROR AcsBadge.AcsBadgeCSVUpload: " + $"Miss a fondal element at row {nRow} colum name {response.Message}", "AcsBadgeCSVUpload", "AcsBadge", "Landscape.AccessControl", null);
                            return Request.CreateResponse(HttpStatusCode.OK, response);

                        }

                        var OldBadge = AcsBadge_bll.AcsBadgeGet(0, 0, 0, null, null, badge.AcsBadgeSN, 0, null, 0, 0, 0).FirstOrDefault();
                        #region FG LoggerOperator
                        LoggerOperator loB = new LoggerOperator(
                           OldBadge != null ? LoggerOperator.Crud.UPDATE : LoggerOperator.Crud.CREATE,
                           LoggerOperator.Entity.IMPORT_ACS_BADGE,
                           fileBadge.UserID, fileBadge.RoleID, fileBadge.TenantID,
                           AcsBadge_bll);
                        #endregion
                        if (OldBadge == null || !OldBadge.AcsBadgeSN.Equals(badge.AcsBadgeSN))
                        {
                            OldBadge = new AcsBadge();
                            OldBadge.AcsBadgeID = 0;
                            OldBadge.AcsBadgeSN = badge.AcsBadgeSN;

                        }
                        else
                        {
                            loB.SetOldValue(OldBadge.AcsBadgeID);
                            if (OldBadge.AcsBadgeTenantID != fileBadge.TenantID)
                            {
                                AcsBadge_bll.RollbackTran();
                                response.Code = records.FindIndex(a => a.AcsBadgeSN == badge.AcsBadgeSN) + 2;
                                response.Message = csv.HeaderRecord[2];
                                response.Value = badge.AcsBadgeSN + " exist an element with same code in another tenant";
                                Log.WriteError("ERROR AcsBadge.AcsBadgeCSVUpload: " + $"SN exist in another tenant at row {response.Code}  value{response.Value}", "AcsBadgeCSVUpload", "AcsBadge", "Landscape.AccessControl", null);
                                return Request.CreateResponse(HttpStatusCode.OK, response);
                            }
                        }
                        OldBadge.AcsBadgeCode = badge.AcsBadgeCode;
                        OldBadge.AcsBadgeCode2 = badge.AcsBadgeCode2;



                        AcsBadgeClassification acsBadgeClass = classifications.FirstOrDefault(c => c.AcsBadgeClassificationName == badge.AcsBadgeClassificationName);
                        if (!string.IsNullOrEmpty(badge.AcsBadgeClassificationName) && acsBadgeClass == null)
                        {

                            AcsBadge_bll.RollbackTran();
                            response.Code = records.FindIndex(a => a.AcsBadgeSN == badge.AcsBadgeSN) + 2;
                            response.Message = csv.HeaderRecord[4];
                            response.Value = badge.AcsBadgeClassificationName;
                            Log.WriteError("ERROR AcsBadge.AcsBadgeCSVUpload: " + $"wrong element at row {response.Code} colum name {response.Message}, value{response.Value}", "AcsBadgeCSVUpload", "AcsBadge", "Landscape.AccessControl", null);
                            return Request.CreateResponse(HttpStatusCode.OK, response);
                        }
                        else OldBadge.AcsBadgeClassificationID = string.IsNullOrEmpty(badge.AcsBadgeClassificationName) ? 0 : acsBadgeClass.AcsBadgeClassificationID;


                        AcsBadgeType acsBadgeType = types.FirstOrDefault(c => c.AcsBadgeTypeName == badge.AcsBadgeTypeName);
                        if (!string.IsNullOrEmpty(badge.AcsBadgeTypeName))
                        {
                            if (acsBadgeType != null) OldBadge.AcsBadgeTypeID = acsBadgeType.AcsBadgeTypeID;
                            else
                            {

                                AcsBadge_bll.RollbackTran();
                                response.Code = records.FindIndex(a => a.AcsBadgeSN == badge.AcsBadgeSN) + 2;
                                response.Message = csv.HeaderRecord[3];
                                response.Value = badge.AcsBadgeTypeName;
                                Log.WriteError("ERROR AcsBadge.AcsBadgeCSVUpload: " + $"wrong element at row {response.Code} colum name {response.Message}, value{response.Value}", "AcsBadgeCSVUpload", "AcsBadge", "Landscape.AccessControl", null);
                                return Request.CreateResponse(HttpStatusCode.OK, response);
                            }
                        }
                        else OldBadge.AcsBadgeTypeID = 0;
                        var result = AcsBadge_bll.AcsBadgeUpd(fileBadge.TenantID, OldBadge);
                        #region RDD LoggerOperator
                        loB.SetNewValue(result);
                        loB.StoreLog();
                        #endregion
                    }
                }

                AcsBadge_bll.CommitTran();
                //RDD LoggerOperator Finish
                AcsBadge_bll.CloseConnection();
                Log.WriteInfo("End sucessufully AcsBadgeCSVUpload", "AcsBadgeCSVUpload", "AcsBadge", "Landscape.AccessControl");
                return Request.CreateResponse(HttpStatusCode.OK, response);
            }
            catch (SqlException e)
            {
                AcsBadge_bll.RollbackTran();
                Log.WriteError("ERROR SQL AcsBadge.AcsBadgeCSVUpload: " + e.Message, "AcsBadgeCSVUpload", "AcsBadge", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                AcsBadge_bll.RollbackTran();
                Log.WriteError("ERROR AcsBadge.AcsBadgeCSVUpload: " + e.Message, "AcsBadgeCSVUpload", "AcsBadge", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
        }

        [HttpPost, Route("AcsBadgeFilterGet")]
        public HttpResponseMessage AcsBadgeFilterGet(AcsBadgeFilterRequest request)
        {
            AcsBadge_BLL badge_bll = new AcsBadge_BLL();

            try
            {
                if (request == null || request.Param == null)
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, "Richiesta non valida.");

                int totalPages;
                int totalCount;

                List<AcsBadgeFilterResultDTO> result = badge_bll.AcsBadgeFilterGet(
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
                Log.WriteError("ERROR SQL AcsBadge.AcsBadgeFilterGet: " + e.Message, "AcsBadgeFilterGet", "AcsBadge", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR AcsBadge.AcsBadgeFilterGet: " + e.Message, "AcsBadgeFilterGet", "AcsBadge", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            finally
            {
                if (badge_bll != null)
                    badge_bll.CloseConnection();
            }
        }




    }
}
