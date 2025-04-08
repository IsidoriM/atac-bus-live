using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;

namespace Landscape.DB.DAL
{
    public class Tenant_DAL : DALBase
    {
        public Tenant_DAL()
        {
        }

        public SqlDataReader TenantGet(int UserID, int TenantID, string TenantName, int PageNumber, int PageSize)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();   
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "TenantGet";

                oComm.Parameters.Add("@UserID", SqlDbType.Int).Value = UserID;
                oComm.Parameters.Add("@TenantID", SqlDbType.Int).Value = TenantID;
                oComm.Parameters.Add("@TenantName", SqlDbType.VarChar).Value = TenantName;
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

        public SqlDataReader TenantImgGet(int TenantID)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "TenantImgGet";
                oComm.Parameters.Add("@TenantID", SqlDbType.Int).Value = TenantID;

                oReader = oComm.ExecuteReader();
                return oReader;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public SqlDataReader TenantThumbGet(int TenantID)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "TenantThumbGet";
                oComm.Parameters.Add("@TenantID", SqlDbType.Int).Value = TenantID;

                oReader = oComm.ExecuteReader();
                return oReader;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public int TenantUpd(Tenant Item)
        {
            DataRow row;
            SqlCommand oComm = null;
            var table = new DataTable();
            table.Columns.Add("Value", typeof(int));

            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "TenantUpd";

            oComm.Parameters.Add("@TenantID", SqlDbType.Int).Value = Item.TenantID;
            oComm.Parameters.Add("@TenantName", SqlDbType.VarChar).Value = Item.TenantName;
            oComm.Parameters.Add("@TenantDescr", SqlDbType.VarChar).Value = Item.TenantDescr;


            SqlParameter oParamOutput = new SqlParameter("@Result", SqlDbType.Int);
            oParamOutput.Direction = ParameterDirection.Output;
            oComm.Parameters.Add(oParamOutput);

            foreach (int t in Item.SiteRegions)
            {
                row = table.NewRow();
                row["Value"] = t;
                table.Rows.Add(row);
            }

            var parameter = oComm.CreateParameter();
            parameter.TypeName = "Table_INT";
            parameter.Value = table;
            parameter.ParameterName = "@Regions";
            oComm.Parameters.Add(parameter);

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

        public int UserTenantUpd(int CurrentUserID, int UserID, int[] Tenants)
        {
            DataRow row;
            SqlCommand oComm = null;
            var table = new DataTable();
            table.Columns.Add("Value", typeof(int));

            foreach (int t in Tenants)
            {
                row = table.NewRow();
                row["Value"] = t;
                table.Rows.Add(row);
            }

            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "UserTenantUpd";
            oComm.Parameters.Add("@UserID", SqlDbType.Int).Value = UserID;
            oComm.Parameters.Add("@CurrentUserID", SqlDbType.Int).Value = CurrentUserID;

            var parameter = oComm.CreateParameter();
            parameter.TypeName = "Table_INT";
            parameter.Value = table;
            parameter.ParameterName = "@Tenants";
            oComm.Parameters.Add(parameter);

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


        //public int TenantImgUpd(Tenant Item)
        //{
        //    SqlCommand oComm = null;

        //    oComm = new SqlCommand();
        //    oComm.Connection = DAL_Conn;
        //    oComm.CommandType = System.Data.CommandType.StoredProcedure;
        //    oComm.CommandText = "TenantImgUpd";

        //    oComm.Parameters.Add("@TenantID", SqlDbType.Int).Value = Item.TenantID;
        //    oComm.Parameters.Add("@TenantImage", SqlDbType.VarBinary).Value = Item.TenantImage;
        //    oComm.Parameters.Add("@TenantThumb", SqlDbType.VarBinary).Value = Item.TenantThumb;

        //    SqlParameter oParamOutput = new SqlParameter("@Result", SqlDbType.Int);
        //    oParamOutput.Direction = ParameterDirection.Output;
        //    oComm.Parameters.Add(oParamOutput);

        //    oComm.Transaction = DAL_Tran;

        //    try
        //    {
        //        oComm.ExecuteNonQuery();
        //        return int.Parse(oParamOutput.Value.ToString());
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //}

        public int TenantDel(int TenantID)
        {
            SqlCommand oComm = null;

            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "TenantDel";
            oComm.Parameters.Add("@TenantID", SqlDbType.Int).Value = TenantID;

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
