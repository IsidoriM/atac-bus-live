using ClosedXML.Excel;
using Landscape.AccessControl.Models;
using Landscape.DB.BLL;
using Landscape.DB.DAL;
using Landscape.DB.DML;
using Landscape.LogController;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;

namespace Landscape.AccessControl.Controllers
{
    [RoutePrefix("AcsUserBadgeImport")]
    public class AcsUserBadgeImportController : ApiController
    {
        private static readonly Dictionary<string, GenericFileImport> requests = new Dictionary<string, GenericFileImport>();
        private static int MAX_ROWS = 3000;
        private List<AcsUser> users;
        private List<AcsBadge> badges;
        private List<AcsUserBadge> userBadges;

        private class ImportRow
        {
            public string AcsBadgeCode { get; set; }
            public string FiscalCode { get; set; }
            public string IdentCode { get; set; }
            public string Error { get; set; }
            public bool IsValid => string.IsNullOrWhiteSpace(Error);

            public AcsBadge Badge { get; set; }
            public AcsUser User { get; set; }
        }

        [HttpPost, Route("ImportFile")]
        public async Task<HttpResponseMessage> ImportFile(GenericFileImport item)
        {
            if (string.IsNullOrWhiteSpace(item.RequestID))
            {
                item.ErrorMessage = "RequestID non fornito.";
                return Request.CreateResponse(HttpStatusCode.OK, item);
            }

            item.RequestDate = DateTime.Now;
            SaveRequest(item.RequestID, item);

            await Task.Run(() =>
            {
                List<ImportRow> rows;
                bool success = ParseFile(item.UserID, ref item, out rows);
                if (success && rows.All(r => r.IsValid))
                {
                    bool importOk = ImportRows(ref item, rows);
                    if (!importOk)
                    {
                        item.ErrorMessage = "Errore durante l'importazione dei dati nel database.";
                        item.RowsWithErrors = 1;
                    }
                }
                RemoveOldRequests(i => i.RequestDate);
            });

            item.Data = null;
            return Request.CreateResponse(HttpStatusCode.OK, item);
        }

        [HttpGet, Route("ProcessFile/{RequestID}")]
        public HttpResponseMessage ProcessFile(string RequestID)
        {
            if (requests.ContainsKey(RequestID))
            {
                var item = requests[RequestID];
                
                item.Status = (int)FileStatus.PROCESSED;

                return Request.CreateResponse(HttpStatusCode.OK, item);
            }

            return Request.CreateResponse(HttpStatusCode.OK, new { ErrorMessage = "Richiesta non trovata." });
        }

        [HttpGet, Route("GetResponse/{RequestID}")]
        public HttpResponseMessage GetResponse(string RequestID)
        {
            if (requests.ContainsKey(RequestID))
            {
                return Request.CreateResponse(HttpStatusCode.OK, requests[RequestID]);
            }

            return Request.CreateResponse(HttpStatusCode.OK, new { ErrorMessage = "Richiesta non trovata." });
        }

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

        private bool ParseFile(int userID, ref GenericFileImport item, out List<ImportRow> rows)
        {
            rows = new List<ImportRow>();
            LoadData();

            int result = ParseExcel(item.Data, out rows);

            bool hasParseError = result != 0;
            bool isOpenError = result == -1;

            item.ErrorMessage = hasParseError
                ? (isOpenError ? "Impossibile aprire il file" : $"Il file supera il numero massimo di righe consentite ({MAX_ROWS})")
                : null;

            item.RowsToImport = hasParseError ? 0 : rows.Count;
            item.RowsWithErrors = rows.Count(r => !r.IsValid);
            item.RowsErrors = rows
                .Select((r, idx) => !r.IsValid ? new FileRowError(idx + 2, r.Error) : null)
                .Where(e => e != null)
                .ToArray();

            item.Status = (int)FileStatus.PARSED;

            return !hasParseError;

        }

        private void LoadData()
        {
            var userBLL = new AcsUser_BLL();
            users = userBLL.AcsUserGet(0, null, null, null, null, null, null, null, null, null, null, null, null, null, 0, 0, 0, 0);
            userBLL.CloseConnection();

            var badgeBLL = new AcsBadge_BLL();
            badges = badgeBLL.AcsBadgeGet(0, 0, 0, null, null, null, 0, null, 0, 0, 0);
            badgeBLL.CloseConnection();

            var userBadgeBLL = new AcsUserBadge_BLL();
            userBadges = userBadgeBLL.AcsUserBadgeGet(0, 0, 0, null, null, null, null, 0, 0);
            userBadgeBLL.CloseConnection();
        }

