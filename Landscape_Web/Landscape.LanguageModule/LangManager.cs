using System.Collections.Generic;
using System.Linq;
using System;
using System.IO;
using System.Xml.Serialization;
using System.Text.RegularExpressions;

namespace Landscape.Web
{
    public static class LangManager
    {
        static string langPath = "";
        static string homePath = "";
        static object lockInit = new object();
        public static Dictionary<String, LangFile> files = new Dictionary<string, LangFile>();

        public static void SaveFile(String FilePath, LangFile File)
        {
            try
            {
                using (var writer = new System.IO.StreamWriter(FilePath))
                {
                    var serializer = new XmlSerializer(typeof(LangFile));
                    serializer.Serialize(writer, File);
                    writer.Flush();
                }
            }
            catch (Exception e)
            {
                //Log.WriteError("LangManager.SaveFile: " + e.Message);
            }
        }

        static LangFile LoadFile(String FilePath)
        {
            try
            {
                LangFile result = null;
                using (var stream = System.IO.File.OpenRead(FilePath))
                {
                    var serializer = new XmlSerializer(typeof(LangFile));
                    result = (LangFile)serializer.Deserialize(stream);
                }

                result.FileName = Path.GetDirectoryName(FilePath).Replace(langPath,"") + "\\" + result.FileName;
                result.FileName = result.FileName.Substring(1);

                return result;
            }
            catch (Exception e)
            {
                //Log.WriteError("LangManager.LoadFile: " + e.Message);
                return null;
            }

        }

        static string Format(String FilePath, String FileContent)
        {

            LangFile langFile;

            if(homePath != "\\") // se la home contiene delle sottocartelle, le rimuovo dalla path
                FilePath = new Regex(homePath.Replace(@"\", @"\\"), RegexOptions.IgnoreCase).Replace(FilePath, "", 1);
                
            if (!files.ContainsKey(FilePath))
            {
                if (FilePath.Contains(".min.js"))
                    FilePath = FilePath.Replace(".min.js", ".js").Replace("dist\\", "js\\");

                if (!files.ContainsKey(FilePath))
                    return FileContent;
            }

            langFile = files[FilePath];

            foreach (LangGroup group in langFile.Groups)
            {
                foreach (LangLabel label in group.Labels.OrderByDescending(_ => _.Name.Length))
                {
                    FileContent = FileContent.Replace("§§" + group.Name + "/" + label.Name, label.Text);
                }
            }

            return FileContent;
           
        }

        public static LangFile GetFile(String FilePath)
        {
            return files[FilePath];
        }

        public static string Parse(String FilePath, String FileContent)
        {
            if (Path.GetExtension(FilePath) == ".aspx")
            {
                // le pagine aspx si sommano alla masterpage quindi contengono le relative label
                FileContent = Format(Landscape.LanguageModule.Properties.Settings.Default.MasterPageFile, FileContent);

                FileContent = Format(FilePath, FileContent);
                return FileContent;
            }
            else
            {
                return Format(FilePath, FileContent);
            }

        }

        public static void Init(String LangPath, String HomePath)
        {
            LangFile langFile;

            if (files.Count > 0)
                return;

            lock (lockInit)
            {
                langPath = LangPath;
                homePath = HomePath.TrimStart('/').Replace("/","\\") + "\\";
                
                string[] xmlFiles = Directory.GetFiles(langPath, "*.xml", SearchOption.AllDirectories);

                foreach (string fileName in xmlFiles)
                {
                    langFile = LoadFile(fileName);

                    if (langFile != null && !files.ContainsKey(langFile.FileName))
                        files.Add(langFile.FileName, langFile);
                }
            }
        }
    }

}