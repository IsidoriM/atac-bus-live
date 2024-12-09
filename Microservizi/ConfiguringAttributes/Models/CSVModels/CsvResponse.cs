using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Landscape.ConfiguringAttributes.Models.CSVModels
{
    public class CsvResponse
    {
        public int Code { get; set; }

        public string Message { get; set; }

        public string Value { get; set; }
    }
}