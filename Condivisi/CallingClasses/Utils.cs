using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Configuration;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Landscape
{
    public static class Utils
    {
        // sostiuisce le proprietà in <appSettings> del web.config con
        // le variabili di ambiente che hanno lo stesso nome (se presenti)
        public static void UpdatePropertiesFromEnv(NameValueCollection AppSettings)
        {
            foreach (string key in AppSettings.AllKeys)
            {
                string envValue = Environment.GetEnvironmentVariable(key);

                if (!string.IsNullOrEmpty(envValue))
                    AppSettings[key] = envValue;
            }
        }
    }
}

