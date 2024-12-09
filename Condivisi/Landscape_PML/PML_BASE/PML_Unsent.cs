using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using Landscape.Client;
using System.Reflection;
using System.Threading.Tasks;
using System.Xml.Serialization;
using System.Collections.Generic;

using Landscape.DB.DML;

namespace Landscape.PML
{
    public static class PML_Unsent
    {
        static List<StatusUpdParams> Unsents = new List<StatusUpdParams>();
        static String CurrentDir = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
        static String UnsentDir = CurrentDir + "\\Unsent";
        static Dictionary<int, String> FileID;

        static public StatusUpdParams LoadFile(String FilePath)
        {
            String xml;
            StatusUpdParams Params;
            String UnsentFile = "";

            try
            {
                if (!Directory.Exists(UnsentDir))
                    Directory.CreateDirectory(UnsentDir);

                xml = System.IO.File.ReadAllText(FilePath);
                Params = Serial.StringToObject<StatusUpdParams>(xml);
                return Params;
            }
            catch (Exception ex)
            {
                Log.WriteError("Load error " + UnsentFile + ": " + ex.Message);
                return null;
            }
        }

        static public void Add(StatusUpdParams Params)
        {
            SaveFile(Params);
        }

        static string GetFilename(long ID)
        {
            return String.Format(@"{0}\{1}.xml", UnsentDir, ID);
        }

        static void SaveFile(StatusUpdParams Params)
        {
            String xml;
            String UnsentFile = "";

            try
            {
                if (!Directory.Exists(UnsentDir))
                    Directory.CreateDirectory(UnsentDir);

                xml = Serial.ObjectToString<StatusUpdParams>(Params);
                UnsentFile = GetFilename(DateTime.Now.Ticks);

                if (xml != "")
                    System.IO.File.WriteAllText(UnsentFile, xml);
            }
            catch (Exception ex)
            {
                Log.WriteError("Saving error " + UnsentFile + ": " + ex.Message);
            }
        }

        static bool DeleteFile(String FullPath)
        {
            try
            {
                System.IO.File.Delete(FullPath);
                return true;
            }
            catch (Exception ex)
            {
                Log.WriteError("Error Removing " + FullPath + ": " + ex.Message);
            }

            return false;
        }

        static public void LoadFiles()
        {
            int Loaded = 0;
            StatusUpdParams Params;
            List<StatusUpdParams> LoadedRequests = new List<StatusUpdParams>();
            FileID = new Dictionary<int, String>();

            if (!Directory.Exists(UnsentDir))
                Directory.CreateDirectory(UnsentDir);


            var UnsentFiles = new DirectoryInfo(UnsentDir).
                                                GetFiles("*.xml")
                                                .OrderByDescending(f => f.LastWriteTime)
                                                .ToList();

            foreach (FileInfo UnsentFile in UnsentFiles)
            {
                Params = LoadFile(UnsentFile.FullName);

                if (Params != null)
                {
                    LoadedRequests.Add(Params);
                    FileID.Add(LoadedRequests.Count - 1, UnsentFile.FullName);
                    Loaded++;
                }
                else
                {
                    Log.WriteError(String.Format("Loading {0} FAILED", UnsentFile));
                }
            }

            Unsents = LoadedRequests;
        }

        static public StatusUpdParams GetAt(int Index)
        {
            return Unsents[Index];
        }

        static public void RemoveAt(int Index)
        {
            if(DeleteFile(FileID[Index]))
                Unsents.RemoveAt(Index);
        }

        static public int Count()
        {
            return Unsents.Count;
        }
    }
}
