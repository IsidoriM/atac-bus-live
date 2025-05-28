using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Reflection;
using System.Data.Common;
using System.Text.RegularExpressions;

namespace ApiExtractor
{
    public class DB
    {
        string ConnectionString;
        DbConnection DAL_Conn = null;
        DbTransaction DAL_Tran = null;
        public bool Online;

        // nota: non utilizzare per liste lunghe (non testato)
        public static List<T> DataReaderMapToList<T>(IDataReader dr)
        {
            List<T> list = new List<T>();
            T obj = default(T);

            List<string> columns = new List<string>();
            
            while (dr.Read())
            {
                obj = Activator.CreateInstance<T>();
                
                foreach (PropertyInfo prop in obj.GetType().GetProperties())
                {
                    // nella prima riga salvo l'elenco delle proprietà nella classe presenti nel datareader
                    // così evito di fare HasColumn per tutti i record
                    if (list.Count == 0 && dr.HasColumn(prop.Name))
                        columns.Add(prop.Name);

                    if (columns.IndexOf(prop.Name) > -1 && !object.Equals(dr[prop.Name], DBNull.Value))
                        prop.SetValue(obj, dr[prop.Name], null);
                }

                list.Add(obj);
            }
            return list;
        }

        public DB(string connectionString)
        {
            ConnectionString = connectionString;
            Online = Connect();
        }

        public DbTransaction BeginTran()
        {
            try
            {
                //if(IsPostgre)
                //    DAL_Tran = ((NpgsqlConnection)DAL_Conn).BeginTransaction();
                //else
                //    DAL_Tran = ((SqlConnection)DAL_Conn).BeginTransaction();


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
                //if (IsPostgre)
                //    ((NpgsqlTransaction)DAL_Tran).Commit();
                //else
                //    ((SqlTransaction)DAL_Tran).Commit();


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
                //if (IsPostgre)
                //    ((NpgsqlTransaction)DAL_Tran).Rollback();
                //else
                //    ((SqlTransaction)DAL_Tran).Rollback();

                DAL_Tran.Rollback();

                return true;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public bool CloseConnection()
        {
            try
            {
                if (DAL_Conn != null)
                {
                    DAL_Conn.Close();
                    SqlConnection.ClearPool((SqlConnection)DAL_Conn);
                    DAL_Conn = null;
                }

                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        bool Connect()
        {
            try
            {
               
                DAL_Conn = new SqlConnection(ConnectionString);
                DAL_Conn.Open();

                using (SqlCommand comm = new SqlCommand("SET ARITHABORT ON", (SqlConnection)DAL_Conn))
                {
                    comm.ExecuteNonQuery();
                }

                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

      /*  public int ExecAdd(string sqlCommand, bool useTransaction = false)
        {
            try
            {
                if (IsPostgre)
                {
                    using (NpgsqlCommand comm = new NpgsqlCommand(sqlCommand, (NpgsqlConnection)DAL_Conn, useTransaction ? (NpgsqlTransaction)DAL_Tran : null))
                    {
                        return int.Parse(comm.ExecuteScalar().ToString());
                    }

                }
                else
                {
                    
                }

                return -1;
            }
            catch (Exception ex)
            {
                Log.WriteError($"ExecAdd ERROR: {ex.Message}");
                return -1;
            }
        }*/

        public bool Exec(string sqlCommand, bool useTransaction = false)
        {
            try
            {
               
                using (SqlCommand comm = new SqlCommand(sqlCommand, (SqlConnection)DAL_Conn))
                {
                    comm.ExecuteNonQuery();
                }

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"{ex.Message} {sqlCommand}");
            }
        }

        public int ExecAdd(string sqlCommand)
        {
            try
            {
                using (SqlCommand comm = new SqlCommand($"{sqlCommand};SELECT SCOPE_IDENTITY();", (SqlConnection)DAL_Conn))
                {
                    object result = comm.ExecuteScalar();
                    return Convert.ToInt32(result);
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"{ex.Message} {sqlCommand}");
            }
        }
       
        public int ExecDel(string sqlCommand, string deletedKeyColumn)
        {
            try
            {
                // Trova la fine della clausola FROM NomeTabella
                var match = Regex.Match(sqlCommand, @"DELETE\s+FROM\s+(\[?\w+\]?)(\s|$)", RegexOptions.IgnoreCase);

                if (!match.Success)
                    throw new Exception("Query DELETE non valida: impossibile trovare la tabella.");

                int insertPosition = match.Index + match.Length;

                // Inserisce OUTPUT DELETED.<Colonna> dopo il nome della tabella
                string modifiedCommand = sqlCommand.Insert(insertPosition, $" OUTPUT DELETED.{deletedKeyColumn} ");

                using (SqlCommand comm = new SqlCommand(modifiedCommand, (SqlConnection)DAL_Conn))
                {
                    object result = comm.ExecuteScalar();
                    return Convert.ToInt32(result);
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"{ex.Message} {sqlCommand}");
            }
        }

        SqlDataReader Query(string sqlQuery)
        {
            SqlDataReader oReader = null;

            try
            {
                using (SqlCommand comm = new SqlCommand(sqlQuery, (SqlConnection)DAL_Conn))
                {
                    oReader = comm.ExecuteReader();
                }

                return oReader;
            }
            catch (Exception ex)
            {
                throw new Exception($"{ex.Message} {sqlQuery}");
            }
        }

        public List<T> Get<T>(string sqlQuery)
        {
            List<T> result;
            SqlDataReader rd = Query(sqlQuery);
            result = DataReaderMapToList<T>(rd);
            rd.Close();
            return result;
        }

    }
}
