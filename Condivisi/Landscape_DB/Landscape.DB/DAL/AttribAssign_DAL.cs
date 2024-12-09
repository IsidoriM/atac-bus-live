using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;

namespace Landscape.DB.DAL
{
    public class AttribAssign_DAL : DALBase
    {
        public AttribAssign_DAL()
        {
        }

        public SqlDataReader AttribAssignGet(int AttribAssignID, int PageNumber, int PageSize, String AttribName, String DeviceTypeName, String DeviceModelName)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "AttribAssignGet";
                oComm.Parameters.Add("@AttribAssignID", SqlDbType.Int).Value = AttribAssignID;
                oComm.Parameters.Add("@PageNumber", SqlDbType.Int).Value = PageNumber;
                oComm.Parameters.Add("@PageSize", SqlDbType.Int).Value = PageSize;
                oComm.Parameters.Add("@AttribName", SqlDbType.VarChar).Value = AttribName;
                oComm.Parameters.Add("@DeviceTypeName", SqlDbType.VarChar).Value = DeviceTypeName;
                oComm.Parameters.Add("@DeviceModelName", SqlDbType.VarChar).Value = DeviceModelName;
                oReader = oComm.ExecuteReader();
                return oReader;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public SqlDataReader AttribAssignDeviceModelGet(int DeviceModelID, int HidePML)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "AttribAssignDeviceModelGet";
                oComm.Parameters.Add("@DeviceModelID", SqlDbType.Int).Value = DeviceModelID;
                oComm.Parameters.Add("@HidePML", SqlDbType.Bit).Value = HidePML;
                oReader = oComm.ExecuteReader();
                return oReader;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public SqlDataReader AttribAssignDeviceTypeGet(int DeviceTypeID, int HidePML)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "AttribAssignDeviceTypeGet";
                oComm.Parameters.Add("@DeviceTypeID", SqlDbType.Int).Value = DeviceTypeID;
                oComm.Parameters.Add("@HidePML", SqlDbType.Bit).Value = HidePML;
                oReader = oComm.ExecuteReader();
                return oReader;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public int AttribAssignUpd(AttribAssign Item)
        {
            SqlCommand oComm = null;

            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "AttribAssignUpd";

            oComm.Parameters.Add("@AttribAssignID", SqlDbType.Int).Value = Item.AttribAssignID;
            oComm.Parameters.Add("@AttribAssignAttribID", SqlDbType.Int).Value = Item.AttribAssignAttribID;

            if (Item.AttribAssignDeviceModelID > 0)
                oComm.Parameters.Add("@AttribAssignDeviceModelID", SqlDbType.Int).Value = Item.AttribAssignDeviceModelID;

            if (Item.AttribAssignDeviceTypeID > 0)
                oComm.Parameters.Add("@AttribAssignDeviceTypeID", SqlDbType.Int).Value = Item.AttribAssignDeviceTypeID;

            oComm.Parameters.Add("@AttribAssignValueMandatory", SqlDbType.Int).Value = Item.AttribAssignValueMandatory;
            oComm.Parameters.Add("@AttribAssignToolTip", SqlDbType.Bit).Value = Item.AttribAssignToolTip;
            oComm.Parameters.Add("@AttribAssignToolTipOrder", SqlDbType.Int).Value = Item.AttribAssignToolTipOrder;
            oComm.Parameters.Add("@AttribAssignValueNullable", SqlDbType.Int).Value = Item.AttribAssignValueNullable;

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

        public int AttribAssignDel(int AttribAssignID)
        {
            SqlCommand oComm = null;
            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "AttribAssignDel";
            oComm.Parameters.Add("@AttribAssignID", SqlDbType.Int).Value = AttribAssignID;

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
