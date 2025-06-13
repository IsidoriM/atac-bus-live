using ClosedXML.Excel;
using ClosedXML.Graphics;
using Google.Apis.Logging;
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
using System.Web.Http.Results;

namespace Landscape.AccessControl.Controllers
{
    [RoutePrefix("AcsUserImport")]
    public class AcsUserImportController : ApiController
    {
        private static readonly Dictionary<string, GenericFileImport> requests = new Dictionary<string, GenericFileImport>();
        private static int MAX_ROWS = 3000;

        // Lookup caches
        private List<AcsUser> existingUsers;
        private List<AcsRole> roles;
        private List<AcsCompany> companies;
        //private List<AcsUserType> userTypes;
        //private List<Gender> genders;
        private List<Tenant> tenants;

        //[HttpPost, Route("ImportFile")]
        //public async Task<HttpResponseMessage> ImportFile(GenericFileImport item)
        //{
        //    if (string.IsNullOrWhiteSpace(item.RequestID))
        //    {
        //        item.ErrorMessage = "RequestID non fornito.";
        //        return Request.CreateResponse(HttpStatusCode.OK, item);
        //    }

        //    item.RequestDate = DateTime.Now;

        //    if (!IsValidXlsxFile(item.Data))
        //    {
        //        var logBll = new LogAcsFileImport_BLL();

        //        item.ErrorMessage = "Il file non è in formato .xlsx. L'importazione è stata annullata.";
        //        item.Status = (int)FileStatus.ERROR;
        //        item.Data = null;

        //        var logErrore = CreateLogImportErroreEstensione(item);
        //        logBll.LogAcsFileImportAdd(logErrore);
        //        logBll.CloseConnection();

        //        return Request.CreateResponse(HttpStatusCode.OK, item);
        //    }

        //    SaveRequest(item.RequestID, item);

        //    await Task.Run(() =>
        //    {
        //        var logBll = new LogAcsFileImport_BLL();
        //        var logImport = CreateLogImport(item);
        //        int logId = logBll.LogAcsFileImportAdd(logImport);
        //        logImport.Id = logId;

        //        if (!ParseAndLog(item, logBll, logImport, out List<ImportRow> rows))
        //            return;

        //        SaveDetails(rows, logBll, logId);

        //        ImportData(item, rows, logBll, logId);
        //        RemoveOldRequests(i => i.RequestDate);
        //    });

        //    item.Data = null;
        //    item.Status = (int)FileStatus.PROCESSED;
        //    return Request.CreateResponse(HttpStatusCode.OK, item);
        //}

        private void SaveRequest(string requestId, GenericFileImport item)
        {
            requests[requestId] = item;
        }

        private void RemoveOldRequests(Func<GenericFileImport, DateTime> requestDateSelector)
        {
            var now = DateTime.Now;
            var valid = requests
                .Where(r => requestDateSelector(r.Value) > now.AddMinutes(-30))
                .ToDictionary(r => r.Key, r => r.Value);
            requests.Clear();
            foreach (var kvp in valid)
                requests[kvp.Key] = kvp.Value;
        }
    }
}
