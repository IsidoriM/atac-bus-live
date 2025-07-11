using CallBridge;
using CallingClasses;
using ClosedXML.Excel;
using corespace;
using DocumentFormat.OpenXml.Office2010.ExcelAc;
using DocumentFormat.OpenXml.Spreadsheet;
using Landscape.DB.BLL;
using Landscape.DB.DAL;
using Landscape.DB.DML;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.Entity.Core.Common.CommandTrees.ExpressionBuilder;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Http.Results;
using WebGrease.Activities;

namespace Landscape.Server.Controllers
{
    [RoutePrefix("AcsFileImport")]
    public class AcsFileImportController : ApiController
    {
        [Authorize(Roles = "Admin, AcsOperator, Operator")]
        [HttpGet, Route("GetResponse/{RequestID}")]
        public HttpResponseMessage GetResponse(string RequestID)
        {
            try
            {
                string command = core.getUrl($"AcsFileImport/GetResponse/{RequestID}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
            
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator")]
        [HttpGet, Route("ProcessFile/{RequestID}")]
        public HttpResponseMessage ProcessFile(string RequestID)
        {
            try
            {
                string command = core.getUrl($"AcsFileImport/ProcessFile/{RequestID}/{Global.GetCurrentUserID(this)}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
           
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator")]
        [HttpPost, Route("ImportFile")]
        public HttpResponseMessage ImportFile(AcsFile Item)
        {
            try
            {
                Item.UserID = Global.GetCurrentUserID(this);
                string command = core.getUrl("AcsFileImport/ImportFile");
                return this.CallPost(command, core.Content<AcsFile>(Item));
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
            

        }
    }
}
