using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Landscape.DB.DML.LogAcsFileImport;

namespace Landscape.DB.DAL
{
    public class LogAcsFileImport_DAL : DALBase
    {
        

        public LogAcsFileImport_DAL()
        {
        }
        public int LogAcsFileImportAdd(LogAcsFileImport item)
        {
            SqlCommand oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = CommandType.StoredProcedure;
            oComm.CommandText = "LogAcsFileImportAdd";

            oComm.Parameters.Add("@Microservice", SqlDbType.NVarChar, 100).Value = item.Microservice;
            oComm.Parameters.Add("@ImportType", SqlDbType.NVarChar, 50).Value = item.ImportType;
            oComm.Parameters.Add("@EntityTargeted", SqlDbType.NVarChar, 50).Value = (object)item.EntityTargeted ?? DBNull.Value;
            oComm.Parameters.Add("@ImportStatus", SqlDbType.NVarChar, 20).Value = item.ImportStatus.ToString();
            oComm.Parameters.Add("@LevelLog", SqlDbType.NVarChar, 20).Value = item.LevelLog.ToString();
            oComm.Parameters.Add("@Thread", SqlDbType.NVarChar, 50).Value = (object)item.Thread ?? DBNull.Value;
            oComm.Parameters.Add("@Logger", SqlDbType.NVarChar, 100).Value = (object)item.Logger ?? DBNull.Value;
            oComm.Parameters.Add("@LogOperatorUserID", SqlDbType.Int).Value = item.LogOperatorUserID;
            oComm.Parameters.Add("@Message", SqlDbType.NVarChar).Value = (object)item.Message ?? DBNull.Value;
            oComm.Parameters.Add("@RowsToImport", SqlDbType.Int).Value = item.RowsToImport;
            oComm.Parameters.Add("@RowsWithErrors", SqlDbType.Int).Value = item.RowsWithErrors;
            oComm.Parameters.Add("@FileName", SqlDbType.NVarChar, 255).Value = (object)item.FileName ?? DBNull.Value;
            oComm.Parameters.Add("@FileMimeType", SqlDbType.NVarChar, 100).Value = (object)item.FileMimeType ?? DBNull.Value;
            oComm.Parameters.Add("@FileData", SqlDbType.VarBinary).Value = (object)item.FileData ?? DBNull.Value;
            
            SqlParameter oParamOutput = new SqlParameter("@NewId", SqlDbType.Int)
            {
                Direction = ParameterDirection.Output
            };
            oComm.Parameters.Add(oParamOutput);

            try
            {
                oComm.ExecuteNonQuery();
                return Convert.ToInt32(oParamOutput.Value);
            }
            catch (Exception ex)
            {
                throw new Exception("Errore durante l'inserimento del log principale: " + ex.Message, ex);
            }
        }

        public int LogAcsFileImportDetailAdd(LogAcsFileImportDetail item)
        {
            SqlCommand oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = CommandType.StoredProcedure;
            oComm.CommandText = "LogAcsFileImportDetailAdd";

            oComm.Parameters.Add("@ImportLogId", SqlDbType.Int).Value = item.ImportLogId;
            oComm.Parameters.Add("@RowIndex", SqlDbType.Int).Value = item.RowIndex;
            oComm.Parameters.Add("@RowErrMessage", SqlDbType.NVarChar).Value = (object)item.RowErrMessage ?? DBNull.Value;
            oComm.Parameters.Add("@IsRowImportedOk", SqlDbType.Bit).Value = item.IsRowImportedOk;
            oComm.Parameters.Add("@ValidationStatus", SqlDbType.NVarChar, 20).Value = item.ValidationStatus;
            oComm.Parameters.Add("@OriginalData", SqlDbType.NVarChar).Value = (object)item.OriginalData ?? DBNull.Value;

            try
            {
                oComm.ExecuteNonQuery();
                return 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Errore durante l'inserimento del dettaglio di log: " + ex.Message, ex);
            }
        }

        public int LogAcsFileImportAttachmentAdd(LogAcsFileImportAttachment item)
        {
            SqlCommand oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = CommandType.StoredProcedure;
            oComm.CommandText = "LogAcsFileImportAttachmentAdd";

            oComm.Parameters.Add("@ImportLogId", SqlDbType.Int).Value = item.ImportLogId;
            oComm.Parameters.Add("@FileType", SqlDbType.NVarChar, 50).Value = item.FileType;
            oComm.Parameters.Add("@FileName", SqlDbType.NVarChar, 255).Value = item.FileName ?? (object)DBNull.Value;
            oComm.Parameters.Add("@FileData", SqlDbType.VarBinary).Value = item.FileData ?? (object)DBNull.Value;

            try
            {
                oComm.ExecuteNonQuery();
                return 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Errore durante l'inserimento del dettaglio di log: " + ex.Message, ex);
            }

        }

