using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;

namespace Landscape.DB.DAL
{
    public class Plan_DAL : DALBase
    {
        public Plan_DAL()
        {
        }

        public SqlDataReader PlanGet(int UserID, int PlanID, int SiteID, int PageNumber, int PageSize, String PlanName, String SiteName)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "PlanGet";
                oComm.Parameters.Add("@UserID", SqlDbType.Int).Value = UserID;
                oComm.Parameters.Add("@PlanID", SqlDbType.Int).Value = PlanID;
                oComm.Parameters.Add("@SiteID", SqlDbType.Int).Value = SiteID;
                oComm.Parameters.Add("@PageNumber", SqlDbType.Int).Value = PageNumber;
                oComm.Parameters.Add("@PageSize", SqlDbType.Int).Value = PageSize;
                oComm.Parameters.Add("@PlanName", SqlDbType.VarChar).Value = PlanName;
                oComm.Parameters.Add("@SiteName", SqlDbType.VarChar).Value = SiteName;

                oReader = oComm.ExecuteReader();
                return oReader;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public SqlDataReader PlanImgGet(int UserID, int PlanID, int SiteID)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "PlanImgGet";
                oComm.Parameters.Add("@UserID", SqlDbType.Int).Value = UserID;
                oComm.Parameters.Add("@PlanID", SqlDbType.Int).Value = PlanID;
                oComm.Parameters.Add("@SiteID", SqlDbType.Int).Value = SiteID;

                oReader = oComm.ExecuteReader();
                return oReader;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public SqlDataReader PlanThumbGet(int UserID, int PlanID, int SiteID)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "PlanThumbGet";
                oComm.Parameters.Add("@UserID", SqlDbType.Int).Value = UserID;
                oComm.Parameters.Add("@PlanID", SqlDbType.Int).Value = PlanID;
                oComm.Parameters.Add("@SiteID", SqlDbType.Int).Value = SiteID;

                oReader = oComm.ExecuteReader();
                return oReader;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public int PlanUpd(Plan Item)
        {
            SqlCommand oComm = null;

            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "PlanUpd";

            oComm.Parameters.Add("@PlanID", SqlDbType.Int).Value = Item.PlanID;
            oComm.Parameters.Add("@PlanName", SqlDbType.VarChar).Value = Item.PlanName;
            oComm.Parameters.Add("@PlanDescr", SqlDbType.VarChar).Value = Item.PlanDescr;
            oComm.Parameters.Add("@PlanSiteID", SqlDbType.Int).Value = Item.PlanSiteID;
            oComm.Parameters.Add("@PlanFileName", SqlDbType.VarChar).Value = Item.PlanFileName;

            if (Item.PlanImage!=null)
                oComm.Parameters.Add("@PlanImage", SqlDbType.VarBinary).Value = Item.PlanImage;

            if (Item.PlanThumb != null)
                oComm.Parameters.Add("@PlanThumb", SqlDbType.VarBinary).Value = Item.PlanThumb;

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

        public int PlanImgUpd(Plan Item)
        {
            SqlCommand oComm = null;

            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "PlanImgUpd";

            oComm.Parameters.Add("@PlanID", SqlDbType.Int).Value = Item.PlanID;
            oComm.Parameters.Add("@PlanImage", SqlDbType.VarBinary).Value = Item.PlanImage;
            oComm.Parameters.Add("@PlanThumb", SqlDbType.VarBinary).Value = Item.PlanThumb;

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

        public int PlanDel(int PlanID)
        {
            SqlCommand oComm = null;
            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "PlanDel";

            oComm.Parameters.Add("@PlanID", SqlDbType.Int).Value = PlanID;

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
