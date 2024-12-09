using CsvHelper.Configuration.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Landscape.ConfiguringAttributes.Models.CSVModels
{
    public class CSVAcsBadge
    {
        [Ignore]
        public int AcsBadgeID { get; set; }
        [Index(0)]
        //[Name("Codice Mifare",)]
        public string AcsBadgeCode { get; set; }
        [Index(1)]
        public string AcsBadgeCode2 { get; set; }
        [Index(2)]
        public string AcsBadgeSN { get; set; }
        [Index(3)]
        public string AcsBadgeTypeName { get; set; }
        [Index(4)]
        public string AcsBadgeClassificationName { get; set; }
    }
}