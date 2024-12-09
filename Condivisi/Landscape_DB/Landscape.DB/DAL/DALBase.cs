using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Landscape.DB.DAL
{
    public class DALBase : IDisposable
    {
        private bool disposed = false;
        protected SqlTransaction DAL_Tran = null;
        protected SqlConnection DAL_Conn = null;

        public void CloseConnection()
        {
            try
            {
                if (DAL_Conn != null)
                {
                    DAL_Conn.Close();
                    SqlConnection.ClearPool(DAL_Conn);
                    DAL_Conn = null;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public SqlTransaction BeginTran()
        {
            try
            {
                DAL_Tran = DAL_Conn.BeginTransaction();
                return DAL_Tran;
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        public bool CommitTran()
        {
            try
            {
                DAL_Tran.Commit();
                return true;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public bool RollbackTran()
        {
            try
            {
                DAL_Tran.Rollback();
                return true;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public bool SetTran(SqlTransaction tran)
        {
            CloseConnection();
            DAL_Tran = tran;
            DAL_Conn = tran.Connection;
            return true;
        }

        public SqlTransaction GetTran()
        {
            return DAL_Tran;
        }

        public DALBase()
        {
            try
            {
                DAL_Conn = new SqlConnection(ONE_Config.ConnectionString);
                DAL_Conn.Open();

                using (SqlCommand comm = new SqlCommand("SET ARITHABORT ON", DAL_Conn))
                {
                    comm.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void Dispose()
        {
            Dispose(true);
            // Take yourself off the Finalization queue 
            // to prevent finalization code for this object
            // from executing a second time.
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            // Check to see if Dispose has already been called.
            if (!disposed)
            {
                // If disposing equals true, dispose all managed 
                // and unmanaged resources.
                if (disposing)
                {
                }

                // Note that this is not thread safe.
                // Another thread could start disposing the object
                // after the managed resources are disposed,
                // but before the disposed flag is set to true.
                // If thread safety is necessary, it must be
                // implemented by the client.

            }
            disposed = true;
        }

    }
}