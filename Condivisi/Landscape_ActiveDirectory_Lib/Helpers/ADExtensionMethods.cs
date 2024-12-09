using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace System.DirectoryServices
{
    public static class ADExtensionMethods
    {
        public static string GetPropertyValue(this SearchResult sr, string propertyName)
        {
            string ret = string.Empty;

            if (sr.Properties[propertyName].Count > 0)
                ret = sr.Properties[propertyName][0].ToString();

            return ret;
        }

        public static string GetPropertyValue(this DirectoryEntry de, string propertyName)
        {
            string ret = string.Empty;

            if (de.Properties[propertyName].Count > 0)
                ret = de.Properties[propertyName][0].ToString();

            return ret;
        }

    }
}
