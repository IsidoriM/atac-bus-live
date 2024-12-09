using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Configuration;
using System.Data;
using System.Reflection;

namespace Landscape.DB.Utility
{
    public class Util
    {
        public static string NullStringToEmpty(object s)
        {
            return object.ReferenceEquals(s, System.DBNull.Value) ? "" : s.ToString();
        }

        public static string ClassNullStringToEmpty(object s)
        {
            return object.ReferenceEquals(s, null) ? "" : s.ToString();
        }

        public static int StringToint(string s)
        {
            if (s == "")
            {
                return 0;
            }
            else
            {
                return Convert.ToInt32(s);
            }
        }

        public static Double StringToDouble(string s)
        {
            if (s == "")
            {
                return 0;
            }
            else
            {
                return Convert.ToDouble(s);
            }
        }

        public static Int16 ShortNumberToZero(object n)
        {
            return object.ReferenceEquals(n, System.DBNull.Value) ? Convert.ToInt16(0) : Convert.ToInt16(n);
        }

        public static int NullNumberToZero(object n)
        {
            return object.ReferenceEquals(n, System.DBNull.Value) ? 0 : Convert.ToInt32(n);
        }
        //RDD
        public static int? NullNumberToNull(object n)
        {
            return object.ReferenceEquals(n, System.DBNull.Value) ? null : (int?)Convert.ToInt32(n);
        }

        public static byte NullByteToZero(object n)
        {
            return object.ReferenceEquals(n, System.DBNull.Value) ? (byte)0 : Convert.ToByte(n);
        }

        public static Int64 NullLongNumberToZero(object n)
        {
            return object.ReferenceEquals(n, System.DBNull.Value) ? 0 : Convert.ToInt64(n);
        }

        public static string EmptyStringToNull(object s)
        {
            return object.ReferenceEquals(s, System.DBNull.Value) || s == "" ? null : s.ToString();
        }

        public static decimal NullDecimalToZero(object n)
        {
            return object.ReferenceEquals(n, System.DBNull.Value) ? 0 : Convert.ToDecimal(n);
        }

        public static bool NullBooleanToFalse(object n)
        {
            return object.ReferenceEquals(n, System.DBNull.Value) ? false : Convert.ToBoolean(n);
        }

        //RDD
        public static decimal? NullDecimalToNull(object n)
        {
            return object.ReferenceEquals(n, System.DBNull.Value) ? null : (decimal?)Convert.ToDecimal(n);
        }

        public static bool? NullBooleanToNull(object n)
        {
            return object.ReferenceEquals(n, System.DBNull.Value) ? null : (bool?)Convert.ToBoolean(n);
        }

        public static double NullDoubleToZero(object n)
        {
            return object.ReferenceEquals(n, System.DBNull.Value) ? 0 : Convert.ToDouble(n);
        }

        public static DateTime NullDateTimeToMin(object n)
        {
            return object.ReferenceEquals(n, System.DBNull.Value) ? Convert.ToDateTime(DateTime.MinValue) :
                                                                    Convert.ToDateTime(n);
        }

        public static TimeSpan? NullTimeSpanToDBNull(object n)
        {
            if (n == System.DBNull.Value)
                return null;
            else
                return (TimeSpan)n;
        }

        public static DateTime? NullDateTimeToDBNull(object n)
        {
            if (n == System.DBNull.Value)
                return null;
            else
                return Convert.ToDateTime(n);
        }

        public static decimal NullValToDecimal(string n)
        {
            return "" == n ? 0 : Convert.ToDecimal(n);
        }

        public static decimal NullStringToDecimal(string n)
        {
            return "" == n ? 0 : decimal.Parse(n);
        }

        public static string NullStringToZero(string s)
        {
            return "" == s ? "0" : s ?? "0";
        }

        //funzione per la validazione dell'ora
        public static bool IsHour(string Hour)
        {
            int hh, mm;

            if (Hour.Length != 5)
                return false;

            try
            {
                if (Hour.Substring(2, 1) != "." && Hour.Substring(2, 1) != ":" && Hour.Substring(2, 1) != " ")
                    return false;

                hh = int.Parse(Hour.Substring(0, 2));
                mm = int.Parse(Hour.Substring(3, 2));

                if (hh < 0 || hh > 23 || mm < 0 || mm > 59)
                    return false;
            }
            catch
            {
                return false;
            }

            return true;
        }

        //RDD
        public static TimeSpan? HourToTime(string Hour)
        {
            if (Hour == null)
                return null;
            if (!IsHour(Hour))
                return null;
            var time = TimeSpan.Parse(Hour);
            return time;
        }

        public static string TimeToHour(TimeSpan? Time)
        {
            if (!Time.HasValue)
                return null;
            var hour = Time.Value.ToString("hh\\:mm");
            return hour;
        }
        public static DateTime? StringToDateTime(string strDateTime)
        {
            if (strDateTime == null || String.IsNullOrWhiteSpace(strDateTime))
                return null;

            var dt = DateTime.ParseExact(strDateTime, "dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture);
            return dt;
        }

        public static string DateTimeToString(DateTime? DateTime)
        {
            if (!DateTime.HasValue)
                return null;
            var dt = DateTime.Value.ToString("dd/MM/yyyy HH:mm");
            return dt;
        }

        public static DateTime? StringToDate(string strDate)
        {
            if (strDate == null || String.IsNullOrWhiteSpace(strDate))
                return null;

            var dt = DateTime.ParseExact(strDate, "dd/MM/yyyy", CultureInfo.InvariantCulture);
            return dt;
        }

        public static string DateToString(DateTime? DateTime)
        {
            if (!DateTime.HasValue)
                return null;
            var dt = DateTime.Value.ToString("dd/MM/yyyy");
            return dt;
        }

        public static DateTime? StringToDateTimeToSecond(string strDateTime)
        {
            if (strDateTime == null || String.IsNullOrWhiteSpace(strDateTime))
                return null;

            var dt = DateTime.ParseExact(strDateTime, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
            return dt;
        }

        public static string DateTimeToSecondToString(DateTime? DateTime)
        {
            if (!DateTime.HasValue)
                return null;
            var dt = DateTime.Value.ToString("dd/MM/yyyy HH:mm:ss");
            return dt;
        }
        //funzione per la validazione dei Decimal
        public static bool IsDecimal(string Val)
        {
            try
            {
                Decimal.Parse(Val);
                return true;
            }
            catch
            {
                return false;
            }
        }

        //funzione per la validazione delle date
        public static bool IsDate(string Date)
        {
            try
            {
                DateTime.Parse(Date);
                return true;
            }
            catch
            {
                return false;
            }
        }

        //restituisce una stringa nel formato "€ 1.000,00"
        public static string FormatEuro(double valore)
        {
            return valore.ToString("C");
        }

        //restituisce una stringa nel formato "1000,00"
        public static string FormatEuroTxt(double valore)
        {
            return valore.ToString("0.00").Replace(".", ",");
        }

        public static bool ColumnExists(IDataReader dataReader, string columnName)
        {
            try
            {
                dataReader.GetSchemaTable().DefaultView.RowFilter = string.Format("ColumnName= '{0}'", columnName);
                return dataReader.GetSchemaTable().DefaultView.Count > 0;
            }
            catch (Exception ex)
            {

                throw;
            }
        }

    }
}