        private int ParseExcel(byte[] fileData, out List<ImportRow> rows)
        {
            rows = new List<ImportRow>();

            try
            {
                using (var stream = new MemoryStream(fileData))
                using (var workbook = new XLWorkbook(stream))
                {
                    var ws = workbook.Worksheet(1);
                    var lastRow = ws.LastRowUsed().RowNumber();
                    if (lastRow > MAX_ROWS)
                        return -2;

                    for (int r = 2; r <= lastRow; r++)
                    {
                        var badgeCode = ws.Cell(r, 1).GetString().Trim();
                        var fiscalCode = ws.Cell(r, 2).GetString().Trim();
                        var identCode = ws.Cell(r, 3).GetString().Trim();

                        if (string.IsNullOrWhiteSpace(badgeCode) && string.IsNullOrWhiteSpace(fiscalCode) && string.IsNullOrWhiteSpace(identCode))
                            continue;

                        var row = new ImportRow
                        {
                            AcsBadgeCode = badgeCode,
                            FiscalCode = fiscalCode,
                            IdentCode = identCode
                        };

                        ValidateRow(row);
                        rows.Add(row);
                    }
                }

                return 0;
            }
            catch (Exception e)
            {
                Log.WriteError("AcsUserBadgeImport.ParseExcel: " + e.Message, "ParseExcel", "AcsUserBadgeImport", "Landscape.AccessControl", e);
                return -1;
            }
        }

        private void ValidateRow(ImportRow row)
        {
            if (string.IsNullOrWhiteSpace(row.AcsBadgeCode))
            {
                row.Error = "Codice badge mancante.";
                return;
            }

            if (!string.IsNullOrWhiteSpace(row.FiscalCode) && !string.IsNullOrWhiteSpace(row.IdentCode))
            {
                row.Error = "Valorizzato sia codice fiscale che matricola.";
                return;
            }

            if (!string.IsNullOrWhiteSpace(row.FiscalCode) && !IsValidFiscalCode(row.FiscalCode))
            {
                row.Error = "Codice fiscale non valido.";
                return;
            }

            row.Badge = badges.FirstOrDefault(b => b.AcsBadgeCode == row.AcsBadgeCode);
            if (row.Badge == null)
            {
                row.Error = "Badge non trovato.";
                return;
            }

            row.User = users.FirstOrDefault(u =>
                (!string.IsNullOrWhiteSpace(row.FiscalCode) && u.AcsUserFiscalCode == row.FiscalCode) ||
                (!string.IsNullOrWhiteSpace(row.IdentCode) && u.AcsUserIdentCode == row.IdentCode));

            if (row.User == null)
            {
                row.Error = "Utente non trovato.";
                return;
            }

            var alreadyAssigned = userBadges.Any(ub => ub.AcsBadgeID == row.Badge?.AcsBadgeID);

            if (alreadyAssigned)
            {
                row.Error = "Questo badge è già assegnato a un utente.";
                return;
            }

            var assignedToAnotherUser = userBadges.FirstOrDefault(ub =>
                                        ub.AcsBadgeID == row.Badge?.AcsBadgeID &&
                                        ub.AcsUserID != row.User?.AcsUserID);

            if (assignedToAnotherUser != null)
            {
                row.Error = "Questo badge è già associato a questo utente.";
                return;
            }
        }

        private bool IsValidFiscalCode(string cf)
        {
            return !string.IsNullOrWhiteSpace(cf) &&
                   System.Text.RegularExpressions.Regex.IsMatch(cf, @"^[A-Z]{6}[0-9]{2}[A-Z][0-9]{2}[A-Z][0-9]{3}[A-Z]$");
        }


        private bool ImportRows(ref GenericFileImport item, List<ImportRow> rows)
        {
            bool result = true;
            SqlTransaction tran = null;
            AcsUserBadge_BLL userBadge_BLL = null;
            AcsUser_BLL user_BLL = null;

            try
            {
                userBadge_BLL = new AcsUserBadge_BLL();
                tran = userBadge_BLL.BeginTran();

                foreach (var row in rows)
                {
                    if (row.Badge == null || row.User == null)
                    {
                        row.Error = $"Badge o utente non trovati per la riga con codice {row.AcsBadgeCode}";
                        result = false;
                        continue;
                    }

                    var userBadge = new AcsUserBadge
                    {
                        AcsUserID = row.User.AcsUserID,
                        AcsBadgeID = row.Badge.AcsBadgeID,
                        AcsUserBadgeActive = true
                    };

                    int ret = userBadge_BLL.AcsUserBadgeUpd(row.User.AcsUserTenantID, userBadge);

                    if (ret < 1)
                    {
                        row.Error = $"Errore durante l'inserimento badge {row.AcsBadgeCode} per utente {row.User.AcsUserFullName}";
                        result = false;
                        break;
                    }
                }


                if (result)
                    tran.Commit();
                else
                    tran.Rollback();
            }
            catch (SqlException ex)
            {
                tran?.Rollback();
                Log.WriteError("ImportRows SQL Error: " + ex.Message, "ImportRows", "UserBadgeImport", "Landscape.AccessControl", ex);
                result = false;
            }
            catch (Exception ex)
            {
                tran?.Rollback();
                Log.WriteError("ImportRows Error: " + ex.Message, "ImportRows", "UserBadgeImport", "Landscape.AccessControl", ex);
                result = false;
            }
            finally
            {
                try { userBadge_BLL?.CloseConnection(); } catch { }
            }

            item.RowsWithErrors = rows.Count(r => !r.IsValid);
            item.RowsErrors = rows
                .Select((r, idx) => !r.IsValid ? new FileRowError(idx + 2, r.Error) : null)
                .Where(e => e != null)
                .ToArray();

            Log.WriteInfo($"ImportRows completed. Result = {result}, Rows = {rows.Count}", "ImportRows", "UserBadgeImport", "Landscape.AccessControl");
            return result;
        }
    }
}
