using System;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.BLL;
using Landscape.DB.DML;
using Landscape.DB.DAL;
using Landscape.LogController;

namespace Landscape.ProcessService.Controllers
{
    [RoutePrefix("File")]
    public class FileController : ApiController
    {
        [HttpGet, Route("ProcedureStepFileGet/{FileID}/{ProcedureID}/{ProcedureStepID}")]
        public HttpResponseMessage ProcedureStepFileGet(int FileID, int ProcedureID, int ProcedureStepID)
        {
            try
            {
                List<File> result;
                File_BLL File_bll = new File_BLL();
                result = File_bll.ProcedureStepFileGet(FileID, ProcedureID, ProcedureStepID);
                File_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }

        }

        [HttpGet, Route("TicketFileGet/{FileID}/{TicketID}")]
        public HttpResponseMessage TicketFileGet(int FileID, int TicketID)
        {
            try
            {
                List<File> result;
                File_BLL File_bll = new File_BLL();
                result = File_bll.TicketFileGet(FileID, TicketID);
                File_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }

        }

        [HttpGet, Route("FileDataGet/{FileID}")]
        public HttpResponseMessage FileDataGet(int FileID)
        {
            try
            {
                List<File> result;
                File_BLL File_bll = new File_BLL();
                result = File_bll.FileDataGet(FileID);
                File_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }

        }

        [HttpPost, Route("FileUpd")]
        public HttpResponseMessage FileUpd(File Item)
        {
            try
            {
                Int32 result;
                File_BLL File_bll = new File_BLL();
                result = File_bll.FileUpd(Item);
                File_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }


        }

        [HttpGet, Route("FileDel/{FileID}")]
        public HttpResponseMessage FileDel(int FileID)
        {
            try
            {
                Int32 result;
                File_BLL File_bll = new File_BLL();
                result = File_bll.FileDel(FileID);
                File_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }


        }
    }
}