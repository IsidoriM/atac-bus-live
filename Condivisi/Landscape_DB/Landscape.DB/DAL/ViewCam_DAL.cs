using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;

namespace Landscape.DB.DAL
{
    public class ViewCam_DAL : DALBase
    {
        public ViewCam_DAL()
        {
        }

        public SqlDataReader ViewCamGet(int ViewID)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "ViewCamGet";
                oComm.Parameters.Add("@ViewID", SqlDbType.Int).Value = ViewID;
                oReader = oComm.ExecuteReader();
                return oReader;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public int ViewCamUpd(ViewCam Item)
        {
            SqlCommand oComm = null;

            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "ViewCamUpd";

            if (Item.ViewCamID > 0)
                oComm.Parameters.Add("@ViewCamID", SqlDbType.Int).Value = Item.ViewCamID;

            oComm.Parameters.Add("@ViewCamViewID", SqlDbType.Int).Value = Item.ViewCamViewID;
            oComm.Parameters.Add("@ViewCamViewLayoutRectID", SqlDbType.Int).Value = Item.ViewCamViewLayoutRectID;
            oComm.Parameters.Add("@ViewCamCamDeviceID", SqlDbType.Int).Value = Item.ViewCamCamDeviceID;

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

        public int ViewCamDel(int ViewCamID)
        {
            SqlCommand oComm = null;
            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "ViewCamDel";
            oComm.Parameters.Add("@ViewCamID", SqlDbType.Int).Value = ViewCamID;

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
