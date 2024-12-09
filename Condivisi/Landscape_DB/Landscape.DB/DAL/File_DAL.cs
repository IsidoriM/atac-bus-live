using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;

namespace Landscape.DB.DAL
{
    public class File_DAL : DALBase
    {
        public File_DAL()
        {
        }

        public SqlDataReader ProcedureStepFileGet(int FileID, int ProcedureID, int ProcedureStepID)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "ProcedureStepFileGet";

                if (FileID>0)
                    oComm.Parameters.Add("@FileID", SqlDbType.Int).Value = FileID;

                if (ProcedureID > 0)
                    oComm.Parameters.Add("@ProcedureID", SqlDbType.Int).Value = ProcedureID;

                if (ProcedureStepID > 0)
                    oComm.Parameters.Add("@ProcedureStepID", SqlDbType.Int).Value = ProcedureStepID;

                oReader = oComm.ExecuteReader();
                return oReader;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public SqlDataReader TicketFileGet(int FileID, int TicketID)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "TicketFileGet";

                if (FileID > 0)
                    oComm.Parameters.Add("@FileID", SqlDbType.Int).Value = FileID;

                if (TicketID > 0)
                    oComm.Parameters.Add("@TicketID", SqlDbType.Int).Value = TicketID;

                oReader = oComm.ExecuteReader();
                return oReader;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public SqlDataReader FileDataGet(int FileID)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "FileDataGet";

                if (FileID > 0)
                    oComm.Parameters.Add("@FileID", SqlDbType.Int).Value = FileID;

                oReader = oComm.ExecuteReader();
                return oReader;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public int FileUpd(File Item)
        {
            SqlCommand oComm = null;

            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "FileUpd";

            if (Item.FileID>0)
                oComm.Parameters.Add("@FileID", SqlDbType.Int).Value = Item.FileID;

            oComm.Parameters.Add("@FileName", SqlDbType.VarChar).Value = Item.FileName;
            oComm.Parameters.Add("@FileDescr", SqlDbType.VarChar).Value = Item.FileDescr;
            oComm.Parameters.Add("@FileData", SqlDbType.VarBinary).Value = Item.FileData;

            if (Item.ProcedureStepID > 0)
                oComm.Parameters.Add("@ProcedureStepID", SqlDbType.Int).Value = Item.ProcedureStepID;

            if (Item.TicketID > 0)
                oComm.Parameters.Add("@TicketID", SqlDbType.Int).Value = Item.TicketID;

            SqlParameter oParamOutput = new SqlParameter("@Result", SqlDbType.Int);
            oParamOutput.Direction = ParameterDirection.Output;
            oComm.Parameters.Add(oParamOutput);

            oComm.Transaction = DAL_Tran;

            try
            {
                oComm.ExecuteNonQuery();
                return int.Parse(oParamOutput.Value.ToString());
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public int FileDel(int FileID)
        {
            SqlCommand oComm = null;
            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "FileDel";
            oComm.Parameters.Add("@FileID", SqlDbType.Int).Value = FileID;

            SqlParameter oParamOutput = new SqlParameter("@Result", SqlDbType.Int);
            oParamOutput.Direction = ParameterDirection.Output;
            oComm.Parameters.Add(oParamOutput);

            oComm.Transaction = DAL_Tran;

            try
            {
                oComm.ExecuteNonQuery();
                return int.Parse(oParamOutput.Value.ToString());
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

    }

}
