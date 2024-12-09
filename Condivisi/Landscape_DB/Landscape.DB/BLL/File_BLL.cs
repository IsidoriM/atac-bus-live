using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;
using Landscape.DB.DAL;
using Landscape.DB.Utility;

namespace Landscape.DB.BLL
{
    public class File_BLL : BLLBase
    {
        private File_DAL ItemDAL;

        public SqlTransaction BeginTran() { return ItemDAL.BeginTran(); }
        public SqlTransaction GetTran() { return ItemDAL.GetTran(); }
        public bool SetTran(SqlTransaction tran) { return ItemDAL.SetTran(tran); }
        public bool CommitTran() { return ItemDAL.CommitTran(); }
        public bool RollbackTran() { return ItemDAL.RollbackTran(); }
        public void CloseConnection() { ItemDAL.CloseConnection(); }

        public File_BLL()
        {
            ItemDAL = new File_DAL();
        }

        public List<File> ProcedureStepFileGet(int FileID, int ProcedureID, int ProcedureStepID)
        {
            File _Item = default(File);
            List<File> Lista = new List<File>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.ProcedureStepFileGet(FileID, ProcedureID, ProcedureStepID);
                while (oReader.Read())
                {
                    _Item = new File();
                    _Item = PopulateFromReader(oReader);
                    Lista.Add(_Item);
                }
                oReader.Close();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Lista;
        }

        public List<File> TicketFileGet(int FileID, int TicketID)
        {
            File _Item = default(File);
            List<File> Lista = new List<File>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.TicketFileGet(FileID, TicketID);
                while (oReader.Read())
                {
                    _Item = new File();
                    _Item = PopulateFromReader(oReader);
                    Lista.Add(_Item);
                }
                oReader.Close();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Lista;
        }

        public List<File> FileDataGet(int FileID)
        {
            File _Item = default(File);
            List<File> Lista = new List<File>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.FileDataGet(FileID);
                while (oReader.Read())
                {
                    _Item = new File();
                    _Item = PopulateFromReader(oReader);
                    Lista.Add(_Item);
                }
                oReader.Close();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Lista;
        }

        public int FileUpd(File Item)
        {
            return ItemDAL.FileUpd(Item);
        }

        public int FileDel(int FileID)
        {
            return ItemDAL.FileDel(FileID);
        }

        File PopulateFromReader(SqlDataReader dr)
        {
            File Item = new File();
            Item.FileID = Util.NullNumberToZero(dr["FileID"]);
            Item.FileName = Util.NullStringToEmpty(dr["FileName"]);
            Item.FileDescr = Util.NullStringToEmpty(dr["FileDescr"]);

            if (Util.ColumnExists(dr, "ProcedureStepID"))
                Item.ProcedureStepID = Util.NullNumberToZero(dr["ProcedureStepID"]);

            if(Util.ColumnExists(dr, "FileData"))
                Item.FileData = !dr.IsDBNull(dr.GetOrdinal("FileData")) ?
                                dr.GetSqlBinary(dr.GetOrdinal("FileData")).Value
                                : null;

            return Item;
        }
    }
}
