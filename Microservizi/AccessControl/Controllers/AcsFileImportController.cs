using ClosedXML.Excel;
using Landscape.DB.BLL;
using Landscape.DB.DAL;
using Landscape.DB.DML;
using Landscape.LogController;
using System;
using System.Collections.Generic;
using System.Data.Entity.Core.Common.CommandTrees.ExpressionBuilder;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading;
using System.Web.Http;

namespace Landscape.AccessControl.Controllers
{
    [RoutePrefix("AcsFileImport")]
    public class AcsFileImportController : ApiController
    {
        AcsUser user;
        AcsUser currentUser;
        AcsBadge badge;
        List<Tenant> tenants;
        List<Tenant> userTenants;
        List<AcsRole> roles;
        List<AcsUser> users;
        List<AcsBadge> badges;
        AcsUserBadge userBadge;
        List<AcsUserBadge> userBadgeAssigned;
        List<AcsBadgeType> types;
        List<AcsCompany> companies;
        List<AcsCategory> categories;
        List<AcsUserBadge> userBadges;
        List<AcsBadgeClassification> classes;
        static Dictionary<string, AcsFile> requests = new Dictionary<string, AcsFile>();

        static int MAX_ROWS = 5000;
        static int MAX_REQUEST_MINUTES = 30;
        static int TEMPORARY_KEY = 3;

        static void RemoveOldRequests()
        {
            try
            {
                // elimino tutte le richieste vecchie di n. minuti
                requests = requests.Where(entry => entry.Value.RequestDate > DateTime.Now.AddMinutes(-MAX_REQUEST_MINUTES))
                                    .ToDictionary(entry => entry.Key, entry => entry.Value);
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR AcsFileImport.RemoveOldRequests: " + e.Message, "RemoveOldRequests", "AcsFileImport", "Landscape.AccessControl", e);
            }
        }

        static int GetLastColumnNumber(IXLWorksheet worksheet)
        {
            int lastColumnNumber = 0;

            IXLRow firstRow = worksheet.FirstRowUsed();

            if (firstRow != null)
            {
                IXLCell lastCell = firstRow.LastCellUsed();
                if (lastCell != null)
                {
                    lastColumnNumber = lastCell.Address.ColumnNumber;
                }
            }

            return lastColumnNumber;
        }

        static string DEC2HEX(int decValue, int places)
        {
            string hexValue = decValue.ToString("X"); // Converte in esadecimale

            // Aggiunge zeri iniziali fino a raggiungere la lunghezza desiderata specificata da places
            while (hexValue.Length < places)
                hexValue = "0" + hexValue;

            return hexValue;
        }

        void LoadData(int userID)
        {
            AcsRole_BLL role_BLL;
            AcsUser_BLL user_BLL;
            AcsBadge_BLL badge_BLL;
            AcsCompany_BLL company_bll;
            AcsCategory_BLL category_bll;
            AcsBadgeType_BLL badgeType_BLL;
            AcsUserBadge_BLL userBadge_BLL;
            AcsBadgeClassification_BLL class_bll;
            Tenant_BLL tenant_BLL;

            role_BLL = new AcsRole_BLL();
            roles = role_BLL.AcsRoleGet(0, null, null, 0, 0);
            role_BLL.CloseConnection();

            badgeType_BLL = new AcsBadgeType_BLL();
            types = badgeType_BLL.AcsBadgeTypeGet(0, null, 0, 0);
            badgeType_BLL.CloseConnection();

            company_bll = new AcsCompany_BLL();
            companies = company_bll.AcsCompanyGet(0, null, null, 0, 0);
            company_bll.CloseConnection();

            class_bll = new AcsBadgeClassification_BLL();
            classes = class_bll.AcsBadgeClassificationGet(0, 0, null, 0, 0);
            class_bll.CloseConnection();

            badge_BLL = new AcsBadge_BLL();
            badges = badge_BLL.AcsBadgeGet(0, 0, 0, null, null, null, 0, null, 0, 0, 0);
            badge_BLL.CloseConnection();

            category_bll = new AcsCategory_BLL();
            categories = category_bll.AcsCategoryGet(0, 0, 0, null, null, null, null, 0, 0);
            category_bll.CloseConnection();

            userBadge_BLL = new AcsUserBadge_BLL();
            userBadges = userBadge_BLL.AcsUserBadgeGet(0, 0, 0, null, null, null, null, 0, 0);
            userBadge_BLL.CloseConnection();

            user_BLL = new AcsUser_BLL();
            users = user_BLL.AcsUserGet(0, null, null, null, null, null, null, null, null, null, null, null, null, null, 0, 0, 0, 0);
            user_BLL.CloseConnection();

            tenant_BLL = new Tenant_BLL();
            tenants = tenant_BLL.TenantGet(0, 0, null, 0, 0);
            userTenants = tenant_BLL.TenantGet(userID, 0, null, 0, 0);
            tenant_BLL.CloseConnection();
        }

