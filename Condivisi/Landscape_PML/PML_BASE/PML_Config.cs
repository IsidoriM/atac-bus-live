using System;
using System.IO;
using System.Xml;
using System.Text;
using System.Linq;
using Microsoft.Win32;
using System.Xml.Serialization;
using System.Collections.Generic;
using System.Collections.Specialized;

namespace Landscape.PML
{
    public class PML_Param
    {
        public String Name;
        public Object Value;
        public String SubKey;

        public PML_Param(String Name, Object Value)
        {
            this.Name = Name;
            this.Value = Value;
            this.SubKey = "";
        }

        public PML_Param(String Name, Object Value, String SubKey)
        {
            this.Name = Name;
            this.Value = Value;
            this.SubKey = SubKey;
        }
    }

    public class PML_Config
    {
        static string KeyPath = "Software\\LANDSCAPE";
        static Dictionary<String, PML_Param> Params = new Dictionary<String, PML_Param>();

        public static void Init(String SubKeyPath, List<PML_Param> AdditionalParams)//, int PmlDeviceID)
        {
            KeyPath = "Software\\LANDSCAPE";
            KeyPath += "\\" + SubKeyPath;

            // aggiungo i parametri base a quelli addizionali
            AdditionalParams.Add(new PML_Param("UserName", ""));
            AdditionalParams.Add(new PML_Param("UserPwd", ""));
            AdditionalParams.Add(new PML_Param("ServerURL", "http://<host>"));
            AdditionalParams.Add(new PML_Param("CheckConnectionMs", 5000));
            AdditionalParams.Add(new PML_Param("CheckCommandsMs", 1000));
            AdditionalParams.Add(new PML_Param("CheckMaintenanceMs", 1000));
            AdditionalParams.Add(new PML_Param("CheckUnsentMs", 1000));
            AdditionalParams.Add(new PML_Param("KeepAliveMs", 2000));
            AdditionalParams.Add(new PML_Param("PmlDeviceID", 0));
            AdditionalParams.Add(new PML_Param("HideIgnored", 0));
            AdditionalParams.Add(new PML_Param("EnableIdentityServer", 0));
            AdditionalParams.Add(new PML_Param("IdentityServerURL", "https://localhost:44385/"));

            AdditionalParams.Add(new PML_Param("EdgeNotifierHost", "127.0.0.1"));
            AdditionalParams.Add(new PML_Param("EdgeNotifierPort", 7979));
            AdditionalParams.Add(new PML_Param("EdgeNotifierEnabled", 0));

            // converto la lista in un dizionario
            Params = AdditionalParams.ToDictionary(x => x.Name, x => x);
        }

        public static void SaveSettings()
        {
            try
            {
                RegistryKey SubKey = null;
                RegistryKey Key = Registry.LocalMachine.CreateSubKey(KeyPath);
                List<KeyValuePair<String, PML_Param>> ParamList = Params.ToList();

                foreach (KeyValuePair<String, PML_Param> Param in Params)
                {
                    if (Param.Value.SubKey != "")
                        SubKey = Key.CreateSubKey(Param.Value.SubKey);
                    else
                        SubKey = Key;

                    SubKey.SetValue(Param.Value.Name, Param.Value.Value);
                }
               
                SubKey.Flush();
                SubKey.Close();
                Key.Close();
            }
            catch (Exception ex)
            {

            }
        }
        
        public static bool LoadSettings()
        {
            bool ret = false;
            try
            {
                RegistryKey SubKey=null;
                RegistryKey Key = Registry.LocalMachine.OpenSubKey(KeyPath, true);

                List<KeyValuePair<String, PML_Param>> ParamList = Params.ToList();

                if (Key == null)
                {
                    SaveSettings();
                    return false;
                }

                foreach (KeyValuePair<String, PML_Param> Param in Params)
                {
                    if (Param.Value.SubKey != "")
                        SubKey = Key.OpenSubKey(Param.Value.SubKey);
                    else
                        SubKey = Key;

                    Params[Param.Value.Name].Value = SubKey.GetValue(Param.Value.Name);
                }

                SubKey.Close();
                Key.Close();
                ret = true;
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return ret;
        }

        public static void Set(String ParamKey, Object value)
        {
            Params[ParamKey].Value = value;
        }

        public static Int32 GetInt(String ParamKey)
        {
            return Int32.Parse(Params[ParamKey].Value.ToString());
        }

        public static String GetString(String ParamKey)
        {
            return Params[ParamKey].Value.ToString();
        }

        public static Double GetDouble(String ParamKey)
        {
            return Double.Parse(Params[ParamKey].Value.ToString());
        }

    }

}
