using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Text;
using System.IO;
using Microsoft.Win32;
using System.Management;
using System.Runtime.Serialization.Formatters.Binary;
using System.Security.Cryptography;

using ONE.DB.BLL;
using ONE.DB.DML;

namespace ONE.Server.DeviceManager
{
    //[Serializable]
    //public class DeviceAuth
    //{
    //    public DateTime Issue;
    //    public long MaxMinutes;
    //    public String MachineID;
    //    public DeviceAuth(DateTime _Issue, long _MaxMinutes, String _MachineID)
    //    {
    //        Issue = _Issue;
    //        MaxMinutes = _MaxMinutes;
    //        MachineID = _MachineID;
    //    }
    //}

    //public class DeviceAttribs
    //{
    //    static public bool Active = false;
    //    static public long remaining = 0;
    //    static public String currentK;
    //    static String McID;
    //    static String OneServer = "cEvu4xHkqz7mQgyq"; // "cEvu4MHkqz7mQgeqmB6mQEXi";
    //    static String OneServerV = "jkz8bWAx";

    //    public static string ObjectToString(object obj)
    //    {
    //        using (MemoryStream ms = new MemoryStream())
    //        {
    //            new BinaryFormatter().Serialize(ms, obj);
    //            return Convert.ToBase64String(ms.ToArray());
    //        }
    //    }

    //    public static object StringToObject(string base64String)
    //    {
    //        byte[] bytes = Convert.FromBase64String(base64String);
    //        using (MemoryStream ms = new MemoryStream(bytes, 0, bytes.Length))
    //        {
    //            ms.Write(bytes, 0, bytes.Length);
    //            ms.Position = 0;
    //            return new BinaryFormatter().Deserialize(ms);
    //        }
    //    }

    //    public static string Hash(string input)
    //    {
    //        using (System.Security.Cryptography.MD5 md5 = System.Security.Cryptography.MD5.Create())
    //        {
    //            byte[] inputBytes = System.Text.Encoding.ASCII.GetBytes(input);
    //            byte[] hashBytes = md5.ComputeHash(inputBytes);

    //            StringBuilder sb = new StringBuilder();
    //            for (int i = 0; i < hashBytes.Length; i++)
    //            {
    //                sb.Append(hashBytes[i].ToString("X2"));
    //            }
    //            return sb.ToString();
    //        }
    //    }

    //    static string crypto(string text, string key, bool dec)
    //    {
    //        byte[] results;
    //        byte[] data = null;
    //        ICryptoTransform enc = null;
    //        System.Text.UTF8Encoding UTF8 = new System.Text.UTF8Encoding();

    //        MD5CryptoServiceProvider hashProvider = new MD5CryptoServiceProvider();
    //        TripleDESCryptoServiceProvider tripDES = new TripleDESCryptoServiceProvider();

    //        byte[] tdeskey = hashProvider.ComputeHash(UTF8Encoding.UTF8.GetBytes(key));
    //        tripDES.Key = tdeskey;
    //        tripDES.IV = UTF8.GetBytes(OneServerV);
    //        tripDES.Mode = CipherMode.CBC;
    //        tripDES.Padding = PaddingMode.Zeros;

    //        switch (dec)
    //        {
    //            case false:
    //                enc = tripDES.CreateEncryptor();
    //                data = UTF8.GetBytes(text);
    //                break;
    //            case true:
    //                enc = tripDES.CreateDecryptor();
    //                data = Convert.FromBase64String(text);
    //                break;
    //        }

    //        try
    //        {
    //            results = enc.TransformFinalBlock(data, 0, data.Length);
    //        }
    //        finally
    //        {
    //            tripDES.Clear();
    //            hashProvider.Clear();
    //        }

    //        if (dec)
    //            return UTF8.GetString(results);
    //        else
    //            return Convert.ToBase64String(results);

    //    }

    //    public static String DeviceID()
    //    {
    //        string ID1 = "", ID2 = "";
    //        ManagementClass mc = new ManagementClass("win32_processor");
    //        ManagementObjectCollection moc = mc.GetInstances();

    //        foreach (ManagementObject mo in moc)
    //        {
    //            if (ID1 == "")
    //            {
    //                ID1 = mo.Properties["processorID"].Value.ToString();
    //                break;
    //            }
    //        }