        public void LogAcsFileImportDetailAddBulk(List<LogAcsFileImportDetail> details)
        {
            DataTable table = new DataTable();
            table.Columns.Add("ImportLogId", typeof(int));
            table.Columns.Add("RowIndex", typeof(int));
            table.Columns.Add("RowErrMessage", typeof(string));
            table.Columns.Add("IsRowImportedOk", typeof(bool));
            table.Columns.Add("ValidationStatus", typeof(string));
            table.Columns.Add("OriginalData", typeof(string));

            foreach (var item in details)
            {
               
                int importLogId = item.ImportLogId;
                int rowIndex = item.RowIndex;
                bool isRowOk = item.IsRowImportedOk;
                string validationStatus = item.ValidationStatus ?? "INVALID";
                string originalData = item.OriginalData ?? string.Empty;
                string rowError = item.RowErrMessage ?? string.Empty;

                table.Rows.Add(importLogId, rowIndex, rowError, isRowOk, validationStatus, originalData);

            }

            using (SqlBulkCopy bulkCopy = new SqlBulkCopy(DAL_Conn))
            {
                bulkCopy.DestinationTableName = "LogAcsFileImportDetail";

                bulkCopy.ColumnMappings.Add("ImportLogId", "ImportLogId");
                bulkCopy.ColumnMappings.Add("RowIndex", "RowIndex");
                bulkCopy.ColumnMappings.Add("RowErrMessage", "RowErrMessage");
                bulkCopy.ColumnMappings.Add("IsRowImportedOk", "IsRowImportedOk");
                bulkCopy.ColumnMappings.Add("ValidationStatus", "ValidationStatus");
                bulkCopy.ColumnMappings.Add("OriginalData", "OriginalData");

                bulkCopy.WriteToServer(table);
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
            var oComm = new SqlCommand("LogAcsFileImportUpd", DAL_Conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            oComm.Parameters.Add("@Id", SqlDbType.Int).Value = importLogId;

            oComm.Parameters.Add("@ImportStatus", SqlDbType.NVarChar, 20).Value =
                status.HasValue ? (object)status.ToString() : DBNull.Value;

            oComm.Parameters.Add("@LevelLog", SqlDbType.NVarChar, 20).Value =
                status.HasValue ? (object)levelLog.ToString() : DBNull.Value;

            oComm.Parameters.Add("@Message", SqlDbType.NVarChar, -1).Value =
                message != null ? (object)message : DBNull.Value;

            oComm.Parameters.Add("@RowsToImport", SqlDbType.Int).Value =
                rowsToImport.HasValue ? (object)rowsToImport.Value : DBNull.Value;

            oComm.Parameters.Add("@RowsWithErrors", SqlDbType.Int).Value =
                rowsWithErrors.HasValue ? (object)rowsWithErrors.Value : DBNull.Value;

            oComm.ExecuteNonQuery();
        }

        public SqlDataReader LogAcsFileImportGet(string logger)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = CommandType.StoredProcedure;
                oComm.CommandText = "LogAcsFileImportGet";
                oComm.Parameters.Add("@Logger", SqlDbType.NVarChar, 100).Value = logger;
                oReader = oComm.ExecuteReader();
                return oReader;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public SqlDataReader LogAcsFileImportDetailGet(int ImportLogId)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = CommandType.StoredProcedure;
                oComm.CommandText = "LogAcsFileImportDetailGet";

                oComm.Parameters.Add("@ImportLogId", SqlDbType.Int).Value = ImportLogId;
                
                oReader = oComm.ExecuteReader();
                return oReader;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public SqlDataReader LogAcsFileImportDownloadFile(int ImportLogId)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = CommandType.StoredProcedure;
                oComm.CommandText = "LogAcsFileImportFileGet";
                oComm.Parameters.Add("@Id", SqlDbType.Int).Value = ImportLogId;
                oReader = oComm.ExecuteReader();
                return oReader;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public SqlDataReader LogAcsFileImportDownloadFileError(int ImportLogId)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = CommandType.StoredProcedure;
                oComm.CommandText = "LogAcsFileImportFileErrorGet";
                oComm.Parameters.Add("@ImportLogId", SqlDbType.Int).Value = ImportLogId;
                oReader = oComm.ExecuteReader();
                return oReader;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }








    }

}
