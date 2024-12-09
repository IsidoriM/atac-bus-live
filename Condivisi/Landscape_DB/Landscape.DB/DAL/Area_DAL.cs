using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;

namespace Landscape.DB.DAL
{
    public class Area_DAL : DALBase
    {
        public Area_DAL()
        {
        }

        public SqlDataReader AreaGet(int UserID, int AreaID, int AreaSiteID, int PageNumber, int PageSize, String AreaName)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "AreaGet";
                oComm.Parameters.Add("@UserID", SqlDbType.Int).Value = UserID;
                oComm.Parameters.Add("@AreaID", SqlDbType.Int).Value = AreaID;
                oComm.Parameters.Add("@AreaSiteID", SqlDbType.Int).Value = AreaSiteID;
                oComm.Parameters.Add("@PageNumber", SqlDbType.Int).Value = PageNumber;
                oComm.Parameters.Add("@PageSize", SqlDbType.Int).Value = PageSize;
                oComm.Parameters.Add("@AreaName", SqlDbType.VarChar).Value = AreaName;

                oReader = oComm.ExecuteReader();
                return oReader;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public int AreaUpd(Area Item)
        {
            SqlCommand oComm = null;

            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "AreaUpd";

            if (Item.AreaID > 0)
                oComm.Parameters.Add("@AreaID", SqlDbType.Int).Value = Item.AreaID;

            oComm.Parameters.Add("@AreaName", SqlDbType.VarChar).Value = Item.AreaName;
            oComm.Parameters.Add("@AreaDescr", SqlDbType.VarChar).Value = Item.AreaDescr;
            oComm.Parameters.Add("@AreaIsPhysical", SqlDbType.Bit).Value = Item.AreaIsPhysical;

            if (Item.AreaLocationID>0)
                oComm.Parameters.Add("@AreaLocationID", SqlDbType.Int).Value = Item.AreaLocationID;

            oComm.Parameters.Add("@AreaSiteID", SqlDbType.Int).Value = Item.AreaSiteID;

            if (Item.AreaIconID > 0)
                oComm.Parameters.Add("@AreaIconID", SqlDbType.Int).Value = Item.AreaIconID;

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

        public int AreaPolygonUpd(int AreaID, String AreaPolygon)
        {
            SqlCommand oComm = null;

            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "AreaPolygonUpd";

            oComm.Parameters.Add("@AreaID", SqlDbType.Int).Value = AreaID;
            oComm.Parameters.Add("@AreaPolygon", SqlDbType.VarChar).Value = AreaPolygon;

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

        public int AreaDel(int AreaID)
        {
            SqlCommand oComm = null;
            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "AreaDel";

            oComm.Parameters.Add("@AreaID", SqlDbType.Int).Value = AreaID;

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
