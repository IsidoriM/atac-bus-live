using Landscape.DB.DAL;
using Landscape.DB.DML.LogAcsFileImport;
using Landscape.DB.Utility;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Landscape.DB.BLL
{
    public class LogAcsFileImport_BLL : BLLBase
    {
        private LogAcsFileImport_DAL ItemDAL;

        public void CloseConnection() { ItemDAL.CloseConnection(); }

        public LogAcsFileImport_BLL()
        {
            ItemDAL = new LogAcsFileImport_DAL();
        }

        public int LogAcsFileImportAdd(LogAcsFileImport item)
        {
            try
            {
                return ItemDAL.LogAcsFileImportAdd(item);
            }
            catch (Exception ex)
            {
                throw new Exception("Errore durante l'inserimento del log importazione massiva", ex);
            }
        }

        public int LogAcsFileImportDetailAdd(LogAcsFileImportDetail item)
        {
            try
            {
                return ItemDAL.LogAcsFileImportDetailAdd(item);
            }
            catch (Exception ex)
            {
                throw new Exception("Errore durante l'inserimento del dettaglio importazione massiva", ex);
            }
        }

        public int LogAcsFileImportAttachmentAdd(LogAcsFileImportAttachment item)
        {
           
            try
            {
                return ItemDAL.LogAcsFileImportAttachmentAdd(item);
            }
            catch (Exception ex)
            {
                throw new Exception("Errore durante l'inserimento del dettaglio importazione massiva", ex);
            }
        }

        public void LogAcsFileImportDetailAddBulk(List<LogAcsFileImportDetail> items)
        {
            try
            {
                ItemDAL.LogAcsFileImportDetailAddBulk(items);
            }
            catch (Exception ex)
            {
                throw new Exception("Errore durante l'inserimento massivo dei dettagli di log", ex);
            }
        }


        public void LogAcsFileImportUpdate(
            int importLogId,
            ImportStatus? status = null,
            LevelLog? levelLog = null,
            string message = null,
            int? rowsToImport = null,
            int? rowsWithErrors = null)
        {
            ItemDAL.LogAcsFileImportUpdate(importLogId, status, levelLog, message, rowsToImport, rowsWithErrors);
        }

        public List<LogAcsFileImportGridView> LogAcsFileImportGet(string logger)
        {
            List<LogAcsFileImportGridView> result = new List<LogAcsFileImportGridView>();
            SqlDataReader reader = null;

            try
            {
                reader = ItemDAL.LogAcsFileImportGet(logger);

                while (reader.Read())
                {
                    var item = new LogAcsFileImportGridView
                    {
                        Id = Util.NullNumberToZero(reader["Id"]),
                        DateLog = Convert.ToDateTime(reader["DateLog"]),
                        Microservice = Util.NullStringToEmpty(reader["Microservice"]),
                        ImportStatus = Util.NullStringToEmpty(reader["ImportStatus"]),
                        Logger = Util.NullStringToEmpty(reader["Logger"]),
                        FullName = Util.NullStringToEmpty(reader["FullName"]),
                        Message = Util.NullStringToEmpty(reader["Message"]),
                        HasAttachment = Util.NullBooleanToFalse(reader["HasAttachment"])
                    };

                    result.Add(item);
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                throw new Exception("Errore durante la lettura dei log di importazione: " + ex.Message, ex);
            }


            return result;
        }

        public List<LogAcsFileImportDetail> LogAcsFileImportDetailGet(int importLogId)
        {
            List<LogAcsFileImportDetail> result = new List<LogAcsFileImportDetail>();
            SqlDataReader reader = null;

            try
            {
                reader = ItemDAL.LogAcsFileImportDetailGet(importLogId);

                while (reader.Read())
                {
                    var item = new LogAcsFileImportDetail
                    {
                        Id = Util.NullNumberToZero(reader["Id"]),
                        ImportLogId = Util.NullNumberToZero(reader["ImportLogId"]),
                        RowIndex = Util.NullNumberToZero(reader["RowIndex"]),
                        ValidationStatus = Util.NullStringToEmpty(reader["ValidationStatus"]),
                        OriginalData = Util.NullStringToEmpty(reader["OriginalData"]),
                        RowErrMessage = Util.NullStringToEmpty(reader["RowErrMessage"]),
                        IsRowImportedOk = Util.NullBooleanToFalse(reader["IsRowImportedOk"])
                    };

                    result.Add(item);
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                throw new Exception("Errore durante la lettura dei log di importazione: " + ex.Message, ex);
            }


            return result;
        }

        public LogAcsFileImportDownloadFile LogAcsFileImportDownloadFile(int importLogId)
        {
            LogAcsFileImportDownloadFile result = new LogAcsFileImportDownloadFile();
            SqlDataReader reader = null;
            try
            {
                reader = ItemDAL.LogAcsFileImportDownloadFile(importLogId);
                if (reader.Read())
                {
                    result.FileName = Util.NullStringToEmpty(reader["FileName"]);
                    result.FileData = (byte[])reader["FileData"];
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                throw new Exception("Errore durante la lettura del file di importazione: " + ex.Message, ex);
            }


            return result;

        }

        public LogAcsFileImportDownloadFile LogAcsFileImportDownloadFileError(int importLogId)
        {
            LogAcsFileImportDownloadFile result = new LogAcsFileImportDownloadFile();
            SqlDataReader reader = null;
            try
            {
                reader = ItemDAL.LogAcsFileImportDownloadFileError(importLogId);
                if (reader.Read())
                {
                    result.FileName = Util.NullStringToEmpty(reader["FileName"]);
                    result.FileData = (byte[])reader["FileData"];
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                throw new Exception("Errore durante la lettura del file di importazione: " + ex.Message, ex);
            }


            return result;

        }




    }
}
