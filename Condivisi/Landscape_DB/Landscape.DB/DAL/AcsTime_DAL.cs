using Landscape.DB.DML;
using Landscape.DB.Utility;
using System;
using System.Data;
using System.Data.SqlClient;

namespace Landscape.DB.DAL
{
    public class AcsTime_DAL : DALBase
    {
        public AcsTime_DAL()
        {
        }

        public SqlDataReader AcsTimeGet(int AcsTimeID, string AcsTimeName, string AcsTimeHourStart, string AcsTimeHourEnd,
            //bool? AcsTimeWeekDay1, bool? AcsTimeWeekDay2, bool? AcsTimeWeekDay3,
            //bool? AcsTimeWeekDay4, bool? AcsTimeWeekDay5, bool? AcsTimeWeekDay6,
            //bool? AcsTimeWeekDay7, 
            int PageNumber, int PageSize)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "AcsTimeGet";
                oComm.Parameters.Add("@AcsTimeID", SqlDbType.Int).Value = AcsTimeID;
                oComm.Parameters.Add("@AcsTimeName", SqlDbType.VarChar).Value = AcsTimeName;
                oComm.Parameters.Add("@AcsTimeHourStart", SqlDbType.Time).Value = Util.HourToTime(AcsTimeHourStart);
                oComm.Parameters.Add("@AcsTimeHourEnd", SqlDbType.Time).Value = Util.HourToTime(AcsTimeHourEnd);
                //oComm.Parameters.Add("@AcsTimeWeekDay1", SqlDbType.Bit).Value = AcsTimeWeekDay1;
                //oComm.Parameters.Add("@AcsTimeWeekDay2", SqlDbType.Bit).Value = AcsTimeWeekDay2;
                //oComm.Parameters.Add("@AcsTimeWeekDay3", SqlDbType.Bit).Value = AcsTimeWeekDay3;
                //oComm.Parameters.Add("@AcsTimeWeekDay4", SqlDbType.Bit).Value = AcsTimeWeekDay4;
                //oComm.Parameters.Add("@AcsTimeWeekDay5", SqlDbType.Bit).Value = AcsTimeWeekDay5;
                //oComm.Parameters.Add("@AcsTimeWeekDay6", SqlDbType.Bit).Value = AcsTimeWeekDay6;
                //oComm.Parameters.Add("@AcsTimeWeekDay7", SqlDbType.Bit).Value = AcsTimeWeekDay7;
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

        public int AcsTimeUpd(AcsTime Item)
        {
            SqlCommand oComm = null;

            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "AcsTimeUpd";

            if (Item.AcsTimeID > 0)
                oComm.Parameters.Add("@AcsTimeID", SqlDbType.Int).Value = Item.AcsTimeID;

            oComm.Parameters.Add("@AcsTimeName", SqlDbType.VarChar).Value = Item.AcsTimeName;
            oComm.Parameters.Add("@AcsTimeHourStart", SqlDbType.Time).Value = Util.HourToTime(Item.AcsTimeHourStart);
            oComm.Parameters.Add("@AcsTimeHourEnd", SqlDbType.Time).Value = Util.HourToTime(Item.AcsTimeHourEnd);
            oComm.Parameters.Add("@AcsTimeWeekDay1", SqlDbType.Bit).Value = Item.AcsTimeWeekDay1;
            oComm.Parameters.Add("@AcsTimeWeekDay2", SqlDbType.Bit).Value = Item.AcsTimeWeekDay2;
            oComm.Parameters.Add("@AcsTimeWeekDay3", SqlDbType.Bit).Value = Item.AcsTimeWeekDay3;
            oComm.Parameters.Add("@AcsTimeWeekDay4", SqlDbType.Bit).Value = Item.AcsTimeWeekDay4;
            oComm.Parameters.Add("@AcsTimeWeekDay5", SqlDbType.Bit).Value = Item.AcsTimeWeekDay5;
            oComm.Parameters.Add("@AcsTimeWeekDay6", SqlDbType.Bit).Value = Item.AcsTimeWeekDay6;
            oComm.Parameters.Add("@AcsTimeWeekDay7", SqlDbType.Bit).Value = Item.AcsTimeWeekDay7;
            oComm.Parameters.Add("@AcsTimeHoliday", SqlDbType.Bit).Value = Item.AcsTimeHoliday;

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

        public int AcsTimeDel(int AcsTimeID)
        {
            SqlCommand oComm = null;
            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "AcsTimeDel";
            oComm.Parameters.Add("@AcsTimeID", SqlDbType.Int).Value = AcsTimeID;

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
