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
    [RoutePrefix("AcsUserImport")]
    public class AcsUserImportController : ApiController
    {
        private static readonly Dictionary<string, GenericFileImport> requests = new Dictionary<string, GenericFileImport>();
        private static int MAX_ROWS = 3000;

        private List<AcsUser> existingUsers;
        private List<AcsRole> roles;
        private List<AcsCompany> companies;
        private List<AcsUserType> userTypes;
        private List<Gender> genders;
        private List<Tenant> tenants;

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

        private void LoadData()
        {
            var userBLL = new AcsUser_BLL();
            existingUsers = userBLL.AcsUserGet(0, null, null, null, null, null, null, null, null, null, null, null, null, null, 0, 0, 0, 0);
            userBLL.CloseConnection();

            var companyBLL = new AcsCompany_BLL();
            companies = companyBLL.AcsCompanyGet(0, null, null, 0, 0); 
            companyBLL.CloseConnection();

            var roleBLL = new AcsRole_BLL();
            roles = roleBLL.AcsRoleGet(0, null, null, 0, 0); 
            roleBLL.CloseConnection();

            var userTypeBLL = new AcsUserType_BLL();
            userTypes = userTypeBLL.AcsUserTypeGet(); 
            userTypeBLL.CloseConnection();

            var genderBLL = new Gender_BLL();
            genders = genderBLL.GenderGet(); 
            genderBLL.CloseConnection();

            var tenantBLL = new Tenant_BLL();
            tenants = tenantBLL.TenantGet(0, 0, null, 0, 0); 
            tenantBLL.CloseConnection();
        }

        private bool ImportRows(ref GenericFileImport item, List<ImportRow> rows)
        {
            bool result = true;
            SqlTransaction tran = null;
            AcsUser_BLL user_BLL = null;

            try
            {
                user_BLL = new AcsUser_BLL();
                tran = user_BLL.BeginTran();

                foreach (var row in rows)
                {
                    if (!string.IsNullOrWhiteSpace(row.Error))
                    {
                        result = false;
                        continue;
                    }

                    var user = new AcsUser
                    {
                        AcsUserID = row.ExistingUser?.AcsUserID ?? 0,
                        AcsUserName = row.FirstName,
                        AcsUserLastName = row.LastName,
                        AcsUserFiscalCode = row.FiscalCode,
                        AcsUserIdentCode = row.IdentCode,
                        AcsUserCompanyID = row.CompanyID ?? 0,
                        AcsUserRoleID = row.RoleID ?? 0,
                        GenderID = row.GenderID ?? 0,
                        AcsUserTypeID = row.UserTypeID ?? 0,
                        AcsUserOperUnit = row.OperUnitCode,
                        AcsUserTenantID = row.TenantID ?? 0
                    };

                    int ret = user_BLL.AcsUserUpd(-1, user);

                    if (ret < 1)
                    {
                        row.Error = $"Errore durante {(row.ExistingUser != null ? "l'aggiornamento" : "l'inserimento")} dell'utente {row.FirstName} {row.LastName}";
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
                Log.WriteError("ImportRows SQL Error: " + ex.Message, "ImportRows", "UserImport", "Landscape.AccessControl", ex);
                result = false;
            }
            catch (Exception ex)
            {
                tran?.Rollback();
                Log.WriteError("ImportRows Error: " + ex.Message, "ImportRows", "UserImport", "Landscape.AccessControl", ex);
                result = false;
            }
            finally
            {
                try { user_BLL?.CloseConnection(); } catch { }
            }

            item.RowsWithErrors = rows.Count(r => !r.IsValid);
            item.RowsErrors = rows
                .Select((r, idx) => !r.IsValid ? new FileRowError(idx + 2, r.Error) : null)
                .Where(e => e != null)
                .ToArray();

            Log.WriteInfo($"ImportRows completed. Result = {result}, Rows = {rows.Count}", "ImportRows", "UserImport", "Landscape.AccessControl");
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

                // Se ci sono righe con errori, salva il file degli errori
                if (errorRows.Count > 0)
                {
                    byte[] errorFile = GenerateErrorExcel(errorRows);

                    var attachment = new LogAcsFileImportAttachment
                    {
                        ImportLogId = logId,
                        FileType = "ERROR",
                        FileName = "AcsUserImport_Error.xlsx",
                        FileData = errorFile
                    };

                    logBll.LogAcsFileImportAttachmentAdd(attachment);

                    logMessage = importOk
                        ? "Importazione completata parzialmente con errori"
                        : "Errore durante l'importazione. Nessuna riga valida trovata.";

                    logBll.LogAcsFileImportUpdate(logId, ImportStatus.ERROR, LevelLog.ERROR, logMessage);
                }
                else if (importOk)
                {
                    logMessage = "Importazione completata con successo.";
                    logBll.LogAcsFileImportUpdate(logId, ImportStatus.COMPLETED, LevelLog.INFO, logMessage);
                }
                //else
                //{
                //    logMessage = "Errore durante l'importazione. Nessuna riga valida presente.";
                //    logBll.LogAcsFileImportUpdate(logId, ImportStatus.ERROR, LevelLog.ERROR, logMessage);
                //}
            }
            catch (Exception ex)
            {
                logBll.LogAcsFileImportUpdate(logId, ImportStatus.ERROR, LevelLog.ERROR, "Errore durante l'importazione: " + ex.Message);
                throw;
            }
        }


        //private void ImportData(GenericFileImport item, List<ImportRow> rows, LogAcsFileImport_BLL logBll, int logId)
        //{
        //    if (rows.All(r => r.IsValid))
        //    {
        //        bool importOk = ImportRows(ref item, rows);

        //        if (!importOk)
        //        {
        //            item.ErrorMessage = "Errore durante l'importazione dei dati nel database.";
        //            logBll.LogAcsFileImportUpdate(logId, ImportStatus.ERROR, LevelLog.ERROR, item.ErrorMessage);
        //        }
        //        else
        //        {
        //            logBll.LogAcsFileImportUpdate(logId, ImportStatus.COMPLETED, LevelLog.INFO, "Importazione completata con successo.");
        //        }
        //    }
        //    else
        //    {
        //        logBll.LogAcsFileImportUpdate(logId, ImportStatus.ERROR, LevelLog.ERROR, "Errore durante il parsing dei dati");
        //    }
        //}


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
            LoadData();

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
                    item.ErrorMessage = "Le intestazioni del file non sono corrette. Le colonne attese sono: 'Nome', 'Cognome', 'Codice Fiscale', 'Matricola', 'Codice Unità Operativa'.";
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

        private byte[] GenerateErrorExcel(List<ImportRow> errorRows)
        {
            using (var workbook = new XLWorkbook())
            {
                var ws = workbook.Worksheets.Add("Errori_AcsUserImport");

                var headers = new[]
                {
            "Ruolo", "Cognome", "Nome", "Azienda", "Matricola",
            "Codice Fiscale", "Email", "Cellulare",
            "Codice Unita Operativa", "Descrizione Unita Operativa",
            "Tipo", "Genere"
        };

                // Intestazioni
                for (int i = 0; i < headers.Length; i++)
                {
                    ws.Cell(1, i + 1).Value = headers[i];
                    ws.Cell(1, i + 1).Style.Font.Bold = true;
                }

                // Righe con errore
                int rowIdx = 2;
                foreach (var row in errorRows)
                {
                    ws.Cell(rowIdx, 1).Value = row.RoleName;
                    ws.Cell(rowIdx, 2).Value = row.LastName;
                    ws.Cell(rowIdx, 3).Value = row.FirstName;
                    ws.Cell(rowIdx, 4).Value = row.CompanyName;
                    ws.Cell(rowIdx, 5).Value = row.IdentCode;
                    ws.Cell(rowIdx, 6).Value = row.FiscalCode;
                    ws.Cell(rowIdx, 7).Value = row.Email;
                    ws.Cell(rowIdx, 8).Value = row.Phone;
                    ws.Cell(rowIdx, 9).Value = row.OperUnitCode;
                    ws.Cell(rowIdx, 10).Value = row.OperUnitDescr;
                    ws.Cell(rowIdx, 11).Value = row.UserTypeName;
                    ws.Cell(rowIdx, 12).Value = row.GenderName;

                    rowIdx++;
                }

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
                // evita problemi di font mancanti nei microservizi
                LoadOptions.DefaultGraphicEngine = new DefaultGraphicEngine("Arial");

                using (var stream = new MemoryStream(fileData))
                using (var workbook = new XLWorkbook(stream))
                {
                    var ws = workbook.Worksheet(1);

                    var expectedHeaders = new[]
                    {
                        "Ruolo", "Cognome", "Nome", "Azienda", "Matricola",
                        "Codice Fiscale", "Email", "Cellulare",
                        "Codice Unita Operativa", "Descrizione Unita Operativa",
                        "Tipo", "Genere"
                    };

                    for (int i = 0; i < expectedHeaders.Length; i++)
                    {
                        var header = ws.Cell(1, i + 1).GetString().Trim();
                        if (!string.Equals(header, expectedHeaders[i], StringComparison.OrdinalIgnoreCase))
                        {
                            return -3; // intestazioni errate
                        }
                    }

                    var lastRow = ws.LastRowUsed().RowNumber();
                    if (lastRow > MAX_ROWS)
                        return -2;

                    for (int r = 2; r <= lastRow; r++)
                    {
                        var roleName = ws.Cell(r, 1).GetString().Trim();
                        var lastName = ws.Cell(r, 2).GetString().Trim();
                        var firstName = ws.Cell(r, 3).GetString().Trim();
                        var companyName = ws.Cell(r, 4).GetString().Trim();
                        var identCode = ws.Cell(r, 5).GetString().Trim();
                        var fiscalCode = ws.Cell(r, 6).GetString().Trim();
                        var email = ws.Cell(r, 7).GetString().Trim();
                        var phone = ws.Cell(r, 8).GetString().Trim();
                        var operUnitCode = ws.Cell(r, 9).GetString().Trim();
                        var operUnitDescr = ws.Cell(r, 10).GetString().Trim();
                        var userTypeName = ws.Cell(r, 11).GetString().Trim();
                        var genderName = ws.Cell(r, 12).GetString().Trim();

                        // salta righe completamente vuote
                        if (string.IsNullOrWhiteSpace(lastName) &&
                            string.IsNullOrWhiteSpace(firstName) &&
                            string.IsNullOrWhiteSpace(identCode) &&
                            string.IsNullOrWhiteSpace(fiscalCode))
                            continue;

                        var row = new ImportRow
                        {
                            RoleName = roleName,
                            LastName = lastName,
                            FirstName = firstName,
                            CompanyName = companyName,
                            IdentCode = identCode,
                            FiscalCode = fiscalCode,
                            Email = email,
                            Phone = phone,
                            OperUnitCode = operUnitCode,
                            OperUnitDescr = operUnitDescr,
                            UserTypeName = userTypeName,
                            GenderName = genderName
                        };

                        ValidateRow(row);
                        rows.Add(row);
                    }
                }

                return 0;
            }
            catch (Exception ex)
            {
                Log.WriteError("AcsUserImport.ParseExcel: " + ex.Message, "ParseExcel", "AcsUserImport", "Landscape.AccessControl", ex);
                return -1;
            }
        }

        private void ValidateRow(ImportRow row)
        {
            List<string> errors = new List<string>();

            if (string.IsNullOrWhiteSpace(row.FirstName))
                errors.Add("Campo obbligatorio mancante: Nome");

            if (string.IsNullOrWhiteSpace(row.LastName))
                errors.Add("Campo obbligatorio mancante: Cognome");

            if (string.IsNullOrWhiteSpace(row.FiscalCode))
                errors.Add("Campo obbligatorio mancante: Codice Fiscale");

            if (string.IsNullOrWhiteSpace(row.IdentCode))
                errors.Add("Campo obbligatorio mancante: Matricola");

            if (string.IsNullOrWhiteSpace(row.OperUnitCode))
                errors.Add("Campo obbligatorio mancante: Codice unita operativa");
            else if (row.OperUnitCode.Length != 10 || !row.OperUnitCode.All(char.IsDigit))
                errors.Add("Codice unita operativa deve contenere 10 cifre numeriche");

            if (!string.IsNullOrWhiteSpace(row.FiscalCode) && !IsValidFiscalCode(row.FiscalCode))
                errors.Add("Codice fiscale non valido");

            if (!string.IsNullOrWhiteSpace(row.CompanyName))
            {
                var company = companies.FirstOrDefault(c =>
                    string.Equals(c.AcsCompanyName, row.CompanyName, StringComparison.OrdinalIgnoreCase));
                if (company != null)
                    row.CompanyID = company.AcsCompanyID;
                else
                    errors.Add($"Azienda '{row.CompanyName}' non trovata");
            }

            if (!string.IsNullOrWhiteSpace(row.RoleName))
            {
                var role = roles.FirstOrDefault(r =>
                    string.Equals(r.AcsRoleName, row.RoleName, StringComparison.OrdinalIgnoreCase));
                if (role != null)
                    row.RoleID = role.AcsRoleID;
                else
                    errors.Add($"Ruolo '{row.RoleName}' non trovato");
            }

            if (!string.IsNullOrWhiteSpace(row.UserTypeName))
            {
                var type = userTypes.FirstOrDefault(t =>
                    string.Equals(t.AcsUserTypeName, row.UserTypeName, StringComparison.OrdinalIgnoreCase));
                if (type != null)
                    row.UserTypeID = type.AcsUserTypeID;
                else
                    errors.Add($"Tipo utente '{row.UserTypeName}' non trovato");
            }

            if (!string.IsNullOrWhiteSpace(row.GenderName))
            {
                var gender = genders.FirstOrDefault(g =>
                    string.Equals(g.GenderName, row.GenderName, StringComparison.OrdinalIgnoreCase));
                if (gender != null)
                    row.GenderID = gender.GenderID;
                else
                    errors.Add($"Genere '{row.GenderName}' non trovato");
            }

            var tenantCode = row.OperUnitCode?.Length >= 5 ? row.OperUnitCode.Substring(0, 5) : null;
            if (!string.IsNullOrWhiteSpace(tenantCode))
            {
                var tenant = tenants.FirstOrDefault(t =>
                    string.Equals(t.TenantCodTerr, tenantCode, StringComparison.OrdinalIgnoreCase));
                if (tenant != null)
                    row.TenantID = tenant.TenantID;
                else
                    errors.Add($"Area con codice territoriale '{tenantCode}' non trovata");
            }

            if (!string.IsNullOrWhiteSpace(row.FiscalCode) || !string.IsNullOrWhiteSpace(row.IdentCode))
            {
                row.ExistingUser = existingUsers.FirstOrDefault(u =>
                    (!string.IsNullOrWhiteSpace(row.FiscalCode) && u.AcsUserFiscalCode == row.FiscalCode) ||
                    (!string.IsNullOrWhiteSpace(row.IdentCode) && u.AcsUserIdentCode == row.IdentCode));

                if (row.ExistingUser != null)
                    errors.Add($"Utente già presente nel sistema (CF: {row.FiscalCode}, Matricola: {row.IdentCode})");
            }

            row.Error = errors.Any() ? string.Join("; ", errors) : null;
        }



        //private void ValidateRow(ImportRow row)
        //{

        //    if (string.IsNullOrWhiteSpace(row.FirstName))
        //    {
        //        row.Error = "Campo obbligatorio mancante: Nome";
        //        return;
        //    }

        //    if (string.IsNullOrWhiteSpace(row.LastName))
        //    {
        //        row.Error = "Campo obbligatorio mancante: Cognome";
        //        return;
        //    }

        //    if (string.IsNullOrWhiteSpace(row.FiscalCode))
        //    {
        //        row.Error = "Campo obbligatorio mancante: Codice Fiscale";
        //        return;
        //    }

        //    if (string.IsNullOrWhiteSpace(row.IdentCode))
        //    {
        //        row.Error = "Campo obbligatorio mancante: Matricola";
        //        return;
        //    }

        //    if (string.IsNullOrWhiteSpace(row.OperUnitCode))
        //    {
        //        row.Error = "Campo obbligatorio mancante: Codice unita operativa";
        //        return;
        //    }

        //    if (row.OperUnitCode.Length != 10 || !row.OperUnitCode.All(char.IsDigit))
        //    {
        //        row.Error = "Codice unita operativa deve contenere 10 cifre numeriche";
        //        return;
        //    }

        //    if (!IsValidFiscalCode(row.FiscalCode))
        //    {
        //        row.Error = "Codice fiscale non valido";
        //        return;
        //    }

        //    if (!string.IsNullOrWhiteSpace(row.CompanyName))
        //    {
        //        var company = companies.FirstOrDefault(c =>
        //            string.Equals(c.AcsCompanyName, row.CompanyName, StringComparison.OrdinalIgnoreCase));
        //        if (company != null)
        //            row.CompanyID = company.AcsCompanyID;
        //        else
        //        {
        //            row.Error = $"Azienda '{row.CompanyName}' non trovata";
        //            return;
        //        }
        //    }

        //    if (!string.IsNullOrWhiteSpace(row.RoleName))
        //    {
        //        var role = roles.FirstOrDefault(r =>
        //            string.Equals(r.AcsRoleName, row.RoleName, StringComparison.OrdinalIgnoreCase));
        //        if (role != null)
        //            row.RoleID = role.AcsRoleID;
        //        else
        //        {
        //            row.Error = $"Ruolo '{row.RoleName}' non trovato";
        //            return;
        //        }
        //    }

        //    if (!string.IsNullOrWhiteSpace(row.UserTypeName))
        //    {
        //        var type = userTypes.FirstOrDefault(t =>
        //            string.Equals(t.AcsUserTypeName, row.UserTypeName, StringComparison.OrdinalIgnoreCase));
        //        if (type != null)
        //            row.UserTypeID = type.AcsUserTypeID;
        //        else
        //        {
        //            row.Error = $"Tipo utente '{row.UserTypeName}' non trovato";
        //            return;
        //        }
        //    }

        //    if (!string.IsNullOrWhiteSpace(row.GenderName))
        //    {
        //        var gender = genders.FirstOrDefault(g =>
        //            string.Equals(g.GenderName, row.GenderName, StringComparison.OrdinalIgnoreCase));
        //        if (gender != null)
        //            row.GenderID = gender.GenderID;
        //        else
        //        {
        //            row.Error = $"Genere '{row.GenderName}' non trovato";
        //            return;
        //        }
        //    }

        //    var tenantCode = row.OperUnitCode.Length >= 5 ? row.OperUnitCode.Substring(0, 5) : null;
        //    if (!string.IsNullOrWhiteSpace(tenantCode))
        //    {
        //        var tenant = tenants.FirstOrDefault(t =>
        //            string.Equals(t.TenantCodTerr, tenantCode, StringComparison.OrdinalIgnoreCase));
        //        if (tenant != null)
        //            row.TenantID = tenant.TenantID;
        //        else
        //        {
        //            row.Error = $"Area con codice territoriale '{tenantCode}' non trovato";
        //            return;
        //        }
        //    }

        //    // Cerca l'utente già presente (per CF o Matricola)
        //    row.ExistingUser = existingUsers.FirstOrDefault(u =>
        //        (!string.IsNullOrWhiteSpace(row.FiscalCode) && u.AcsUserFiscalCode == row.FiscalCode) ||
        //        (!string.IsNullOrWhiteSpace(row.IdentCode) && u.AcsUserIdentCode == row.IdentCode));

        //    if (row.ExistingUser != null)
        //    {
        //        row.Error = $"Utente già presente nel sistema (CF: {row.FiscalCode}, Matricola: {row.IdentCode})";
        //        return;
        //    }

        //}

        private bool IsValidFiscalCode(string cf)
        {
            return !string.IsNullOrWhiteSpace(cf) &&
                   System.Text.RegularExpressions.Regex.IsMatch(cf, @"^[A-Z]{6}[0-9]{2}[A-Z][0-9]{2}[A-Z][0-9]{3}[A-Z]$");
        }


        private void SaveRequest(string requestId, GenericFileImport item)
        {
            requests[requestId] = item;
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
                    OriginalData = $"Nome:{row.FirstName}, Cognome:{row.LastName}, CF:{row.FiscalCode}, Matricola:{row.IdentCode}, Unità:{row.OperUnitCode}"
                });
            }

            logBll.LogAcsFileImportDetailAddBulk(detailList);
        }


        private LogAcsFileImport CreateLogImport(GenericFileImport item)
        {
            return new LogAcsFileImport
            {
                Microservice = "AccessControl",
                ImportType = "User",
                EntityTargeted = "AcsUser",
                LevelLog = LevelLog.INFO,
                Logger = "AcsUserImport",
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
                ImportType = "User",
                EntityTargeted = "AcsUser",
                LevelLog = LevelLog.ERROR,
                Logger = "AcsUserImport",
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

        private class ImportRow
        {
            public string RoleName { get; set; }
            public string LastName { get; set; }
            public string FirstName { get; set; }
            public string CompanyName { get; set; }
            public string IdentCode { get; set; }
            public string FiscalCode { get; set; }
            public string Email { get; set; }
            public string Phone { get; set; }
            public string OperUnitCode { get; set; }        
            public string OperUnitDescr { get; set; }       
            public string UserTypeName { get; set; }
            public string GenderName { get; set; }

            public int? CompanyID { get; set; }
            public int? RoleID { get; set; }
            public int? UserTypeID { get; set; }
            public int? GenderID { get; set; }
            public int? TenantID { get; set; }

            // Oggetto utente trovato (in base a IdentCode o FiscalCode)
            public AcsUser ExistingUser { get; set; }

            public string Error { get; set; }
            public bool IsValid => string.IsNullOrWhiteSpace(Error);
        }

    }
}
