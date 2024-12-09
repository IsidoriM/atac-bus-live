using Landscape.DB.DML;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Landscape.DB.DAL
{
    public class AlarmCommands_DAL : DALBase
    {
        public AlarmCommands_DAL()
        {
        }

       
        public SqlDataReader AlarmCommandsGet(int tenantID, int SiteID, int DeviceID, int AttribID, int MultiAttribStateID, int PageNumber, int PageSize)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "AlarmCommandsGet";

                oComm.Parameters.Add("@TenantID", SqlDbType.Int).Value = tenantID;
                oComm.Parameters.Add("@SiteID", SqlDbType.Int).Value = SiteID;
                oComm.Parameters.Add("@DeviceID", SqlDbType.Int).Value = DeviceID;
                oComm.Parameters.Add("@AttribID", SqlDbType.Int).Value = AttribID;
                oComm.Parameters.Add("@MultiAttribStateID", SqlDbType.Int).Value = MultiAttribStateID;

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

        public int AlarmCommandsUpd( AlarmsCommand Item)
        {
            SqlCommand oComm = null;
            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "AlarmCommandsUpd";

            if (Item.AlarmCommandsID > 0)
                oComm.Parameters.Add("@AlarmCommandsID", SqlDbType.Int).Value = Item.AlarmCommandsID;
            oComm.Parameters.Add("@DeviceID", SqlDbType.Int).Value = Item.DeviceID;
            oComm.Parameters.Add("@AttribID", SqlDbType.Int).Value = Item.AttribID;
            oComm.Parameters.Add("@MultiAttribStateID", SqlDbType.Int).Value = Item.MultiAttribStateID;
            oComm.Parameters.Add("@CommandTypeID", SqlDbType.Int).Value = Item.CommandTypeID;
            oComm.Parameters.Add("@CommandDeviceID", SqlDbType.Int).Value = Item.CommandDeviceID;
            oComm.Parameters.Add("@CommandButtonText", SqlDbType.VarChar).Value = Item.CommandButtonText;
            oComm.Parameters.Add("@CommandConfirmText", SqlDbType.VarChar).Value = Item.CommandConfirmText;
            oComm.Parameters.Add("@CommandInfoText", SqlDbType.VarChar).Value = Item.CommandInfoText;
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

        public int AlarmCommandsDel( int AlarmCommandsID)
        {
            SqlCommand oComm = null;
            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "AlarmCommandsDel";

            oComm.Parameters.Add("@AlarmCommandsID", SqlDbType.Int).Value = AlarmCommandsID;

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
