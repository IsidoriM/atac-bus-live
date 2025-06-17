using Landscape.DB.DAL;
using Landscape.DB.DML;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Landscape.DB.BLL
{
    public class Gender_BLL : BLLBase
    {

        private Gender_DAL ItemDAL;

        public SqlTransaction BeginTran() { return ItemDAL.BeginTran(); }
        public SqlTransaction GetTran() { return ItemDAL.GetTran(); }
        public bool SetTran(SqlTransaction tran) { return ItemDAL.SetTran(tran); }
        public bool CommitTran() { return ItemDAL.CommitTran(); }
        public bool RollbackTran() { return ItemDAL.RollbackTran(); }
        public void CloseConnection() { ItemDAL.CloseConnection(); }

        public Gender_BLL() 
        {
            ItemDAL = new Gender_DAL();
        }

        public List<Gender> GenderGet()
        {
            List<Gender> result = new List<Gender>();
            SqlDataReader reader = null;

            try
            {
                reader = ItemDAL.GenderGet();
                while (reader.Read())
                {
                    result.Add(new Gender
                    {
                        GenderID = Convert.ToInt32(reader["GenderID"]),
                        GenderName = reader["GenderName"].ToString()
                    });
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                throw new Exception("Errore durante la lettura dei dati Gender", ex);
            }

            return result;
        }

    }
}
