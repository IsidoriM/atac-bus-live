using Landscape.DB.Utility;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Landscape.DB.DML
{
    public enum AcsFileRowAction
    {
        UpdateUserKey,
        ReplaceCategory,
        AddKey,
        DeleteKey,
        ReplaceKey,
        None
    }

    public enum AcsFileColumns
    {
        [Description("tenant chiave")]
        BADGE_TENANT,
        [Description("nic")]
        NICK,
        [Description("codice esadecimale (uid)")]
        CODE,
        [Description("pin")]
        PIN,
        [Description("azione")]
        KEY_ACTION,
        [Description("tipo")]
        TYPE,
        [Description("classificazione")]
        CLASS,
        [Description("categorie (separate da virgola)")]
        CATEGORY,
        [Description("azienda")]
        COMPANY,
        [Description("ruolo")]
        ROLE,
        [Description("tenant persona")]
        USER_TENANT,
        [Description("nome")]
        NAME,
        [Description("cognome")]
        LAST_NAME,
        [Description("codice fiscale")]
        FISCAL_CODE,
        [Description("tipo documento")]
        DOC_TYPE,
        [Description("n. documento")]
        DOC_NUMBER,
        [Description("luogo di nascita")]
        BIRTH_PLACE,
        [Description("data di nascita")]
        BIRTH_DATE,
        [Description("telefono")]
        PHONE,
        [Description("email")]
        EMAIL,
        [Description("note")]
        NOTES,
        [Description("data inizio rapporto")]
        START_WORKING_DATE,
        [Description("data fine rapporto")]
        END_WORKING_DATE
    }

    public class AcsFileRow
    {
        public int CellRow;
        public AcsUser User;
        public AcsBadge Badge;
        public AcsUserBadge UserBadge, UserBadgeAssigned;
        public AcsFileRowAction Action;
        public List<int> BadgeCategoryIds;
        public string ErrorMessage;
        public bool IsOk { get { return ErrorMessage == ""; } }
        List<Tenant> Tenants, UserTenants;
        List<AcsBadgeType> BadgeTypes;
        List<AcsBadgeClassification> BadgeClasses;
        List<AcsCategory> Categories;
        List<AcsCompany> Companies;
        List<AcsRole> Roles;
        char categorySeparator = ',';
        string dateFormat = "dd/MM/yyyy";


        static string ColumnHeader(AcsFileColumns value)
        {
            return ((DescriptionAttribute)Attribute.
                    GetCustomAttribute(value.GetType().GetField(value.ToString()), typeof(DescriptionAttribute))).
                    Description;
        }

        public static List<string> ColumnsHeader()
        {
            List<string> names = new List<string>();

            foreach (AcsFileColumns value in Enum.GetValues(typeof(AcsFileColumns)))
            {
                names.Add(ColumnHeader(value));
            }

            return names;
        }
       
        public static string FormatName(string input)
        {
            var words = input.Split(new char[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);

            var transformedWords = words.Select(word =>
            {
                var firstChar = char.ToUpper(word[0]);
                var remainingChars = string.Join("", word.Skip(1));
                var transformedWord = $"{firstChar}{remainingChars.ToLower(CultureInfo.InvariantCulture)}";

                if (transformedWord.Contains("'"))
                {
                    //se l'apice è all'inizio o alla fine, non faccio lo split
                    if (transformedWord.Substring(0, 1) == "'" || transformedWord.Substring(transformedWord.Length - 1, 1) == "'")
                        return transformedWord;

                    var splitWords = transformedWord.Split('\'');
                    return string.Join("'", splitWords.Select(w => char.ToUpper(w[0]) + w.Substring(1)));
                }

                return transformedWord;
            });

            return string.Join(" ", transformedWords);
        }

        public AcsFileRow(  int cellRow,
                            List<Tenant> tenants, List<Tenant> userTenants,
                            List<AcsBadgeType> badgeTypes, List<AcsBadgeClassification> badgeClasses,
                            List<AcsCategory> categories, List<AcsCompany> companies, List<AcsRole> roles)
        {
            CellRow = cellRow;
            Tenants = tenants;
            UserTenants = userTenants;
            User = new AcsUser();
            Badge = new AcsBadge();
            BadgeCategoryIds = new List<int>();
            BadgeTypes = badgeTypes;
            BadgeClasses = badgeClasses;
            Categories = categories;
            Companies = companies;
            Roles = roles;
            ErrorMessage = "";
            Action = AcsFileRowAction.None;
        }

        bool CheckCF(string value)
        {
            return new Regex(@"^[A-Z]{6}\d{2}[A-Z]\d{2}[A-Z]\d{3}[A-Z]$").IsMatch(value);
        }

        bool CheckSpaces(string value)
        {
            return !value.Contains(" ");
        }

        //public static bool CheckUID(string input)
        //{
        //    //NOTA: questo formato è specifico per COMDATA
        //    return new Regex("^[0-9A-F]{8}$").IsMatch(input);
        //}

        public static bool CheckUID(string input)
        {
            return input.Length > 3;
        }

        public static bool CheckPin(string input)
        {
            //NOTA: questo formato è specifico per COMDATA
            return new Regex("^[0-9]{6}$").IsMatch(input);
        }

        public bool SetValue(string columnName, string value)
        {
            DateTime testDate;
            columnName = columnName.Trim().ToLower();
            value = value.Trim();

            if (columnName == ColumnHeader(AcsFileColumns.BADGE_TENANT))
            {
                Tenant tenant = Tenants.FirstOrDefault(_ => _.TenantName.ToLower() == value.ToLower());

                if (value.Length == 0)
                {
                    ErrorMessage = "Tenant chiave non valorizzato.";
                    return false;
                }
                else if (tenant == null)
                {
                    ErrorMessage = "Tenant chiave non valido.";
                    return false;
                }
                else
                {
                    Tenant userTenant = UserTenants.FirstOrDefault(_ => _.TenantID == tenant.TenantID);

                    if (userTenant == null)
                    {
                        ErrorMessage = "Non si è autorizzati a gestire il tenant della chiave.";
                        return false;
                    }
                }

                Badge.AcsBadgeTenantID = (int)tenant.TenantID;
            }
            else if (columnName == ColumnHeader(AcsFileColumns.NICK))
            {
                if (Action == AcsFileRowAction.ReplaceCategory)
                {
                    if (value.Length > 0)
                    {
                        ErrorMessage = "Nic non necessario.";
                        return false;
                    }

                    return true;
                }

                if (value.Length == 0)
                {
                    ErrorMessage = "Nic non valorizzato.";
                    return false;
                }
                else if (!CheckSpaces(value))
                {
                    ErrorMessage = "Formato nic non valido.";
                    return false;
                }

                Badge.AcsBadgeSN = value;
            }
            else if (columnName == ColumnHeader(AcsFileColumns.CODE))
            {
                if (Action == AcsFileRowAction.ReplaceKey || Action == AcsFileRowAction.ReplaceCategory)
                { 
                    if (value.Length > 0)
                    {
                        ErrorMessage = "Codice esadecimale (UID) non necessario.";
                        return false;
                    }

                    return true;
                }

                if (value.Length == 0)
                {
                    ErrorMessage = "Codice esadecimale (UID) non valorizzato.";
                    return false;
                }
                else if (!CheckUID(value))
                {
                    ErrorMessage = "Formato codice esadecimale (UID) non valido.";
                    return false;
                }

                Badge.AcsBadgeCode = value;
            }
            else if (columnName == ColumnHeader(AcsFileColumns.PIN))
            {
                if (value.Length > 0)
                {
                    if (!CheckPin(value))
                    {
                        ErrorMessage = "Formato PIN non valido.";
                        return false;
                    }

                    Badge.AcsBadgeCode2 = value;
                }
            }
            else if (columnName == ColumnHeader(AcsFileColumns.KEY_ACTION))
            {
                if (value.ToLower() == "aggiorna chiave-persona")
                    Action = AcsFileRowAction.UpdateUserKey;
                else if (value.ToLower() == "modifica categoria")
                    Action = AcsFileRowAction.ReplaceCategory;
                else if (value.ToLower() == "aggiungi chiave")
                    Action = AcsFileRowAction.AddKey;
                else if (value.ToLower() == "elimina chiave")
                    Action = AcsFileRowAction.DeleteKey;
                else if (value.ToLower() == "sostituisci chiave")
                    Action = AcsFileRowAction.ReplaceKey;
                else
                {
                    Action = AcsFileRowAction.None;
                    ErrorMessage = $"Azione chiave non valida. Valori possibili: Aggiungi, Sostituisci, Elimina.";
                    return false;
                }
            }
            else if (columnName == ColumnHeader(AcsFileColumns.TYPE))
            {
                if (Action == AcsFileRowAction.ReplaceKey || Action == AcsFileRowAction.ReplaceCategory)
                    return true;
                
                AcsBadgeType type = BadgeTypes.FirstOrDefault(_ => _.AcsBadgeTypeName.ToLower() == value.ToLower());

                if (type != null)
                    Badge.AcsBadgeTypeID = type.AcsBadgeTypeID;
                else
                {
                    ErrorMessage = $"Tipo di chiave non valido. Valori possibili: {string.Join(",", BadgeTypes.Select(_ => _.AcsBadgeTypeName))}";
                    return false;
                }
            }
            else if (columnName == ColumnHeader(AcsFileColumns.CLASS))
            {
                if (Action == AcsFileRowAction.ReplaceKey || Action == AcsFileRowAction.ReplaceCategory)
                    return true;

                AcsBadgeClassification badgeClass = BadgeClasses.FirstOrDefault(_ => _.AcsBadgeClassificationName.ToLower() == value.ToLower());

                if (badgeClass != null)
                    Badge.AcsBadgeClassificationID = badgeClass.AcsBadgeClassificationID;
                else
                {
                    ErrorMessage = $"Classificazione non valida. Valori possibili: {string.Join(",", BadgeClasses.Select(_ => _.AcsBadgeClassificationName))}";
                    return false;
                }
            }
            else if (columnName == ColumnHeader(AcsFileColumns.CATEGORY))
            {
                AcsCategory category;
                List<string> catNames = value.Split(categorySeparator).Select(_ => _.ToLower().Trim()).ToList();

                if (Action == AcsFileRowAction.ReplaceCategory)
                {
                    if (value == "")
                    {
                        ErrorMessage = "Se si vuole rimuovere ogni catergoria associata alla persona specificata, digitare il carattere \"*\" (asterisco) nella colonna delle Categorie. ";
                        return false;
                    }
                    else if (value == "*")
                    {
                        return true;
                    }
                }

                if (Action == AcsFileRowAction.UpdateUserKey)
                {
                    if (value == "")
                    {
                        ErrorMessage = "Se si vuole rimuovere ogni catergoria associata alla chiave specificata, digitare il carattere \"*\" (asterisco) nella colonna delle Categorie. ";
                        return false;
                    }
                    else if (value == "*")
                    {
                        return true;
                    }
                }

                foreach (string catName in catNames)
                {
                    category = Categories.FirstOrDefault(_ => _.AcsCategoryName.ToLower() == catName.ToLower());

                    if (catName.Length == 0)
                        continue; // la categoria non è obbligatoria

                    if (category != null)
                    {
                        BadgeCategoryIds.Add(category.AcsCategoryID);
                    }
                    else if (Action != AcsFileRowAction.DeleteKey) // in caso di eliminazione la categoria non è obbligatoria
                    {
                        ErrorMessage =  $"Categoria \"{catName}\" non valida. " +
                                        $"Accedere alla funzionalità Categorie per visualizzare quelle disponibili. ";
                        return false;
                    }
                }
            }
            else if (columnName == ColumnHeader(AcsFileColumns.COMPANY))
            {
                if (value != "")
                {
                    AcsCompany company = Companies.FirstOrDefault(_ => _.AcsCompanyName.ToLower() == value.ToLower());

                    if (company != null)
                        User.AcsUserCompanyID = company.AcsCompanyID;
                    else
                    {
                        ErrorMessage =  $"Azienda non valida. " +
                                        $"Accedere alla funzionalità \"Aziende\" per visualizzare quelle disponibili. ";
                        return false;
                    }
                }
            }
            else if (columnName == ColumnHeader(AcsFileColumns.ROLE))
            {
                if (value != "")
                {
                    AcsRole role = Roles.FirstOrDefault(_ => _.AcsRoleName.ToLower() == value.ToLower());

                    if (role != null)
                        User.AcsUserRoleID = role.AcsRoleID;
                    else
                    {
                        ErrorMessage =  $"Ruolo non valido. " +
                                        $"Accedere alla funzionalità \"Ruoli\" per visualizzare quelli disponibili. ";
                        return false;
                    }
                }
            }
            else if (columnName == ColumnHeader(AcsFileColumns.USER_TENANT))
            {
                Tenant tenant = Tenants.FirstOrDefault(_ => _.TenantName.ToLower() == value.ToLower());

                if (value.Length == 0)
                {
                    ErrorMessage = "Tenant persona non valorizzato.";
                    return false;
                }
                else if (tenant == null)
                {
                    ErrorMessage = "Tenant persona non valido.";
                    return false;
                }
                else
                {
                    Tenant userTenant = UserTenants.FirstOrDefault(_ => _.TenantID == tenant.TenantID);

                    if (userTenant == null)
                    {
                        ErrorMessage = "Non si è autorizzati a gestire il tenant della persona.";
                        return false;
                    }
                }

                User.AcsUserTenantID = (int)tenant.TenantID;
            }
            else if (columnName == ColumnHeader(AcsFileColumns.NAME))
            {
                if (Action == AcsFileRowAction.AddKey || Action == AcsFileRowAction.ReplaceKey || Action == AcsFileRowAction.ReplaceCategory)
                    return true;

                if (value.Length == 0)
                {
                    ErrorMessage = "Nome non valorizzato.";
                    return false;
                }

                User.AcsUserName = FormatName(value);
            }
            else if (columnName == ColumnHeader(AcsFileColumns.LAST_NAME))
            {
                if (Action == AcsFileRowAction.AddKey || Action == AcsFileRowAction.ReplaceKey || Action == AcsFileRowAction.ReplaceCategory)
                    return true;

                if (value.Length == 0)
                {
                    ErrorMessage = "Cognome non valorizzato.";
                    return false;
                }

                User.AcsUserLastName = FormatName(value);
            }
            else if (columnName == ColumnHeader(AcsFileColumns.FISCAL_CODE))
            {
                if (Action == AcsFileRowAction.AddKey)
                    return true;

                if (value.Length == 0)
                {
                    ErrorMessage = "Codice fiscale non valorizzato.";
                    return false;
                }

                if (!CheckCF(value))
                {
                    ErrorMessage = $"Formato codice fiscale non valido.";
                    return false;
                }

                User.AcsUserFiscalCode = value;
            }
            else if (columnName == ColumnHeader(AcsFileColumns.DOC_TYPE))
            {
                User.AcsUserIdentCode = value;
            }
            else if (columnName == ColumnHeader(AcsFileColumns.DOC_NUMBER))
            {
                User.AcsUserDocumentNumber = value;
            }
            else if (columnName == ColumnHeader(AcsFileColumns.BIRTH_PLACE))
            {
                User.AcsUserBirthPlace = value;
            }
            else if (columnName == ColumnHeader(AcsFileColumns.BIRTH_DATE))
            {
                if (value.Length > 0)
                {
                    if (!DateTime.TryParseExact(value, dateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out testDate))
                    {
                        ErrorMessage = $"Data di nascita non valida: utilizzare {dateFormat}.";
                        return false;
                    }

                    User.AcsUserBirthDate = value;
                }
            }
            else if (columnName == ColumnHeader(AcsFileColumns.PHONE))
            {
                User.AcsUserPhone = value;
            }
            else if (columnName == ColumnHeader(AcsFileColumns.EMAIL))
            {
                User.AcsUserEmail = value;
            }
            else if (columnName == ColumnHeader(AcsFileColumns.NOTES))
            {
                User.AcsUserNote = value;
            }
            else if (columnName == ColumnHeader(AcsFileColumns.START_WORKING_DATE))
            {
                if (value.Length > 0)
                {
                    if (!DateTime.TryParseExact(value, dateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out testDate))
                    {
                        ErrorMessage = $"Data inizio rapporto non valida: utilizzare {dateFormat}.";
                        return false;
                    }

                    User.AcsUserStartWorkDate = value;
                }
            }
            else if (columnName == ColumnHeader(AcsFileColumns.END_WORKING_DATE))
            {
                if (value.Length > 0)
                {
                    if (!DateTime.TryParseExact(value, dateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out testDate))
                    {
                        ErrorMessage = $"Data fine rapporto non valida: utilizzare {dateFormat}.";
                        return false;
                    }

                    User.AcsUserEndWorkDate = value;
                }
            }

            // se la colonna ha un nome che non gestisco la ignoro
            // perché ho già verificato a monte che il file contenga
            // tutte le colonne 

            return true;
        }
    }

    public enum AcsFileStatus
    {
        PARSING = 1,
        PARSED = 2,
        PROCESSING = 3,
        PROCESSED = 4
    }

    public class AcsFileRowError
    {
        public int RowIndex { get; set; }
        public string ErrMessage { get; set; }

        public AcsFileRowError() { }

        public AcsFileRowError(int rowIndex, string errMessage)
        {
            RowIndex = rowIndex;
            ErrMessage = errMessage;
        }
    }


    public class AcsFile
    {
        #region attributes
        string  _RequestID;
        DateTime _RequestDate;
        String _FileName;
        int _UserID;
        byte[] _Data;
        byte[] _ProcessedData;
        String _ErrorMessage;
        int    _RowsToImport;
        int    _RowsWithErrors;
        AcsFileRowError[] _RowsErrors;
        AcsFileStatus _Status = AcsFileStatus.PARSING;
        #endregion

        public AcsFile()
        {
        
        }

        public AcsFile(AcsFile acsFile)
        {
            _RequestID = acsFile._RequestID;
            _RequestDate = acsFile._RequestDate;
            _FileName = acsFile.FileName;

            if(acsFile.Data != null)
                _Data = (byte[])acsFile.Data.Clone();

            if (acsFile.ProcessedData != null)
                _ProcessedData = (byte[])acsFile.ProcessedData.Clone();

            _ErrorMessage = acsFile.ErrorMessage;
            _RowsToImport = acsFile.RowsToImport;
            _RowsWithErrors = acsFile.RowsWithErrors;
            _RowsErrors = acsFile.RowsErrors;
            _Status = acsFile.Status;
        }

        #region properties
        public string RequestID
        {
            get { return _RequestID; }
            set { _RequestID = value; }
        }
        public DateTime RequestDate
        {
            get { return _RequestDate; }
            set { _RequestDate = value; }
        }
        public String FileName
        {
            get { return _FileName; }
            set { _FileName = value; }
        }
        public int UserID
        {
            get { return _UserID; }
            set { _UserID = value; }
        }
        public byte[] Data
        {
            get { return _Data; }
            set { _Data = value; }
        }
        public byte[] ProcessedData
        {
            get { return _ProcessedData; }
            set { _ProcessedData = value; }
        }
        public int RowsToImport
        {
            get { return _RowsToImport; }
            set { _RowsToImport = value; }
        }
        public int RowsWithErrors
        {
            get { return _RowsWithErrors; }
            set { _RowsWithErrors = value; }
        }
        public String ErrorMessage
        {
            get { return _ErrorMessage; }
            set { _ErrorMessage = value; }
        }

        public AcsFileRowError[] RowsErrors
        {
            get { return _RowsErrors; }
            set { _RowsErrors = value; }
        }
        public AcsFileStatus Status
        {
            get { return _Status; }
            set { _Status = value; }
        }
    }
   
    #endregion
}