        bool ImportRows(List<AcsFileRow> rows)
        {
            bool result = true;
            int ret, acsUserID, acsBadgeID;

            SqlTransaction tran = null;
            AcsUser_BLL user_BLL = null;
            AcsBadge_BLL badge_BLL = null;
            AcsUserBadge_BLL userBadge_BLL = null;
            AcsBadgeCategory_BLL badgeCategory_BLL = null;
            List<AcsBadgeCategory> categories;
            List<AcsUser> usersWithSameFiscalCode;

            try
            {
                user_BLL = new AcsUser_BLL();
                badge_BLL = new AcsBadge_BLL();
                userBadge_BLL = new AcsUserBadge_BLL();
                badgeCategory_BLL = new AcsBadgeCategory_BLL();

                tran = user_BLL.BeginTran();
                badge_BLL.SetTran(tran);
                userBadge_BLL.SetTran(tran);
                badgeCategory_BLL.SetTran(tran);

                foreach (AcsFileRow row in rows)
                {
                    if (row.User == null || row.Badge == null)
                        throw new Exception("Riga con dati mancanti");

                    if (row.Action == AcsFileRowAction.None)
                    {
                        throw new Exception("Riga con azione mancante");
                    }
                    else if (row.Action == AcsFileRowAction.DeleteKey)
                    {
                        ret = badge_BLL.AcsBadgeDel(row.Badge.AcsBadgeTenantID, row.Badge.AcsBadgeID);

                        if (ret < 1)
                        {
                            result = false;
                            break;
                        }
                    }
                    else if (row.Action == AcsFileRowAction.AddKey)
                    {
                        // inserisco il badge
                        acsBadgeID = badge_BLL.AcsBadgeUpd(row.Badge.AcsBadgeTenantID, row.Badge);

                        if (acsBadgeID < 1)
                        {
                            result = false;
                            break;
                        }
                    }
                    else if (row.Action == AcsFileRowAction.ReplaceCategory)
                    {

                        // ottengo le categorie associate al badge attualmente assegnato all'utente 
                        categories = badgeCategory_BLL.AcsBadgeCategoryGet(row.Badge.AcsBadgeTenantID, 0, row.UserBadgeAssigned.AcsBadgeID, 0, 0, 0);

                        // elimino  le categorie associate al badge attualmente assegnato all'utente 
                        foreach (AcsBadgeCategory category in categories)
                        {
                            ret = badgeCategory_BLL.AcsBadgeCategoryDel(row.Badge.AcsBadgeTenantID, category.AcsBadgeCategoryID);

                            if (ret < 1)
                            {
                                result = false;
                                break;
                            }
                        }

                        // assegno le categorie richieste al badge attualmente assegnato all'utente 
                        foreach (var categoryID in row.BadgeCategoryIds)
                        {
                            ret = badgeCategory_BLL.AcsBadgeCategoryUpd(row.Badge.AcsBadgeTenantID,
                                                                        new AcsBadgeCategory()
                                                                        {
                                                                            AcsBadgeID = row.UserBadgeAssigned.AcsBadgeID,
                                                                            AcsCategoryID = categoryID
                                                                        });

                            if (ret < 1)
                            {
                                result = false;
                                break;
                            }
                        }

                    }
                    else if (row.Action == AcsFileRowAction.ReplaceKey)
                    {
                        if (row.UserBadge?.AcsUserID == row.User.AcsUserID)
                        {
                            // badge già assegnato alla persona richiesta: salto la riga
                            continue;
                        }
                        else // badge assegnato ad un altra persona
                        {
                            // ottengo le categorie associate al badge attualmente assegnato all'utente 
                            categories = badgeCategory_BLL.AcsBadgeCategoryGet(row.Badge.AcsBadgeTenantID, 0, row.UserBadgeAssigned.AcsBadgeID, 0, 0, 0);

                            // elimino  le categorie associate al badge attualmente assegnato all'utente 
                            foreach (AcsBadgeCategory category in categories)
                            {
                                ret = badgeCategory_BLL.AcsBadgeCategoryDel(row.Badge.AcsBadgeTenantID, category.AcsBadgeCategoryID);

                                if (ret < 1)
                                {
                                    result = false;
                                    break;
                                }
                            }

                            // ottengo le categorie associate al badge da assegnare 
                            var currCategories = badgeCategory_BLL.AcsBadgeCategoryGet(row.Badge.AcsBadgeTenantID, 0, row.Badge.AcsBadgeID, 0, 0, 0);

                            // elimino  le categorie associate al badge da assegnare
                            foreach (AcsBadgeCategory category in currCategories)
                            {
                                ret = badgeCategory_BLL.AcsBadgeCategoryDel(row.Badge.AcsBadgeTenantID, category.AcsBadgeCategoryID);

                                if (ret < 1)
                                {
                                    result = false;
                                    break;
                                }
                            }

                            // disassocio il badge attualmente assegnato
                            ret = userBadge_BLL.AcsUserBadgeDel(row.UserBadgeAssigned.AcsUserBadgeID);

                            if (ret < 1)
                            {
                                result = false;
                                break;
                            }

                            if (row.UserBadge?.AcsUserBadgeID > 0)
                            {
                                // disassocio il nuovo badge nel caso sia assegnato ad altri
                                ret = userBadge_BLL.AcsUserBadgeDel(row.UserBadge.AcsUserBadgeID);

                                if (ret < 1)
                                {
                                    result = false;
                                    break;
                                }
                            }

                            // associo il badge richiesto
                            ret = userBadge_BLL.AcsUserBadgeUpd(row.Badge.AcsBadgeTenantID,
                                                                new AcsUserBadge()
                                                                {
                                                                    AcsUserID = row.User.AcsUserID,
                                                                    AcsBadgeID = row.Badge.AcsBadgeID,
                                                                    AcsUserBadgeActive = true
                                                                });
                            if (ret < 1)
                            {
                                result = false;
                                break;
                            }



                            // assegno le precedenti categorie al nuovo badge
                            foreach (var cat in categories)
                            {
                                ret = badgeCategory_BLL.AcsBadgeCategoryUpd(row.Badge.AcsBadgeTenantID,
                                                                            new AcsBadgeCategory()
                                                                            {
                                                                                AcsBadgeID = row.Badge.AcsBadgeID,
                                                                                AcsCategoryID = cat.AcsCategoryID
                                                                            });
                                if (ret < 1)
                                {
                                    result = false;
                                    break;
                                }
                            }

                            row.UserBadge = null;
                        }
                    }
                    else if (row.Action == AcsFileRowAction.UpdateUserKey)
                    {
                        // l'utente non ha un AcsUserID, quindi o è da inserire, o è stato già inserito in questo ciclo, quindi lo recupero dal codice fiscale
                        if (row.User.AcsUserID == 0 && row.User.AcsUserFiscalCode != null && row.User.AcsUserFiscalCode.Length > 0)
                        {
                            usersWithSameFiscalCode = user_BLL.AcsUserGet(0, null, null, null, null, row.User.AcsUserFiscalCode, null, null, null, null, null, null, null, null, 0, 0, 0, 0);

                            if (usersWithSameFiscalCode.Count == 1)
                            {
                                row.User.AcsUserID = usersWithSameFiscalCode[0].AcsUserID;
                            }
                            else if (usersWithSameFiscalCode.Count > 1)
                            {
                                throw new Exception($"Nel database esistono più utenti con il codice fiscale \"{row.User.AcsUserFiscalCode}\"");
                            }
                        }

                        // inserisco / aggiorno l'utente
                        acsUserID = user_BLL.AcsUserDataUpd(row.User.AcsUserTenantID, row.User);

                        if (acsUserID < 1)
                        {
                            result = false;
                            break;
                        }

                        // inserisco / aggiorno il badge
                        acsBadgeID = badge_BLL.AcsBadgeUpd(row.Badge.AcsBadgeTenantID, row.Badge);

                        if (acsBadgeID < 1)
                        {
                            result = false;
                            break;
                        }

                        // il badge è assegnato ad un altra persona, lo disassegno 
                        if (row.UserBadge != null && row.UserBadge?.AcsUserID != acsUserID)
                        {
                            ret = userBadge_BLL.AcsUserBadgeDel(row.UserBadge.AcsUserBadgeID);

                            if (ret < 1)
                            {
                                result = false;
                                break;
                            }

                            row.UserBadge = null;
                        }

                        // il badge non è assegnato
                        if (row.UserBadge == null)
                        {
                            // aggiungo l'associazione utente-badge
                            ret = userBadge_BLL.AcsUserBadgeUpd(row.Badge.AcsBadgeTenantID,
                                                                new AcsUserBadge()
                                                                {
                                                                    AcsUserID = acsUserID,
                                                                    AcsBadgeID = acsBadgeID,
                                                                    AcsUserBadgeActive = true
                                                                });
                            if (ret < 1)
                            {
                                result = false;
                                break;
                            }
                        }

                        categories = badgeCategory_BLL.AcsBadgeCategoryGet(row.Badge.AcsBadgeTenantID, 0, acsBadgeID, 0, 0, 0);

                        // elimino eventuali categorie già assegnate al badge
                        foreach (AcsBadgeCategory category in categories)
                        {
                            ret = badgeCategory_BLL.AcsBadgeCategoryDel(row.Badge.AcsBadgeTenantID, category.AcsBadgeCategoryID);

                            if (ret < 1)
                            {
                                result = false;
                                break;
                            }
                        }

                        // assegno le categorie al badge
                        foreach (var categoryID in row.BadgeCategoryIds)
                        {
                            ret = badgeCategory_BLL.AcsBadgeCategoryUpd(row.Badge.AcsBadgeTenantID,
                                                                        new AcsBadgeCategory()
                                                                        {
                                                                            AcsBadgeID = acsBadgeID,
                                                                            AcsCategoryID = categoryID
                                                                        });

                            if (ret < 1)
                            {
                                result = false;
                                break;
                            }
                        }
                    }
                    
                }
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL AcsFileImport.ImportRows: " + e.Message, "ImportRows", "AcsFileImport", "Landscape.AccessControl", e);
                result = false;
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR AcsFileImport.ImportRows: " + e.Message, "ImportRows", "AcsFileImport", "Landscape.AccessControl", e);
                result = false;
            }
            finally
            {
                try
                {
                    if (tran != null)
                    {
                        if (result)
                            tran.Commit();
                        else
                            tran.Rollback();
                    }
                   
                    if (user_BLL != null)
                        user_BLL.CloseConnection();

                    if (badge_BLL != null)
                        badge_BLL.CloseConnection();

                    if (userBadge_BLL != null)
                        userBadge_BLL.CloseConnection();

                    if (badgeCategory_BLL != null)
                        badgeCategory_BLL.CloseConnection();
                }
                catch
                {
                }
            }

            Log.WriteInfo($"AcsFileImport.ImportRows() Completed.   Result = {result}   Rows = {rows.Count}", "ImportRows", "AcsFileImport", "Landscape.AccessControl");
            return result;
        }

