using ClosedXML.Excel;
using ClosedXML.Graphics;
using DocumentFormat.OpenXml.Spreadsheet;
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
using System.Globalization;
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
    [RoutePrefix("SiteImport")]
    public class SiteImportController : ApiController
    {
        private static readonly Dictionary<string, GenericFileImport> requests = new Dictionary<string, GenericFileImport>();
        private static int MAX_ROWS = 3000;

        private List<SiteSubtype> subsite;
        private List<City> cities;
        private List<Site> existingSites;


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

                    LoadData();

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

        private byte[] GenerateErrorExcel(List<ImportRow> errorRows)
        {
            using (var workbook = new XLWorkbook())
            {
                var ws = workbook.Worksheets.Add("Errori_SiteImport");

                var headers = new[]
                {
                    "Sait ID", "Source ID", "Site Name", "Subgroup",
                    "City", "Address", "Latitude", "Longitude"
                };

                for (int i = 0; i < headers.Length; i++)
                {
                    ws.Cell(1, i + 1).Value = headers[i];
                    ws.Cell(1, i + 1).Style.Font.Bold = true;
                }

                int rowIdx = 2;
                foreach (var row in errorRows)
                {
                    ws.Cell(rowIdx, 1).Value = row.SaitID;
                    ws.Cell(rowIdx, 2).Value = row.SourceID;
                    ws.Cell(rowIdx, 3).Value = row.SiteName;
                    ws.Cell(rowIdx, 4).Value = row.SubsiteName;
                    ws.Cell(rowIdx, 5).Value = row.City;
                    ws.Cell(rowIdx, 6).Value = row.Address;
                    ws.Cell(rowIdx, 7).Value = row.Latitude;
                    ws.Cell(rowIdx, 8).Value = row.Longitude;
                    rowIdx++;
                }

                ws.Columns().AdjustToContents();

                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    return stream.ToArray();
                }
            }
        }



        private int ParseExcel(byte[] fileData, out List<ImportRow> rows)
        {
            rows = new List<ImportRow>();

            try
            {
                LoadOptions.DefaultGraphicEngine = new DefaultGraphicEngine("Calibri");
                    
                
                using (var stream = new MemoryStream(fileData))
                using (var workbook = new XLWorkbook(stream))
                {
                    var ws = workbook.Worksheet(1);

                    var expectedHeaders = new[] {
                        "Sait ID", "Source ID", "Site Name", "Subgroup", "City", "Address", "Latitude", "Longitude"
                    };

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
                        var row = new ImportRow
                        {
                            SaitID = ws.Cell(r, 1).GetString().Trim(),
                            SourceID = ws.Cell(r, 2).GetString().Trim(),
                            SiteName = ws.Cell(r, 3).GetString().Trim(),
                            SubsiteName = ws.Cell(r, 4).GetString().Trim(),
                            City = ws.Cell(r, 5).GetString().Trim(),
                            Address = ws.Cell(r, 6).GetString().Trim(),
                            Latitude = ws.Cell(r, 7).GetString().Trim(),
                            Longitude = ws.Cell(r, 8).GetString().Trim()
                        };

                        ValidateRow(row);
                        rows.Add(row);
                    }
                }

                return 0;
            }
            catch (Exception ex)
            {
                Log.WriteError("SiteImport.ParseExcel: " + ex.Message, "ParseExcel", "SiteImport", "Landscape.AccessControl", ex);
                return -1;
            }
        }

        private void LoadData()
        {
            var siteBLL = new Site_BLL();
            subsite = siteBLL.SiteSubtypeGet();
            existingSites = siteBLL.SiteGet(-1, 0, null, null, null, null, 0, 0);
            siteBLL.CloseConnection();

            var cityBLL = new City_BLL();
            cities = cityBLL.CityGet(); 
            cityBLL.CloseConnection();
        }

        private void ValidateRow(ImportRow row)
        {
            var errors = new List<string>();

            // Campi obbligatori
            if (string.IsNullOrWhiteSpace(row.SaitID))
                errors.Add("Campo obbligatorio mancante: Sait ID");

            if (string.IsNullOrWhiteSpace(row.SourceID))
                errors.Add("Campo obbligatorio mancante: Source ID");

            if (string.IsNullOrWhiteSpace(row.SiteName))
                errors.Add("Campo obbligatorio mancante: Nome sito");

            if (string.IsNullOrWhiteSpace(row.SubsiteName))
                errors.Add("Campo obbligatorio mancante: Subgroup");

            if (string.IsNullOrWhiteSpace(row.City))
                errors.Add("Campo obbligatorio mancante: Comune");

            if (string.IsNullOrWhiteSpace(row.Address))
                errors.Add("Campo obbligatorio mancante: Indirizzo");

            if (string.IsNullOrWhiteSpace(row.Latitude))
                errors.Add("Campo obbligatorio mancante: Latitudine");

            if (string.IsNullOrWhiteSpace(row.Longitude))
                errors.Add("Campo obbligatorio mancante: Longitudine");

            if (!string.IsNullOrWhiteSpace(row.SubsiteName))
            {
                var subgroup = subsite.FirstOrDefault(s =>
                    string.Equals(s.SiteSubtypeName, row.SubsiteName, StringComparison.OrdinalIgnoreCase));
                if (subgroup != null)
                    row.SubsiteID = subgroup.SiteSubtypeID;
                else
                    errors.Add($"Subgroup '{row.SubsiteName}' non trovato");
            }

            // Lookup City
            if (!string.IsNullOrWhiteSpace(row.City))
            {
                var city = cities.FirstOrDefault(c =>
                    string.Equals(c.CityName, row.City, StringComparison.OrdinalIgnoreCase));
                if (city != null)
                    row.CityID = city.CityID;
                else
                    errors.Add($"Comune '{row.City}' non trovato");
            }

            if (!TryParseCoordinate(row.Latitude, out double lat))
                errors.Add($"Latitudine non valida: '{row.Latitude}'");
            else
                row.LatitudeParsed = lat;

            if (!TryParseCoordinate(row.Longitude, out double lon))
                errors.Add($"Longitudine non valida: '{row.Longitude}'");
            else
                row.LongitudeParsed = lon;


            // Controllo se il sito esiste già nel DB
            bool alreadyExists = existingSites.Any(s =>
                string.Equals(s.SiteName, row.SiteName, StringComparison.OrdinalIgnoreCase) ||
                string.Equals(s.EnelSaitID, row.SaitID, StringComparison.OrdinalIgnoreCase));

            if (alreadyExists)
                errors.Add($"Sito già presente nel DB: '{row.SaitID}'");

            row.Error = errors.Any() ? string.Join("; ", errors) : null;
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

                // Se ci sono righe con errori, salva il file con gli errori
                if (errorRows.Count > 0)
                {
                    byte[] errorFile = GenerateErrorExcel(errorRows);

                    var attachment = new LogAcsFileImportAttachment
                    {
                        ImportLogId = logId,
                        FileType = "ERROR",
                        FileName = "SiteImport_Error.xlsx",
                        FileData = errorFile
                    };

                    logBll.LogAcsFileImportAttachmentAdd(attachment);

                    logMessage = importOk
                        ? "Importazione completata parzialmente con errori " + item.ErrorMessage
                        : "Errore durante l'importazione. Nessuna riga valida trovata ";

                    logBll.LogAcsFileImportUpdate(logId, ImportStatus.ERROR, LevelLog.WARN, logMessage);
                }
                else if (importOk)
                {
                    logMessage = "Importazione completata con successo.";
                    if(string.IsNullOrEmpty(item.ErrorMessage))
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

        private bool ImportRows(ref GenericFileImport item, List<ImportRow> rows)
        {
            bool result = true;
            SqlTransaction tran = null;
            Site_BLL site_BLL = null;

            try
            {
                site_BLL = new Site_BLL();
                tran = site_BLL.BeginTran();

                foreach (var row in rows)
                {
                    if (!string.IsNullOrWhiteSpace(row.Error))
                    {
                        result = false;
                        continue;
                    }

                    var site = new Site
                    {
                        SiteName = row.SiteName,
                        SiteAddress = row.Address,
                        SiteLatitude = row.LatitudeParsed,
                        SiteLongitude = row.LongitudeParsed,
                        SiteCityID = row.CityID ?? 0,
                        SiteSubtypeID = row.SubsiteID ?? 0,
                        EnelSaitID = row.SaitID,
                        EnelSourceID = row.SourceID
                    };

                    int ret = site_BLL.SiteUpd(-1, site);

                    if (ret < 1)
                    {
                        item.ErrorMessage = $"Errore durante l'importazione della riga: {row.SaitID}";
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
                try { site_BLL?.CloseConnection(); } catch { }
            }

            
            return result;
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

            if (!success)
            {
                logBll.LogAcsFileImportUpdate(logImport.Id, ImportStatus.ERROR, LevelLog.ERROR, item.ErrorMessage ?? "Errore durante il parsing dei dati.");
                return false;
            }

            logBll.LogAcsFileImportUpdate(
                logImport.Id,
                ImportStatus.PARSED,
                LevelLog.INFO,
                "Fine Parsing",
                item.RowsToImport,
                item.RowsWithErrors
            );

            return true;
        }

        private bool ParseFile(int userID, ref GenericFileImport item, LogAcsFileImport_BLL logBll, int logId, out List<ImportRow> rows)
        {
            rows = new List<ImportRow>();
            
            int result = ParseExcel(item.Data, out rows);

            switch (result)
            {
                case 0:
                    item.ErrorMessage = null;
                    break;
                case -1:
                    item.ErrorMessage = "Impossibile aprire il file.";
                    break;
                case -2:
                    item.ErrorMessage = $"Il file supera il numero massimo di righe consentite ({MAX_ROWS}).";
                    break;
                case -3:
                    item.ErrorMessage = "Le intestazioni del file non sono corrette. Le colonne attese sono: 'Sait ID', 'Source ID', 'Site Name', 'Subgroup', 'City', 'Address', 'Latitude', 'Longitude'.";
                    break;
                default:
                    item.ErrorMessage = "Errore non specificato durante il parsing.";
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
                    OriginalData = $"SaitID:{row.SaitID}, SourceID:{row.SourceID}, SiteName:{row.SiteName}, Subgroup:{row.SubsiteName}, City:{row.City}, Address:{row.Address}, Lat:{row.Latitude}, Lon:{row.Longitude}"
                });
            }

            logBll.LogAcsFileImportDetailAddBulk(detailList);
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

        private LogAcsFileImport CreateLogImport(GenericFileImport item)
        {
            return new LogAcsFileImport
            {
                Microservice = "AccessControl",
                ImportType = "Site",
                EntityTargeted = "Site",
                LevelLog = LevelLog.INFO,
                Logger = "SiteImport",
                ImportStatus = ImportStatus.PARSING,
                LogOperatorUserID = item.UserID,
                FileName = item.FileName,
                FileData = item.Data,
                RowsToImport = 0,
                RowsWithErrors = 0,
                FileMimeType = MimeMapping.GetMimeMapping(item.FileName),
            };
        }

        private LogAcsFileImport CreateLogImportErroreEstensione(GenericFileImport item)
        {
            return new LogAcsFileImport
            {
                Microservice = "AccessControl",
                ImportType = "Site",
                EntityTargeted = "Site",
                LevelLog = LevelLog.ERROR,
                Logger = "SiteImport",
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



        private bool TryParseCoordinate(string input, out double value)
        {
            value = 0;

            if (string.IsNullOrWhiteSpace(input))
                return true; 

            input = input.Trim().Replace(',', '.'); 

            return double.TryParse(input, NumberStyles.Any, CultureInfo.InvariantCulture, out value);
        }



        public class ImportRow
        {
            public string SaitID { get; set; }
            public string SourceID { get; set; }
            public string SiteName { get; set; }
            public string SubsiteName { get; set; }
            public string City { get; set; }
            public string Address { get; set; }
            public string Latitude { get; set; }
            public string Longitude { get; set; }

            public double LatitudeParsed { get; set; }
            public double LongitudeParsed { get; set; }

            public int? SubsiteID { get; set; }
            public int? CityID { get; set; }

            public bool IsValid => string.IsNullOrWhiteSpace(Error);
            public string Error { get; set; }
        }

    }

}