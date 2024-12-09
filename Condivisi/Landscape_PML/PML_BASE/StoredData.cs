using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.IO;
using Landscape.DB.DML;

namespace Landscape.PML
{
    public class StoredData<T> where T : new()
    {
        string filePath;
        T data = new T();
        object fileLock = new object();

        public T Data
        {
            get
            {
                return (T)data;
            }
            set
            {
                if (value == null)
                    return;

                data = value;
                Save();
            }
        }

        public StoredData(string saveFilePath)
        {
            filePath = $"{System.AppDomain.CurrentDomain.BaseDirectory}{saveFilePath}";
            data = new T();
            Load();
        }

        public void Save()
        {
            try
            {
                string json = JsonConvert.SerializeObject(data, Formatting.Indented);

                lock (fileLock)
                    System.IO.File.WriteAllText(filePath, json);
            }
            catch (Exception e)
            {
                Log.WriteError($"StoredData.Save ERROR : {e.Message}");
            }
        }

        void Load()
        {
            try
            {
                if (System.IO.File.Exists(filePath))
                {
                    lock(fileLock)
                        data = JsonConvert.DeserializeObject<T>(System.IO.File.ReadAllText(filePath));

                    return;
                }
            }
            catch (Exception e)
            {
                Log.WriteError($"StoredData.Load ERROR : {e.Message}");
            }

            data = new T();
        }
    }
}
