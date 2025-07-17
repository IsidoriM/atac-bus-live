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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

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
            try
            {
                if (string.IsNullOrWhiteSpace(item.RequestID))
                {
                    item.ErrorMessage = "RequestID non fornito.";
                    return Request.CreateResponse(HttpStatusCode.OK, item);
                }

                item.RequestDate = DateTime.Now;

                if (!IsValidXlsxFile(item.Data))
                {
                    var logBll = new LogAcsFileImport_BLL();

                    item.ErrorMessage = "Il file non è in formato .xlsx. L'importazione è stata annullata.";
                    item.Status = (int)FileStatus.ERROR;
                    item.Data = null;

                    var logErrore = CreateLogImportErroreEstensione(item);
                    logBll.LogAcsFileImportAdd(logErrore);
                    logBll.CloseConnection();

                    return Request.CreateResponse(HttpStatusCode.OK, item);
                }

                SaveRequest(item.RequestID, item);

                await Task.Run(() =>
                {
                    var logBll = new LogAcsFileImport_BLL();
                    var logImport = CreateLogImport(item);
                    int logId = logBll.LogAcsFileImportAdd(logImport);
                    logImport.Id = logId;

                    if (!ParseAndLog(item, logBll, logImport, out List<ImportRow> rows))
                        return;

                    SaveDetails(rows, logBll, logId);

                    ImportData(item, rows, logBll, logId);
                    RemoveOldRequests(i => i.RequestDate);
                });

                item.Data = null;
                item.Status = (int)FileStatus.PROCESSED;
                return Request.CreateResponse(HttpStatusCode.OK, item);

            }

            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }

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

        private bool ParseFile(int userID, ref GenericFileImport item, LogAcsFileImport_BLL logBll, int logId, out List<ImportRow> rows)
        {
            rows = new List<ImportRow>();
            LoadData();

            int result = ParseExcel(item.Data, out rows);

            switch (result)
            {
                case 0:
                    item.ErrorMessage = null;
                    break;
                case -1:
                    item.ErrorMessage = "Impossibile aprire il file";
                    break;
                case -2:
                    item.ErrorMessage = $"Il file supera il numero massimo di righe consentite ({MAX_ROWS})";
                    break;
                case -3:
                    item.ErrorMessage = "Le intestazioni del file non sono corrette. Le colonne attese sono: 'Codice chiave', 'Codice fiscale', 'Matricola'.";
                    break;
                default:
                    item.ErrorMessage = "Errore non specificato durante il parsing";
                    break;
            }

            bool hasParseError = result != 0;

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
            badges = badgeBLL.AcsBadgeGet(0, 0, null, null, null, 0, null, 0, 0, 0);
            badgeBLL.CloseConnection();

            var userBadgeBLL = new AcsUserBadge_BLL();
            userBadges = userBadgeBLL.AcsUserBadgeGet(0, 0, 0, null, null, null, null, 0, 0);
            userBadgeBLL.CloseConnection();
        }

        private int ParseExcel(byte[] fileData, out List<ImportRow> rows)
        {
            rows = new List<ImportRow>();

            var badgeCodesInFile = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            try
            {
                LoadOptions.DefaultGraphicEngine = new DefaultGraphicEngine("Arial");

                using (var stream = new MemoryStream(fileData))
                using (var workbook = new XLWorkbook(stream))
                {
                    var ws = workbook.Worksheet(1);

                    var expectedHeaders = new[] { "Marcatura", "Codice fiscale", "Matricola" };

                    for (int i = 0; i < expectedHeaders.Length; i++)
                    {
                        var header = ws.Cell(1, i + 1).GetString().Trim();
                        if (!string.Equals(header, expectedHeaders[i], StringComparison.OrdinalIgnoreCase))
                        {
                            return -3; 
                        }
                    }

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

                        var errors = new List<string>();

                        // Verifica duplicati all'interno del file
                        if (!string.IsNullOrWhiteSpace(badgeCode))
                        {
                            if (badgeCodesInFile.Contains(badgeCode))
                            {
                                errors.Add("Chiave duplicata nel file Excel.");
                            }
                            else
                            {
                                badgeCodesInFile.Add(badgeCode);
                            }
                        }

                        ValidateRow(row, errors);

                        row.Error = errors.Any() ? string.Join("; ", errors) : null;

                        rows.Add(row);
                    }
                }

                return 0;
            }
            catch (Exception e)
            {
                return -1;
            }
        }

        private void ValidateRow(ImportRow row, List<string> errors)
        {
            

            if (string.IsNullOrWhiteSpace(row.AcsBadgeCode))
                errors.Add("Marcatura mancante.");

            if (!string.IsNullOrWhiteSpace(row.FiscalCode) && !string.IsNullOrWhiteSpace(row.IdentCode))
                errors.Add("Valorizzare o il Codice Fiscale o la Matricola (non entrambi).");

            if (!string.IsNullOrWhiteSpace(row.FiscalCode) && !IsValidFiscalCode(row.FiscalCode))
                errors.Add("Codice fiscale non valido.");

            // Validazione badge
            row.Badge = badges.FirstOrDefault(b => b.AcsBadgeCode == row.AcsBadgeCode);
            if (row.Badge == null)
                errors.Add("Chiave non trovata.");

            // Validazione utente
            row.User = users.FirstOrDefault(u =>
                (!string.IsNullOrWhiteSpace(row.FiscalCode) && u.AcsUserFiscalCode == row.FiscalCode) ||
                (!string.IsNullOrWhiteSpace(row.IdentCode) && u.AcsUserIdentCode == row.IdentCode));

            if (row.User == null)
                errors.Add("Utente non trovato.");

            var alreadyAssigned = userBadges.Any(ub => ub.AcsBadgeID == row.Badge?.AcsBadgeID);

            if (alreadyAssigned)
            {
                errors.Add("Questa chiave è già assegnata ad un utente.");
            }

            var assignedToAnotherUser = userBadges.FirstOrDefault(ub =>
                                        ub.AcsBadgeID == row.Badge?.AcsBadgeID &&
                                        ub.AcsUserID != row.User?.AcsUserID);

            if (assignedToAnotherUser != null)
            {
                errors.Add("Questa chiave è già associata a questo utente.");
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
                        row.Error = $"Chiave o utente non trovati per la riga con codice {row.AcsBadgeCode}";
                        result = false;
                        continue;
                    }

                    var userBadge = new AcsUserBadge
                    {
                        AcsUserID = row.User.AcsUserID,
                        AcsBadgeID = row.Badge.AcsBadgeID,
                        AcsUserBadgeActive = true
                    };

                    int ret = userBadge_BLL.AcsUserBadgeUpd(-1, userBadge);

                    if (ret < 1)
                    {
                        item.ErrorMessage = $"Errore durante l'importazione della riga: {row.AcsBadgeCode}";
                        result = false;
                        break;
                    }
                }

                if (result)
                    tran.Commit();
                else
                    tran.Rollback();
            }
            catch (Exception ex)
            {
                tran?.Rollback();
                item.ErrorMessage = $"Errore durante l'importazione di una riga nel DB: {ex.Message}";
                result = false;
            }
            finally
            {
                try { userBadge_BLL?.CloseConnection(); } catch { }
            }

            return result;
        }

        private void ImportData(GenericFileImport item, List<ImportRow> rows, LogAcsFileImport_BLL logBll, int logId)
        {
            bool importOk = rows.Any(r => r.IsValid);
            List<ImportRow> errorRows = rows.Where(r => !r.IsValid).ToList();
            string logMessage = "";

            try
            {
                // Importa solo le righe valide
                if (importOk)
                {
                    var validRows = rows.Where(r => r.IsValid).ToList();
                    ImportRows(ref item, validRows);
                }

                // Se ci sono righe con errori, salva il file con le sole righe errate
                if (errorRows.Count > 0)
                {
                    byte[] errorFile = GenerateErrorExcel(errorRows);

                    var attachment = new LogAcsFileImportAttachment
                    {
                        ImportLogId = logId,
                        FileType = "ERROR",
                        FileName = "AcsUserBadgeImport_Error.xlsx",
                        FileData = errorFile
                    };

                    logBll.LogAcsFileImportAttachmentAdd(attachment);

                    logMessage = importOk
                       ? "Importazione completata parzialmente con errori. " + item.ErrorMessage
                       : "Errore durante l'importazione. Nessuna riga valida trovata.";

                    logBll.LogAcsFileImportUpdate(logId, ImportStatus.ERROR, LevelLog.WARN, logMessage);
                }
                else if (importOk)
                {
                    logMessage = "Importazione completata con successo.";

                    if (string.IsNullOrEmpty(item.ErrorMessage))
                    {
                        logBll.LogAcsFileImportUpdate(logId, ImportStatus.COMPLETED, LevelLog.INFO, logMessage);
                    }
                    else
                    {
                        logBll.LogAcsFileImportUpdate(logId, ImportStatus.ERROR, LevelLog.ERROR, item.ErrorMessage);
                    }
                }
                else
                {
                    logMessage = "Errore durante l'importazione. Nessuna riga valida presente.";
                    logBll.LogAcsFileImportUpdate(logId, ImportStatus.ERROR, LevelLog.ERROR, logMessage);
                }
            }
            catch (Exception ex)
            {
                logBll.LogAcsFileImportUpdate(logId, ImportStatus.ERROR, LevelLog.ERROR, "Errore durante l'importazione: " + ex.Message);
                throw;
            }
        }

        private void SaveDetails(List<ImportRow> rows, LogAcsFileImport_BLL logBll, int logId)
        {
            List<LogAcsFileImportDetail> detailList = new List<LogAcsFileImportDetail>();

            foreach (var (row, index) in rows.Select((r, i) => (r, i)))
            {
                detailList.Add(new LogAcsFileImportDetail
                {
                    ImportLogId = logId,
                    RowIndex = index + 2,
                    RowErrMessage = row.Error,
                    IsRowImportedOk = row.IsValid,
                    ValidationStatus = row.IsValid ? "VALID" : "INVALID",
                    OriginalData = $"Marcatura:{row.AcsBadgeCode}, CF:{row.FiscalCode}, Matricola:{row.IdentCode}"
                });
            }

            logBll.LogAcsFileImportDetailAddBulk(detailList);
        }

        private byte[] GenerateErrorExcel(List<ImportRow> errorRows)
        {
            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Errori");

                worksheet.Cell(1, 1).Value = "Marcatura";
                worksheet.Cell(1, 2).Value = "Codice fiscale";
                worksheet.Cell(1, 3).Value = "Matricola";

                int rowIndex = 2;
                foreach (var row in errorRows)
                {
                    worksheet.Cell(rowIndex, 1).Value = row.AcsBadgeCode;
                    worksheet.Cell(rowIndex, 2).Value = row.FiscalCode;
                    worksheet.Cell(rowIndex, 3).Value = row.IdentCode;
                    rowIndex++;
                }

                worksheet.Columns().AdjustToContents();

                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    return stream.ToArray();
                }
            }
        }


        private bool ParseAndLog(GenericFileImport item, LogAcsFileImport_BLL logBll, LogAcsFileImport logImport, out List<ImportRow> rows)
        {
            bool success = ParseFile(item.UserID, ref item, logBll, logImport.Id, out rows);

            if (success && rows.Count == 0)
            {
                string errorMsg = "Il file non contiene righe da importare.";
                item.ErrorMessage = errorMsg;
                item.Status = (int)FileStatus.PARSED;
                item.RowsToImport = 0;
                item.RowsWithErrors = 0;
                item.RowsErrors = new FileRowError[0];

                logBll.LogAcsFileImportUpdate(logImport.Id, ImportStatus.ERROR, LevelLog.ERROR, errorMsg, 0, 0);
                return false;
            }

            logBll.LogAcsFileImportUpdate(logImport.Id, ImportStatus.PARSED, LevelLog.INFO, "Fine Parsing", item.RowsToImport, item.RowsWithErrors);

            if (!success)
            {
                logBll.LogAcsFileImportUpdate(logImport.Id, ImportStatus.ERROR, LevelLog.ERROR, item.ErrorMessage ?? "Errore durante il parsing dei dati");
                return false;
            }

            return true;
        }

        private LogAcsFileImport CreateLogImport(GenericFileImport item)
        {
            return new LogAcsFileImport
            {
                Microservice = "AccessControl",
                ImportType = "UserBadge",
                EntityTargeted = "AcsUserBadge",
                LevelLog = LevelLog.INFO,
                Logger = "AcsUserBadgeImport",
                ImportStatus = ImportStatus.PARSING,
                LogOperatorUserID = item.UserID,
                FileName = item.FileName,
                FileData = item.Data,
                RowsToImport = 0,
                RowsWithErrors = 0,
                FileMimeType = MimeMapping.GetMimeMapping(item.FileName),
            };
        }

        private bool IsValidXlsxFile(byte[] fileData)
        {
            try
            {
                using (var stream = new MemoryStream(fileData))
                using (var archive = new System.IO.Compression.ZipArchive(stream, System.IO.Compression.ZipArchiveMode.Read, true))
                {
                    return archive.Entries.Any(e => e.FullName.Equals("xl/workbook.xml", StringComparison.OrdinalIgnoreCase));
                }
            }
            catch
            {
                return false;
            }
        }

        private LogAcsFileImport CreateLogImportErroreEstensione(GenericFileImport item)
        {
            return new LogAcsFileImport
            {
                Microservice = "AccessControl",
                ImportType = "UserBadge",
                EntityTargeted = "AcsUserBadge",
                LevelLog = LevelLog.ERROR,
                Logger = "AcsUserBadgeImport",
                ImportStatus = ImportStatus.ERROR,
                LogOperatorUserID = item.UserID,
                FileName = item.FileName,
                Message = item.ErrorMessage,
                FileMimeType = MimeMapping.GetMimeMapping(item.FileName),
                FileData = null,
                RowsToImport = 0,
                RowsWithErrors = 0
            };
        }


    }
}