    //        ManagementScope scope = new ManagementScope("\\\\" + Environment.MachineName + "\\root\\cimv2");
    //        scope.Connect();
    //        ManagementObject wmiClass = new ManagementObject(scope, new ManagementPath("Win32_BaseBoard.Tag=\"Base Board\""), new ObjectGetOptions());

    //        foreach (PropertyData propData in wmiClass.Properties)
    //        {
    //            if (propData.Name == "SerialNumber")
    //                ID2 = propData.Value.ToString();
    //        }

    //        return Hash(ID1 + "_" + ID2);
    //    }

    //    public static string NewKey()
    //    {
    //        Random random = new Random();
    //        const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
    //        return new string(Enumerable.Repeat(chars, 8)
    //          .Select(s => s[random.Next(s.Length)]).ToArray());
    //    }

    //    public static void Set(String data)
    //    {
    //        RegistryKey reg = Registry.CurrentUser.OpenSubKey("Software\\Microsoft", true);
    //        reg.SetValue("version", data);
    //        Update();
    //    }

    //    public static void Update()
    //    {
    //        try
    //        {
    //            Config_BLL config_bll = new Config_BLL();
    //            List<Config> cfg = config_bll.ConfigGet(39, 0, 0);

    //            if (cfg.Count() != 1)
    //            {
    //                Active = false;
    //                return;
    //            }

    //            String key = OneServer + cfg[0].ConfigValue1;

    //            string version = (string)Registry.GetValue(@"HKEY_CURRENT_USER\SOFTWARE\Microsoft", "version", null);

    //            if (version != null)
    //            {
    //                String dec = crypto(version, key, true);
    //                DeviceAuth lc = (DeviceAuth)StringToObject(dec);

    //                if (lc.MachineID != DeviceID())
    //                    Active = false;
    //                if (lc.MaxMinutes < 1)
    //                    Active = false;
    //                else if (lc.Issue.AddMinutes(lc.MaxMinutes).Subtract(DateTime.Now).TotalMinutes < 1)
    //                    Active = false;
    //                else if (DateTime.Now < lc.Issue)
    //                    Active = false;
    //                else
    //                {
    //                    lc.MaxMinutes--;
    //                    String newKey = NewKey();
    //                    Config c = new Config();
    //                    c.ConfigID = 39;
    //                    c.ConfigValue1 = newKey;
    //                    if (config_bll.ConfigUpd(c) > 0)
    //                    {
    //                        RegistryKey reg = Registry.CurrentUser.OpenSubKey("Software\\Microsoft", true);
    //                        reg.SetValue("version", crypto(ObjectToString(lc), OneServer + newKey, false));
    //                        currentK = newKey;
    //                        Active = true;
    //                        remaining = lc.MaxMinutes;

    //                    }
    //                }
    //            }
    //            else
    //            {
    //                Active = false;
    //                return;
    //            }

    //        }
    //        catch
    //        {
    //            Active = false;
    //        }
    //    }

    //    public static void Start()
    //    {
    //        Update();
    //        return;

    //        // ij5w8JZtjai4FkJ8XWM0Cd0vGoSY39Ti04Ms7VoOZFlQzS6QeLNMSmwwyeylBxLV6CT3PBVeKuIZICp+2sZCeHPhZfphTI84h3sHJ4Ed31OFcKULyrhhPtHsLpRLQAQz+QJN7XdA44JTb7xk925RpIX30SDw6OguCswrP06cLL8hv5LU1P3D/8LQh2KLSFuUbHJQFDg3xFtRlF3pbLORHmwagi/t0qiTyUBrMJL26sY+zVE2pJJVBkCw7wWSPeduidQIvRw71+Zy34mtU/V+tpFEN8NmgmdZUfSHSopuoc6HgaN7Y8JhI+Jh76/E7ArptRgt+wpSseZWqMAUEXiZfkviAXkc6VIV68O9RdZWkt0mXfjwxgwwSw==
    //        // 12345678

    //        String k = "12345678";
    //        String key = OneServer + k;

    //        DeviceAuth lic = new DeviceAuth(DateTime.Now, 999999999, McID);
    //        String sss = ObjectToString(lic);

    //        String enc = crypto(sss, key, false);
    //        String dec = crypto(enc, key, true);

    //        DeviceAuth lic1 = (DeviceAuth)StringToObject(dec);
    //    }
    //}
}
