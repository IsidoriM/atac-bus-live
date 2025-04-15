using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Globalization;
using System.Text.RegularExpressions;

namespace Landscape.AccessControl
{
    public static class DF
    {
        public static String ErrMsg(int Code, String Message)
        {
            return Code + "$" + Message;
        }

        public static String Str(String value)
        {
            return value.ToUpper() == "NULL" ? null : Regex.Replace(value, "^\'|\'$", "").Replace('~', '/');
        }

        public static bool CheckNumbersStr(String value) // check string with comma separated numbers
        {
            return (value == null || value == "") ? true : Regex.Match(value, "^[0-9]+(,[0-9]+)*$").Success;
        }

        public static DateTime? Dt(String Date)
        {
            try
            {
                DateTime dateTime;

                if (Date == "" || Date == null)
                    return null;

                dateTime = DateTime.ParseExact(Date, "MMddyyyyHHmmss", CultureInfo.InvariantCulture);
                return dateTime;
            }
            catch
            {
                return null;
            }

        }

        public static bool? Bl(String value)
        {
            try
            {

                if (value.IndexOf("true", StringComparison.InvariantCultureIgnoreCase) == 0)
                    return true;
                if (value.IndexOf("false", StringComparison.InvariantCultureIgnoreCase) == 0)
                    return false;
                return null;
            }
            catch
            {
                return null;
            }

        }

    }
}