        int ParseExcel(byte[] fileData, out byte[] updatedFileData, out List<AcsFileRow> rows)
        {
            Match match;
            AcsFileRow row;
            int headerRow = 2;
            int decValue, places;
            string value, colName;
            bool emptyRow, duplicatedCode, cfWithMultipleUsers;
            IXLCell cellHeader, cellValue, cell;
            List<string> names = new List<string>();
            List<string> fileColumnsNames = new List<string>();
            List<string> expectedColumnNames = AcsFileRow.ColumnsHeader();
            int lastRowNumber, lastColumnNumber, resultColumnNumber = -1, errorColumnNumber = -1;

            string resultColumnName = "Esito";
            string errorColumnName  = "Errore";
            string msgDuplicateNic  = "Il Nic è presente più volte nel file.";
            string msgDuplicateUid = "L'UID è presente più volte nel file.";

            updatedFileData = null;
            rows = new List<AcsFileRow>();
            
            try
            {
                using (MemoryStream excelStream = new MemoryStream(fileData))
                {
                    using (XLWorkbook workbook = new XLWorkbook(excelStream))
                    {
                        IXLWorksheet worksheet = workbook.Worksheet(1);
                        lastRowNumber = worksheet.LastRowUsed().RowNumber();
                        lastColumnNumber = GetLastColumnNumber(worksheet);

                        if (lastRowNumber > MAX_ROWS)
                            return -3;

                        for (int y = headerRow + 1; y <= lastRowNumber; y++)
                        {
                            emptyRow = true;
                            row = new AcsFileRow(y, tenants, userTenants, types, classes, categories, companies, roles);

                            // popolo l'oggetto row con tutte le colonne della riga
                            for (int x = 1; x <= lastColumnNumber; x++)
                            {
                                cellHeader = worksheet.Cell(headerRow, x);
                                cellValue = worksheet.Cell(y, x);

                                if (cellHeader.DataType == XLDataType.Blank)
                                    continue; // salto la colonna perché vuota

                                colName = cellHeader.Value.ToString().ToLower();

                                // se già presenti nel file, memorizzo la posizione delle colonne del risultato ed errore
                                if (resultColumnNumber == -1 && colName.ToLower() == resultColumnName.ToLower())
                                    resultColumnNumber = x;
                                else if (errorColumnNumber == -1 && colName.ToLower() == errorColumnName.ToLower())
                                    errorColumnNumber = x;

                                // salto la colonna perché non è tra quelle del template
                                if (!expectedColumnNames.Contains(colName))
                                    continue;

                                if (cellValue.DataType != XLDataType.Blank && !cellValue.HasFormula)
                                    emptyRow = false;

                                // ClosedXML non supporta la formula DEC2HEX che si usa per convertire
                                // da decimale a esadecimale, quindi se presente devo calcolare io il risultato
                                if (cellValue.HasFormula && cellValue.FormulaA1.Contains("DEC2HEX"))
                                {
                                    match = Regex.Match(cellValue.FormulaA1, @"\(([^,]+)(?:\s*,\s*(.+))?\)");

                                    if (!match.Success)
                                    {
                                        throw new Exception($"Formula DEC2HEX parameters mismatch ({cellValue.FormulaA1})");
                                    }

                                    if (worksheet.Cell(match.Groups[1].Value).DataType != XLDataType.Blank)
                                    {
                                        decValue = int.Parse(worksheet.Cell(match.Groups[1].Value).Value.ToString());
                                        places = string.IsNullOrEmpty(match.Groups[2].Value) ? 0 : int.Parse(match.Groups[2].Value); // parametro facoltativo
                                        value = DEC2HEX(decValue, places);
                                    }
                                    else // la formula ha come parametro una cella non valorizzata
                                    {
                                        value = "";
                                    }
                                }
                                else
                                {
                                    value = cellValue?.Value.ToString();
                                }
                                
                                row.SetValue(colName, value);
                                fileColumnsNames.Add(colName.ToLower());
                            }

                            // non sono presenti tutte le colonne richieste
                            if (!expectedColumnNames.All(e => fileColumnsNames.Contains(e)))
                                return -2;

                            if (emptyRow) // nessuna colonna tra quelle aspettate è valorizzata, quindi la riga è vuota
                                continue; // ignoro questa riga

                            if (row.IsOk) // se ho tutti i dati richiesti e non ci sono errori, verifico incongruenze con utente e chiave
                            {
                                badge = badges.FirstOrDefault(_ => _.AcsBadgeSN.ToUpper() == row.Badge?.AcsBadgeSN?.ToUpper());
                                user = users.FirstOrDefault(_ => _.AcsUserFiscalCode.ToUpper() == row.User.AcsUserFiscalCode?.ToUpper());
                                userBadge = badge != null ? userBadges.FirstOrDefault(_ => _.AcsBadgeID == badge.AcsBadgeID) : null;
                                userBadgeAssigned = userBadges.Where(_ => _.AcsUserID == user?.AcsUserID).ToList();
                                currentUser = userBadge != null ? users.FirstOrDefault(_ => _.AcsUserID == userBadge.AcsUserID) : null;
                                duplicatedCode = badges.Count(_ => _.AcsBadgeSN.ToUpper() != row.Badge.AcsBadgeSN?.ToUpper() && _.AcsBadgeCode == row.Badge.AcsBadgeCode) > 0;
                                cfWithMultipleUsers = rows.Any(_ => _.User != null && _.User.AcsUserFiscalCode == row.User.AcsUserFiscalCode &&
                                                      (row.User.AcsUserName != _.User.AcsUserName || row.User.AcsUserLastName != _.User.AcsUserLastName));

                                row.User.AcsUserID = user != null ? user.AcsUserID : 0;
                                row.Badge.AcsBadgeID = badge != null ? badge.AcsBadgeID : 0;
                                row.UserBadge = userBadge;
                                row.UserBadgeAssigned = userBadgeAssigned.Count == 1 ? userBadgeAssigned[0] : null;

                                if (row.User.AcsUserID > 0 && user.AcsUserTenantID != row.User.AcsUserTenantID)
                                {
                                    row.ErrorMessage = $"Questa persona non appartiene al tenant indicato.";
                                }
                                else if (row.Badge.AcsBadgeID > 0 && badge.AcsBadgeTenantID != row.Badge.AcsBadgeTenantID)
                                {
                                    row.ErrorMessage = $"Questo badge non appartiene al tenant indicato.";
                                }
                                else if (cfWithMultipleUsers)
                                {
                                    row.ErrorMessage = $"Questo codice fiscale è assegnato a più persone nello stesso file.";
                                }
                                else // nessun problema generico
                                {
                                    if (row.Action == AcsFileRowAction.UpdateUserKey)
                                    {
                                        /* if (user != null && userBadge != null)
                                         {
                                             if (userBadge.AcsUserID == user.AcsUserID)
                                                 row.ErrorMessage = $"La chiave con Nic \"{row.Badge.AcsBadgeSN}\" è già assegnata alla persona richiesta.";
                                             else if (userBadge.AcsUserID != user.AcsUserID)
                                             {
                                                 if (currentUser != null && badge.AcsBadgeClassificationID == TEMPORARY_KEY && String.IsNullOrEmpty(currentUser.AcsUserFiscalCode))
                                                     row.ErrorMessage = $"E' già presente una chiave provvisoria con NIC \"{row.Badge.AcsBadgeSN}\" assegnata alla persona \"{currentUser.AcsUserName} {currentUser.AcsUserLastName}\", per sostituire entrambe indicare l'azione \"Sostituisci\".";
                                                 else
                                                     row.ErrorMessage = $"La chiave con Nic \"{row.Badge.AcsBadgeSN}\" è già assegnata ad un'atra persona.";
                                             }
                                         }
                                         else
                                         {
                                             if (userBadge != null)
                                                 row.ErrorMessage = $"La chiave con Nic \"{row.Badge.AcsBadgeSN}\" è già assegnata ad un'atra persona.";
                                         }*/

                                        if (duplicatedCode)
                                            row.ErrorMessage = $"Il codice \"{row.Badge.AcsBadgeCode}\" è già assegnato ad un'altra chiave.";
                                    }
                                    else if (row.Action == AcsFileRowAction.DeleteKey)
                                    {
                                        if (badge == null)
                                            row.ErrorMessage = $"Il Nic \"{row.Badge.AcsBadgeSN}\" non è associato a nessuna chiave conosciuta.";
                                        else if (user == null)
                                            row.ErrorMessage = $"Il codice fiscale \"{row.User.AcsUserFiscalCode}\" non è associato a nessuna persona conosciuta.";
                                        else if (userBadge == null)
                                            row.ErrorMessage = $"La chiave con Nic \"{row.Badge.AcsBadgeSN}\" non è assegnata a nessuna persona.";
                                        else if (userBadge.AcsUserID != user.AcsUserID)
                                            row.ErrorMessage = $"La chiave con Nic \"{row.Badge.AcsBadgeSN}\" non è assegnata alla persona con Codice fiscale \"{row.User.AcsUserFiscalCode}\".";
                                    }
                                    else if (row.Action == AcsFileRowAction.AddKey)
                                    {
                                        if (badge != null)
                                            row.ErrorMessage = $"Il Nic \"{row.Badge.AcsBadgeSN}\" è già assegnato ad una chiave.";
                                        else if (duplicatedCode)
                                            row.ErrorMessage = $"Il codice \"{row.Badge.AcsBadgeCode}\" è già assegnato ad un'altra chiave.";
                                    }
                                    else if (row.Action == AcsFileRowAction.ReplaceKey)
                                    {
                                        if (badge == null)
                                            row.ErrorMessage = $"Il Nic \"{row.Badge.AcsBadgeSN}\" non è associato a nessuna chiave conosciuta.";
                                        else if (user == null)
                                            row.ErrorMessage = $"Il codice fiscale \"{row.User.AcsUserFiscalCode}\" non è associato a nessuna persona conosciuta.";
                                        else if (userBadgeAssigned.Count == 0)
                                            row.ErrorMessage = $"La persona a cui sostituire la chiave non ha nessuna chiave assegnata.";
                                        else if (userBadgeAssigned.Count > 1)
                                            row.ErrorMessage = $"La persona a cui sostituire la chiave, ha più di una chiave assegnata.";
                                    }
                                    else if (row.Action == AcsFileRowAction.ReplaceCategory)
                                    {
                                        if (user == null)
                                            row.ErrorMessage = $"Il codice fiscale \"{row.User.AcsUserFiscalCode}\" non è associato a nessuna persona conosciuta.";
                                        else if (userBadgeAssigned.Count == 0)
                                            row.ErrorMessage = $"La persona a cui modificare le categorie non ha nessuna chiave assegnata.";
                                        else if (userBadgeAssigned.Count > 1)
                                            row.ErrorMessage = $"La persona a cui modificare le categorie ha più di una chiave assegnata.";
                                    }
                                    //else // ReplaceKey
                                    //{
                                    //    if (badge == null)
                                    //        row.ErrorMessage = $"Il Nic \"{row.Badge.AcsBadgeSN}\" non è associato a nessuna chiave conosciuta. Verificarne la correttezza o se si tratta di una nuova chiave utilizzare l'azione \"Aggiungi\".";
                                    //    else if (userBadge == null)
                                    //        row.ErrorMessage = $"La chiave con Nic \"{row.Badge.AcsBadgeSN}\" non è assegnata a nessuna persona.";
                                    //    else if (duplicatedCode)
                                    //        row.ErrorMessage = $"Il codice \"{row.Badge.AcsBadgeCode}\" è già assegnato ad un'altra chiave.";
                                    //    else if (currentUser == null || badge.AcsBadgeClassificationID != TEMPORARY_KEY || !String.IsNullOrEmpty(currentUser.AcsUserFiscalCode))
                                    //        row.ErrorMessage = "L'azione di sostituzione è consentita solo se la chiave con il NIC indicato è provvisoria e già assegnata ad una persona fittizia.";
                                    //    else if (row.Badge.AcsBadgeClassificationID == TEMPORARY_KEY)
                                    //        row.ErrorMessage = "La sostituzione richiede una classificazione non provvisoria.";
                                    //    else if (user != null)
                                    //        row.ErrorMessage = $"Il codice fiscale \"{row.User.AcsUserFiscalCode}\" è già assegnato ad un'altra persona.";
                                    //    else
                                    //    {
                                    //        // è tutto corretto, quindi i dati anagrafici vanno aggiornati alla persona fittizia a cui è assegnato il badge provvisorio
                                    //        row.User.AcsUserID = currentUser.AcsUserID;
                                    //    }
                                    //}
                                }
                            }

                            rows.Add(row);
                        }

                        resultColumnNumber = resultColumnNumber == -1 ? lastColumnNumber + 1 : resultColumnNumber;
                        errorColumnNumber  = errorColumnNumber == -1  ? lastColumnNumber + 2 : errorColumnNumber;

                        foreach (var obj in rows)
                        {
                            if (obj.Action != AcsFileRowAction.DeleteKey &&
                                rows.Any(_ => _.Action != AcsFileRowAction.DeleteKey && _.Badge?.AcsBadgeSN == obj.Badge?.AcsBadgeSN &&
                                _.CellRow != obj.CellRow))
                            {
                                // non devono esserci righe di aggiunta o aggiornamento badge con lo stesso Nic
                                obj.ErrorMessage = obj.ErrorMessage != "" ? $"{obj.ErrorMessage} Inoltre {msgDuplicateNic}" : msgDuplicateNic;
                            }

                            if (obj.Action != AcsFileRowAction.DeleteKey &&
                               rows.Any(_ => _.Action != AcsFileRowAction.DeleteKey && _.Badge?.AcsBadgeCode == obj.Badge?.AcsBadgeCode &&
                               _.CellRow != obj.CellRow))
                            {
                                // non devono esserci righe di aggiunta o aggiornamento badge con lo stesso codice
                                obj.ErrorMessage = obj.ErrorMessage != "" ? $"{obj.ErrorMessage} Inoltre {msgDuplicateUid}" : msgDuplicateUid;
                            }
                        }

                        using (MemoryStream updatedExcelStream = new MemoryStream())
                        {
                            workbook.SaveAs(updatedExcelStream);
                            updatedFileData = updatedExcelStream.ToArray();
                        }
                    }
                }
            }
            catch (Exception e)
            {
                Log.WriteError("AcsFileImport.ParseExcel: " + e.Message, "ParseExcel", "AcsFileImport", "Landscape.AccessControl", e);
                return -1;
            }

            return 0;
        }

