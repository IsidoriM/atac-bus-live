using Landscape.DB.DAL;
using Landscape.DB.DML;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;


namespace Landscape.DB.BLL
{
    public class AcsUserType_BLL
    {
        private AcsUserType_DAL ItemDAL;

        public SqlTransaction BeginTran() { return ItemDAL.BeginTran(); }
        public SqlTransaction GetTran() { return ItemDAL.GetTran(); }
        public bool SetTran(SqlTransaction tran) { return ItemDAL.SetTran(tran); }
        public bool CommitTran() { return ItemDAL.CommitTran(); }
        public bool RollbackTran() { return ItemDAL.RollbackTran(); }
        public void CloseConnection() { ItemDAL.CloseConnection(); }

        public AcsUserType_BLL()
        {
            ItemDAL = new AcsUserType_DAL();
        }

        public List<AcsUserType> AcsUserTypeGet()
        {
            List<AcsUserType> result = new List<AcsUserType>();
            SqlDataReader reader = null;

            try
            {
                reader = ItemDAL.AcsUserTypeGet();
                while (reader.Read())
                {
                    result.Add(new AcsUserType
                    {
                        AcsUserTypeID = Convert.ToInt32(reader["AcsUserTypeID"]),
                        AcsUserTypeName = reader["AcsUserTypeName"].ToString(),
                        AcsUserTypeDescr = reader["AcsUserTypeDescr"]?.ToString()
                    });
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                throw new Exception("Errore durante la lettura dei dati AcsUserType", ex);
            }

            return result;
        }
    }
}
