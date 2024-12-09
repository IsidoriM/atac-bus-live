using Landscape.DB.DML;
using Landscape.DB.Utility;
using System;
using System.Data;
using System.Data.SqlClient;

namespace Landscape.DB.DAL
{
    public class AcsHoliday_DAL : DALBase
    {
        public AcsHoliday_DAL()
        {
        }

        public SqlDataReader AcsHolidayGet(int AcsHolidayID, string AcsHolidayName, int? AcsHolidayYear, int AcsHolidayMonth, int AcsHolidayDay, int SiteID, int PageNumber, int PageSize)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "AcsHolidayGet";
                oComm.Parameters.Add("@AcsHolidayID", SqlDbType.Int).Value = AcsHolidayID;

                if(AcsHolidayName != null)
                    oComm.Parameters.Add("@AcsHolidayName", SqlDbType.VarChar).Value = AcsHolidayName;

                oComm.Parameters.Add("@AcsHolidayYear", SqlDbType.Int).Value = AcsHolidayYear;
                oComm.Parameters.Add("@AcsHolidayMonth", SqlDbType.Int).Value = AcsHolidayMonth;
                oComm.Parameters.Add("@SiteID", SqlDbType.Int).Value = SiteID;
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

        public int AcsHolidayUpd(AcsHoliday Item)
        {
            SqlCommand oComm = null;

            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "AcsHolidayUpd";

            if (Item.AcsHolidayID > 0)
                oComm.Parameters.Add("@AcsHolidayID", SqlDbType.Int).Value = Item.AcsHolidayID;

            oComm.Parameters.Add("@AcsHolidayName", SqlDbType.VarChar).Value = Item.AcsHolidayName;
            oComm.Parameters.Add("@AcsHolidayYear", SqlDbType.Int).Value = Item.AcsHolidayYear;
            oComm.Parameters.Add("@AcsHolidayMonth", SqlDbType.Int).Value = Item.AcsHolidayMonth;
            oComm.Parameters.Add("@AcsHolidayDay", SqlDbType.Int).Value = Item.AcsHolidayDay;

            if(Item.AcsHolidayCityID > 0)
                oComm.Parameters.Add("@AcsHolidayCityID", SqlDbType.Int).Value = Item.AcsHolidayCityID;
            if (Item.AcsHolidayTenantID > 0)
                oComm.Parameters.Add("@AcsHolidayTenantID", SqlDbType.Int).Value = Item.AcsHolidayTenantID;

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

        public int AcsHolidayDel(int AcsHolidayID)
        {
            SqlCommand oComm = null;
            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "AcsHolidayDel";
            oComm.Parameters.Add("@AcsHolidayID", SqlDbType.Int).Value = AcsHolidayID;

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