        bool ParseFile(int userID, ref AcsFile item, out List<AcsFileRow> rows)
        {
            int fileError;
            byte[] updatedFileData;
            rows = new List<AcsFileRow>();
            bool result = false;

            try
            {
                item.FileName = item.FileName.Replace(".xlsx", $" PROC {DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss")}.xlsx");
                LoadData(userID);
                fileError = ParseExcel(item.Data, out updatedFileData, out rows);

                if (fileError == -1)
                {
                    item.ErrorMessage = "Impossibile aprire il file Excel.";
                }
                else if (fileError == -2)
                {
                    item.ErrorMessage = "File non conforme al formato richiesto. Basarsi sul modello Excel scaricato.";
                }
                else if (fileError == -3)
                {
                    item.ErrorMessage = $"Il file supera il numero massimo di righe consentite ({MAX_ROWS}).";
                }
                else if (fileError == 0) // file corretto
                {
                    item.RowsToImport = rows.Count(_ => _.IsOk);
                    item.RowsWithErrors = rows.Count(_ => !_.IsOk);
                    item.RowsErrors = rows.Where(_ => _.ErrorMessage.Length > 0).Select(_ => new AcsFileRowError(_.CellRow, _.ErrorMessage)).ToArray();

                    item.ErrorMessage = "";
                    result = true;
                }
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL AcsFileImport.ParseFile: " + e.Message, "ParseFile", "AcsFileImport", "Landscape.AccessControl", e);
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR AcsFileImport.ParseFile: " + e.Message, "ParseFile", "AcsFileImport", "Landscape.AccessControl", e);
            }

