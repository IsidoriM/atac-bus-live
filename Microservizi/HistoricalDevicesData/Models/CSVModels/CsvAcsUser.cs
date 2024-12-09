using CsvHelper.Configuration.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Landscape.HistoricalDevicesData.Models.CSVModels
{
    public class CsvAcsUser
    {
        [Optional]
        [Name("ID")]
        public int AcsUserID { get; set; }

        [Name("Name", "Nome")]
        public string AcsUserName { get; set; }

        [Name("Lastname", "Cognome")]
        public string AcsUserLastName { get; set; }

        [Name("Birth date", "Data di nascita")]
        public string AcsUserBirthDate { get; set; }

        [Name("Birth place", "Luogo di nascita")]
        public string AcsUserBirthPlace { get; set; }

        [Name("Fiscal code", "Codice fiscale")]
        public string AcsUserFiscalCode { get; set; }

        [Name("Document N.", "N. Documento")]
        public string AcsUserDocumentNumber { get; set; }

        [Name("Note")]
        public string AcsUserNote { get; set; }

        [Name("Email")]
        public string AcsUserEmail { get; set; }

        [Name("Phone", "Telefono")]
        public string AcsUserPhone { get; set; }


        [Name("Type Document", "Tipo Documento")]
        public string AcsUserIdentCode { get; set; }

        [Name("Start date of employment", "Data inizio rapporto")]
        public string AcsUserStartWorkDate { get; set; }

        [Name("End date of employment", "Data fine rapporto")]
        public string AcsUserEndWorkDate { get; set; }

        [Name("Company", "Azienda")]
        public string AcsUserCompanyName { get; set; }

        [Name("Role", "Ruolo")]
        public string AcsUserRoleName { get; set; }
    }
}