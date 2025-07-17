using Landscape.AccessControl.Models;
using Landscape.DB.BLL;
using Landscape.DB.DAL;
using Landscape.DB.DML;
using Landscape.DB.DML.LogAcsFileImport;
using Landscape.LogController;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;


namespace Landscape.AccessControl.Controllers
{
    [RoutePrefix("LogAcsFileImport")]
    public class LogAcsFileImportController : ApiController
    {
        [HttpGet, Route("LogAcsFileImportGet/{Logger}")]
        public HttpResponseMessage LogAcsFileImportGet(string Logger)
        {
            try
            {
                List<LogAcsFileImportGridView> result;
                var logBll = new LogAcsFileImport_BLL();

                result = logBll.LogAcsFileImportGet(Logger);
                logBll.CloseConnection();

                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException ex)
            {
                Log.WriteError("ERROR SQL LogAcsFileImportGet: " + ex.Message, "LogAcsFileImportGet", "LogImport", "Landscape.AccessControl", ex);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(ex.Number, ex.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception ex)
            {
                Log.WriteError("ERROR LogAcsFileImportGet: " + ex.Message, "LogAcsFileImportGet", "LogImport", "Landscape.AccessControl", ex);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(ex.HResult, ex.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
        }

        [HttpGet, Route("LogAcsFileImportDetailGet/{importLogId}")]
        public HttpResponseMessage LogAcsFileImportDetailGet(int importLogId)
        {
            try
            {
                List<LogAcsFileImportDetail> result;
                var bll = new LogAcsFileImport_BLL();
                result = bll.LogAcsFileImportDetailGet(importLogId);
                bll.CloseConnection();

                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException ex)
            {
                Log.WriteError("SQL ERROR in LogAcsFileImportDetailGet: " + ex.Message, "LogAcsFileImportDetailGet", "AcsUserBadgeImportController", "Landscape.AccessControl", ex);
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, "Errore SQL");
            }
            catch (Exception ex)
            {
                Log.WriteError("ERROR in LogAcsFileImportDetailGet: " + ex.Message, "LogAcsFileImportDetailGet", "AcsUserBadgeImportController", "Landscape.AccessControl", ex);
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, "Errore generico");
            }
        }

        [HttpGet, Route("LogAcsFileImportDownloadFile/{importLogId}")]
        public HttpResponseMessage LogAcsFileImportDownloadFile(int importLogId)
        {
            try
            {
                var bll = new LogAcsFileImport_BLL();

                var fileResult = bll.LogAcsFileImportDownloadFile(importLogId);

                bll.CloseConnection();

                if (fileResult == null || fileResult.FileData == null)
                {
                    return Request.CreateErrorResponse(HttpStatusCode.NotFound, "File non trovato.");
                }

                HttpResponseMessage response = new HttpResponseMessage(HttpStatusCode.OK);
                response.Content = new ByteArrayContent(fileResult.FileData);
                response.Content.Headers.ContentDisposition = new System.Net.Http.Headers.ContentDispositionHeaderValue("attachment")
                {
                    FileName = fileResult.FileName
                };
                response.Content.Headers.ContentType = new MediaTypeHeaderValue("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");

                return Request.CreateResponse(HttpStatusCode.OK, fileResult);
                //return response;
            }
            catch (Exception ex)
            {
                Log.WriteError("ERROR LogAcsFileImportDownloadFile: " + ex.Message, "LogAcsFileImportDownloadFile", "AcsUserBadgeImportController", "Landscape.AccessControl", ex);
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, "Errore durante il download del file.");
            }
        }

        [HttpGet, Route("LogAcsFileImportDownloadFileError/{importLogId}")]
        public HttpResponseMessage LogAcsFileImportDownloadFileError(int importLogId)
        {
            try
            {
                var bll = new LogAcsFileImport_BLL();

                var fileResult = bll.LogAcsFileImportDownloadFileError(importLogId);

                bll.CloseConnection();

                if (fileResult == null || fileResult.FileData == null)
                {
                    return Request.CreateErrorResponse(HttpStatusCode.NotFound, "File non trovato.");
                }

                HttpResponseMessage response = new HttpResponseMessage(HttpStatusCode.OK);
                response.Content = new ByteArrayContent(fileResult.FileData);
                response.Content.Headers.ContentDisposition = new System.Net.Http.Headers.ContentDispositionHeaderValue("attachment")
                {
                    FileName = fileResult.FileName
                };
                response.Content.Headers.ContentType = new MediaTypeHeaderValue("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");

                return Request.CreateResponse(HttpStatusCode.OK, fileResult);
                //return response;
            }
            catch (Exception ex)
            {
                Log.WriteError("ERROR LogAcsFileImportDownloadFileError: " + ex.Message, "LogAcsFileImportDownloadFileError", "AcsUserBadgeImportController", "Landscape.AccessControl", ex);
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, "Errore durante il download del file.");
            }
        }
    }


}