            item.Status = AcsFileStatus.PARSED;
            Log.WriteInfo($"AcsFileImport.ParseFile() Completed. Result = {result}   UserID = {userID}   RequestID = {item.RequestID}   FileName = {item.FileName}   Total rows = {item.RowsToImport}   Errors = {item.RowsWithErrors}", "ParseFile", "AcsFileImport", "Landscape.AccessControl");

            return result;
        }

        void ProcessFile(int userID, ref AcsFile item)
        {
            try
            {
                List<AcsFileRow> rows;

                item.Status = AcsFileStatus.PROCESSING;

                // processo solo se il parse è andato bene
                if (ParseFile(userID, ref item, out rows) && item.RowsToImport > 0 && item.RowsWithErrors == 0)
                {
                    if (!ImportRows(rows))
                        item.RowsWithErrors = 1; // se fallisce l'import segnalo l'errore al client
                }
                else
                {
                    item.RowsWithErrors = 1; // se fallisce il parse segnalo l'errore al client
                }

                item.Status = AcsFileStatus.PROCESSED;
            }
            catch (SqlException e)
            {
               Log.WriteError("ERROR SQL AcsFileImport.ProcessFile: " + e.Message, "ProcessFile", "AcsFileImport", "Landscape.AccessControl", e);
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR AcsFileImport.ProcessFile: " + e.Message, "ProcessFile", "AcsFileImport", "Landscape.AccessControl", e);
            }
        }

