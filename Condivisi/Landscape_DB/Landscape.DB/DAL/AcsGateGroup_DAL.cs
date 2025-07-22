using Landscape.DB.DML;
using Landscape.DB.DML.AcsGateGroupFilter;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace Landscape.DB.DAL
{
    public class AcsGateGroup_DAL : DALBase
    {
        public AcsGateGroup_DAL()
        {
        }

        public SqlDataReader AcsGateGroupGet(int UserID, int AcsGateGroupID, string AcsGateGroupName, int AcsGateGroupLocationID, string AcsGateGroupLocationName, int PageNumber, int PageSize)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "AcsGateGroupGet";
                oComm.Parameters.Add("@UserID", SqlDbType.Int).Value = UserID;
                oComm.Parameters.Add("@AcsGateGroupID", SqlDbType.Int).Value = AcsGateGroupID;
                oComm.Parameters.Add("@AcsGateGroupName", SqlDbType.VarChar).Value = AcsGateGroupName;
                oComm.Parameters.Add("@AcsGateGroupLocationID", SqlDbType.Int).Value = AcsGateGroupLocationID;
                oComm.Parameters.Add("@AcsGateGroupLocationName", SqlDbType.VarChar).Value = AcsGateGroupLocationName;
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

        public int AcsGateGroupUpd(int UserID, AcsGateGroup Item)
        {
            DataRow row;
            SqlCommand oComm = null;
            var table = new DataTable();
            table.Columns.Add("Value", typeof(int));

            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "AcsGateGroupUpd";

            if (Item.AcsGateGroupID > 0)
                oComm.Parameters.Add("@AcsGateGroupID", SqlDbType.Int).Value = Item.AcsGateGroupID;

            oComm.Parameters.Add("@UserID", SqlDbType.Int).Value = UserID;
            oComm.Parameters.Add("@AcsGateTenantID", SqlDbType.Int).Value = Item.TenantID;
            oComm.Parameters.Add("@AcsGateGroupName", SqlDbType.VarChar).Value = Item.AcsGateGroupName;
            oComm.Parameters.Add("@AcsGateGroupLocationID", SqlDbType.Int).Value = Item.AcsGateGroupLocationID;

            SqlParameter oParamOutput = new SqlParameter("@Result", SqlDbType.Int);
            oParamOutput.Direction = ParameterDirection.Output;
            oComm.Parameters.Add(oParamOutput);

            foreach (int d in Item.Devices.Select(_ => _.DeviceID))
            {
                row = table.NewRow();
                row["Value"] = d;
                table.Rows.Add(row);
            }

            var parameter = oComm.CreateParameter();
            parameter.TypeName = "Table_INT";
            parameter.Value = table;
            parameter.ParameterName = "@DevicesID";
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

        public int AcsGateGroupDel(int UserID, int AcsGateGroupID)
        {
            SqlCommand oComm = null;
            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "AcsGateGroupDel";
            oComm.Parameters.Add("@UserID", SqlDbType.Int).Value = UserID;
            oComm.Parameters.Add("@AcsGateGroupID", SqlDbType.Int).Value = AcsGateGroupID;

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

        public SqlDataReader AcsGateGroupFilterGet(int userId, AcsGateGroupFilter filter)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn; 
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "AcsGateGroupFilterGet"; 

                oComm.Parameters.Add("@UserID", SqlDbType.Int).Value = userId;
                oComm.Parameters.Add("@TenantName", SqlDbType.VarChar, 100).Value = !string.IsNullOrEmpty(filter.TenantName) ? (object)filter.TenantName : DBNull.Value;
                oComm.Parameters.Add("@AcsGateGroupName", SqlDbType.VarChar, 64).Value = !string.IsNullOrEmpty(filter.AcsGateGroupName) ? (object)filter.AcsGateGroupName : DBNull.Value;
                oComm.Parameters.Add("@AcsGateGroupID", SqlDbType.Int).Value = filter.AcsGateGroupID != null ? (object)filter.AcsGateGroupID : DBNull.Value;
                //oComm.Parameters.Add("@ProvinceID", SqlDbType.Int).Value = filter.ProvinceID != null ? (object)filter.ProvinceID : DBNull.Value;
                //oComm.Parameters.Add("@RegionID", SqlDbType.Int).Value = filter.RegionID != null ? (object)filter.RegionID : DBNull.Value;

                oComm.Parameters.Add("@AcsGateGroupLocationID", SqlDbType.Int).Value = filter.AcsGateGroupLocationID != null ? (object)filter.AcsGateGroupLocationID : DBNull.Value;
                oComm.Parameters.Add("@LocationName", SqlDbType.VarChar, 100).Value = !string.IsNullOrEmpty(filter.LocationName) ? (object)filter.LocationName : DBNull.Value;

                oComm.Parameters.Add("@PageNumber", SqlDbType.Int).Value = filter.PageNumber;
                oComm.Parameters.Add("@PageSize", SqlDbType.Int).Value = filter.PageSize;

                oComm.Parameters.Add("@OrderByField", SqlDbType.VarChar, 50).Value = !string.IsNullOrEmpty(filter.OrderByField) ? (object)filter.OrderByField : "AcsGateGroupName";
                oComm.Parameters.Add("@OrderByDir", SqlDbType.VarChar, 4).Value = !string.IsNullOrEmpty(filter.OrderByDir) ? (object)filter.OrderByDir.ToUpper() : "ASC";

                // TenantIDs
                DataTable tvp = new DataTable();
                tvp.Columns.Add("Value", typeof(int)); 
                if (filter.TenantIDs != null)
                {
                    foreach (int id in filter.TenantIDs)
                    {
                        tvp.Rows.Add(id);
                    }
                }
                SqlParameter tvpParam = oComm.Parameters.Add("@TenantIDs", SqlDbType.Structured);
                tvpParam.TypeName = "dbo.Table_INT"; 
                tvpParam.Value = tvp;

                // ProvinceIDs
                DataTable tvpProvince = new DataTable();
                tvpProvince.Columns.Add("Value", typeof(int));
                if (filter.ProvinceIDs != null)
                {
                    foreach (int id in filter.ProvinceIDs)
                        tvpProvince.Rows.Add(id);
                }
                SqlParameter tvpProvinceParam = oComm.Parameters.Add("@ProvinceIDs", SqlDbType.Structured);
                tvpProvinceParam.TypeName = "dbo.Table_INT";
                tvpProvinceParam.Value = tvpProvince;

                // RegionIDs
                DataTable tvpRegion = new DataTable();
                tvpRegion.Columns.Add("Value", typeof(int));
                if (filter.RegionIDs != null)
                {
                    foreach (int id in filter.RegionIDs)
                        tvpRegion.Rows.Add(id);
                }
                SqlParameter tvpRegionParam = oComm.Parameters.Add("@RegionIDs", SqlDbType.Structured);
                tvpRegionParam.TypeName = "dbo.Table_INT";
                tvpRegionParam.Value = tvpRegion;


                oReader = oComm.ExecuteReader();

                return oReader;
            }
            catch (Exception ex)
            {
                throw new Exception("Errore durante il recupero dei dati di AcsGateGroup.", ex);
            }
        }
    }

}
