using Landscape.DB.DML;
using Landscape.DB.DML.CategoryFilter;
using Landscape.DB.Utility;
using System;
using System.Data;
using System.Data.SqlClient;

namespace Landscape.DB.DAL
{
    public class AcsCategory_DAL : DALBase
    {
        public AcsCategory_DAL()
        {
        }

        public SqlDataReader AcsCategoryGet(int UserID, int TenantID, int AcsCategoryID, string AcsCategoryName, DateTime? AcsCategoryDateStart, DateTime? AcsCategoryDateEnd, bool? AcsCategoryFreeAccess, int PageNumber, int PageSize)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "AcsCategoryGet";
                oComm.Parameters.Add("@UserID", SqlDbType.Int).Value = UserID;
                oComm.Parameters.Add("@TenantID", SqlDbType.Int).Value = TenantID;
                oComm.Parameters.Add("@AcsCategoryID", SqlDbType.Int).Value = AcsCategoryID;
                oComm.Parameters.Add("@AcsCategoryName", SqlDbType.VarChar).Value = AcsCategoryName;
                oComm.Parameters.Add("@AcsCategoryFreeAccess", SqlDbType.Bit).Value = AcsCategoryFreeAccess;
                oComm.Parameters.Add("@AcsCategoryDateStart", SqlDbType.DateTime).Value = AcsCategoryDateStart;
                oComm.Parameters.Add("@AcsCategoryDateEnd", SqlDbType.DateTime).Value = AcsCategoryDateEnd;
                oComm.Parameters.Add("@PageNumber", SqlDbType.Int).Value = PageNumber;
                oComm.Parameters.Add("@PageSize", SqlDbType.Int).Value = PageSize;

                oReader = oComm.ExecuteReader();
                return oReader;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public int AcsCategoryUpd(int UserID, int TenantID, AcsCategory Item)
        {
            SqlCommand oComm = null;

            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "AcsCategoryUpd";

            if (Item.AcsCategoryID > 0)
                oComm.Parameters.Add("@AcsCategoryID", SqlDbType.Int).Value = Item.AcsCategoryID;

            oComm.Parameters.Add("@UserID", SqlDbType.Int).Value = UserID;
            oComm.Parameters.Add("@TenantID", SqlDbType.Int).Value = TenantID;
            oComm.Parameters.Add("@AcsCategoryName", SqlDbType.VarChar).Value = Item.AcsCategoryName;
            oComm.Parameters.Add("@AcsCategoryDateStart", SqlDbType.DateTime).Value = Util.StringToDateTime(Item.AcsCategoryDateStart);
            oComm.Parameters.Add("@AcsCategoryDateEnd", SqlDbType.DateTime).Value = Util.StringToDateTime(Item.AcsCategoryDateEnd);
            oComm.Parameters.Add("@AcsCategoryColor", SqlDbType.VarChar).Value = Item.AcsCategoryColor;
            oComm.Parameters.Add("@AcsCategoryFreeAccess", SqlDbType.Bit).Value = Item.AcsCategoryFreeAccess;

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

        public SqlDataReader AcsCategoryFilterGet(int userId, AcsCategoryFilter filter)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn; 
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "AcsCategoryFilterGet"; 

                oComm.Parameters.Add("@UserID", SqlDbType.Int).Value = userId;

                oComm.Parameters.Add("@AcsCategoryID", SqlDbType.Int).Value = filter.AcsCategoryID != null ? (object)filter.AcsCategoryID : DBNull.Value;
                oComm.Parameters.Add("@AcsCategoryName", SqlDbType.VarChar, 64).Value = !string.IsNullOrEmpty(filter.AcsCategoryName) ? (object)filter.AcsCategoryName : DBNull.Value;

                oComm.Parameters.Add("@AcsCategoryDateStart", SqlDbType.DateTime).Value = !string.IsNullOrWhiteSpace(filter.AcsCategoryDateStart)
                     ? (object)(Util.StringToDate(filter.AcsCategoryDateStart) ?? (object)DBNull.Value) : DBNull.Value;

                oComm.Parameters.Add("@AcsCategoryDateEnd", SqlDbType.DateTime).Value = !string.IsNullOrWhiteSpace(filter.AcsCategoryDateEnd)
                    ? (object)(Util.StringToDate(filter.AcsCategoryDateEnd) ?? (object)DBNull.Value) : DBNull.Value;



                oComm.Parameters.Add("@AcsCategoryFreeAccess", SqlDbType.Bit).Value = filter.AcsCategoryFreeAccess != null ? (object)filter.AcsCategoryFreeAccess : DBNull.Value;
                oComm.Parameters.Add("@TenantName", SqlDbType.VarChar, 100).Value = !string.IsNullOrEmpty(filter.TenantName) ? (object)filter.TenantName : DBNull.Value;

                oComm.Parameters.Add("@PageNumber", SqlDbType.Int).Value = filter.PageNumber;
                oComm.Parameters.Add("@PageSize", SqlDbType.Int).Value = filter.PageSize;

                oComm.Parameters.Add("@OrderByField", SqlDbType.VarChar, 50).Value = !string.IsNullOrEmpty(filter.OrderByField) ? (object)filter.OrderByField : "AcsCategoryName";
                oComm.Parameters.Add("@OrderByDir", SqlDbType.VarChar, 4).Value = !string.IsNullOrEmpty(filter.OrderByDir) ? (object)filter.OrderByDir.ToUpper() : "ASC";

                DataTable tvp = new DataTable();
                tvp.Columns.Add("Value", typeof(int));
                if (filter.TenantIDs != null ) 
                {
                    foreach (int id in filter.TenantIDs)
                    {
                        tvp.Rows.Add(id);
                    }
                }
                SqlParameter tvpParam = oComm.Parameters.Add("@TenantIDs", SqlDbType.Structured);
                tvpParam.TypeName = "dbo.Table_INT"; 
                tvpParam.Value = tvp; 

                oReader = oComm.ExecuteReader();

                return oReader;
            }
            catch (Exception ex)
            {
                throw new Exception("Errore durante il recupero dei dati di AcsCategory.", ex);
            }
            
        }

        public int AcsCategoryDel(int AcsCategoryID)
        {
            SqlCommand oComm = null;
            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "AcsCategoryDel";
            oComm.Parameters.Add("@AcsCategoryID", SqlDbType.Int).Value = AcsCategoryID;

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