        [HttpGet, Route("GetResponse/{RequestID}")]
        public HttpResponseMessage GetResponse(string RequestID)
        {
            AcsFile result = null;

            if (requests.ContainsKey(RequestID))
            {
                result = new AcsFile(requests[RequestID]);

                // evito di restituire al client il file che mi ha inviato
                result.Data = null;
            }
            else
                result = new AcsFile() { ErrorMessage = "Richiesta non trovata." };

            return Request.CreateResponse(HttpStatusCode.OK, result);
        }

        [HttpGet, Route("ProcessFile/{RequestID}/{UserID}")]
        public HttpResponseMessage ProcessFile(string RequestID, int UserID)
        {
            AcsFile result = null;

            if (requests.ContainsKey(RequestID))
            {
                result = requests[RequestID];

                if (result.Status == AcsFileStatus.PARSED)
                {
                    new Thread(() => {
                        ProcessFile(UserID, ref result);
                    }).Start();
                }
            }
            else
                result = new AcsFile() { ErrorMessage = "Richiesta non trovata." };

            return Request.CreateResponse(HttpStatusCode.OK, result);
        }

        [HttpPost, Route("ImportFile")]
        public HttpResponseMessage ImportFile(AcsFile Item)
        {
            try
            {
                List<AcsFileRow> rows;
                AcsFile result = new AcsFile();
                Item.RequestDate = DateTime.Now;

                if (Item.RequestID == null || Item.RequestID.Length < 8)
                {
                    result.ErrorMessage = "RequestID non fornito.";
                    return Request.CreateResponse(HttpStatusCode.OK, result);
                }

                requests.Add(Item.RequestID, Item);

                new Thread(() => {
                    ParseFile(Item.UserID, ref Item, out rows);
                    RemoveOldRequests();
                }).Start();

                Log.WriteInfo($"AcsFileImport.ImportFile() Parsing started.   UserID = {Item.UserID}   RequestID = {Item.RequestID}   FileName = {Item.FileName}", "ImportFile", "AcsFileImport", "Landscape.AccessControl");

                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL AcsFileImport.ImportFile: " + e.Message, "ImportFile", "AcsFileImport", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR AcsFileImport.ImportFile: " + e.Message, "ImportFile", "AcsFileImport", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }
    }
}
