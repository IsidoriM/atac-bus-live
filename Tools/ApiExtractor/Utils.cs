using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Globalization;
using System.Data;

namespace ApiExtractor
{
    public static class Utilst
    {
        static string keyDateFormat = "yyyy-MM-dd HH:mm:ss.fff";

        public static bool SameElements(this IEnumerable<int> list1, IEnumerable<int> list2)
        {
            if (list1 == null || list2 == null || list1.Count() != list2.Count())
            {
                return false;
            }

            var hashSet = new HashSet<int>(list1);

            foreach (var item in list2)
            {
                if (!hashSet.Remove(item))
                {
                    return false;
                }
            }

            return hashSet.Count == 0;
        }

        public static string toSQLDate(this DateTime value)
        {
            return " CONVERT(datetime, '" + value.ToString("yyyy-MM-dd HH:mm:ss.fff") + "', 121) ";
        }

        public static string toKeyDateFormat(this DateTime value)
        {
            return value.ToString(keyDateFormat);
        }

        public static bool HasColumn(this IDataRecord dr, string columnName)
        {
            for (int i = 0; i < dr.FieldCount; i++)
            {
                if (dr.GetName(i).Equals(columnName, StringComparison.InvariantCultureIgnoreCase))
                    return true;
            }
            return false;
        }

        public static string s(this float? value)
        {
            if (value == null)
                return "null";
            else
                return ((float)value).ToString("0.0000", System.Globalization.CultureInfo.InvariantCulture);
        }

    }
}
