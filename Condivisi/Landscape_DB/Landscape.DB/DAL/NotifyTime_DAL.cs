using Landscape.DB.DML;
using Landscape.DB.Utility;
using System;
using System.Data;
using System.Data.SqlClient;

namespace Landscape.DB.DAL
{
    public class NotifyTime_DAL : DALBase
    {
        public NotifyTime_DAL()
        {
        }

        public SqlDataReader NotifyTimeGet(int NotifyTimeID, string NotifyTimeName, string NotifyTimeHourStart, string NotifyTimeHourEnd,
            int PageNumber, int PageSize)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "NotifyTimeGet";
                oComm.Parameters.Add("@NotifyTimeID", SqlDbType.Int).Value = NotifyTimeID;
                oComm.Parameters.Add("@NotifyTimeName", SqlDbType.VarChar).Value = NotifyTimeName;
                oComm.Parameters.Add("@NotifyTimeHourStart", SqlDbType.Time).Value = Util.HourToTime(NotifyTimeHourStart);
                oComm.Parameters.Add("@NotifyTimeHourEnd", SqlDbType.Time).Value = Util.HourToTime(NotifyTimeHourEnd);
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

        public int NotifyTimeUpd(NotifyTime Item)
        {
            SqlCommand oComm = null;

            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "NotifyTimeUpd";

            if (Item.NotifyTimeID > 0)
                oComm.Parameters.Add("@NotifyTimeID", SqlDbType.Int).Value = Item.NotifyTimeID;

            oComm.Parameters.Add("@NotifyTimeName", SqlDbType.VarChar).Value = Item.NotifyTimeName;
            oComm.Parameters.Add("@NotifyTimeHourStart", SqlDbType.Time).Value = Util.HourToTime(Item.NotifyTimeHourStart);
            oComm.Parameters.Add("@NotifyTimeHourEnd", SqlDbType.Time).Value = Util.HourToTime(Item.NotifyTimeHourEnd);
            oComm.Parameters.Add("@NotifyTimeWeekDay1", SqlDbType.Bit).Value = Item.NotifyTimeWeekDay1;
            oComm.Parameters.Add("@NotifyTimeWeekDay2", SqlDbType.Bit).Value = Item.NotifyTimeWeekDay2;
            oComm.Parameters.Add("@NotifyTimeWeekDay3", SqlDbType.Bit).Value = Item.NotifyTimeWeekDay3;
            oComm.Parameters.Add("@NotifyTimeWeekDay4", SqlDbType.Bit).Value = Item.NotifyTimeWeekDay4;
            oComm.Parameters.Add("@NotifyTimeWeekDay5", SqlDbType.Bit).Value = Item.NotifyTimeWeekDay5;
            oComm.Parameters.Add("@NotifyTimeWeekDay6", SqlDbType.Bit).Value = Item.NotifyTimeWeekDay6;
            oComm.Parameters.Add("@NotifyTimeWeekDay7", SqlDbType.Bit).Value = Item.NotifyTimeWeekDay7;
            oComm.Parameters.Add("@NotifyTimeHoliday", SqlDbType.Bit).Value = Item.NotifyTimeHoliday;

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

        public int NotifyTimeDel(int NotifyTimeID)
        {
            SqlCommand oComm = null;
            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "NotifyTimeDel";
            oComm.Parameters.Add("@NotifyTimeID", SqlDbType.Int).Value = NotifyTimeID;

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
