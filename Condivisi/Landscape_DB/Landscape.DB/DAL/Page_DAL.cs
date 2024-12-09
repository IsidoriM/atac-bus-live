using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;

namespace Landscape.DB.DAL
{
    public class Page_DAL : DALBase
    {
        public Page_DAL()
        {
        }

        public SqlDataReader PageGet(int PageID, int DeviceID, int LocationID, int PageNumber, int PageSize)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "PageGet";

                if(PageID > 0)
                    oComm.Parameters.Add("@PageID", SqlDbType.Int).Value = PageID;

                if (DeviceID > 0)
                    oComm.Parameters.Add("@DeviceID", SqlDbType.Int).Value = DeviceID;

                if (LocationID > 0)
                    oComm.Parameters.Add("@LocationID", SqlDbType.Int).Value = LocationID;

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

        public SqlDataReader PageDeviceNavGet(int DeviceID, bool SameModel, int UserID, int TenantID)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "PageDeviceNavGet";
                oComm.Parameters.Add("@DeviceID", SqlDbType.Int).Value = DeviceID;
                oComm.Parameters.Add("@TenantID", SqlDbType.Int).Value = TenantID;
                oComm.Parameters.Add("@SameModel", SqlDbType.Int).Value = SameModel;
                oComm.Parameters.Add("@UserID", SqlDbType.Int).Value = UserID;

                oReader = oComm.ExecuteReader();
                return oReader;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public SqlDataReader PageLocationGet(int PageID)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "PageLocationGet";
                oComm.Parameters.Add("@PageID", SqlDbType.Int).Value = PageID;

                oReader = oComm.ExecuteReader();
                return oReader;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        
        public int PageUpd(Page Item)
        {
            SqlCommand oComm = null;

            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "PageUpd";

            if (Item.PageID > 0)
                oComm.Parameters.Add("@PageID", SqlDbType.Int).Value = Item.PageID;

            oComm.Parameters.Add("@PageName", SqlDbType.VarChar).Value = Item.PageName;
            oComm.Parameters.Add("@PageDescr", SqlDbType.VarChar).Value = Item.PageDescr;

            if (Item.PageDeviceModelID>0)
                oComm.Parameters.Add("@PageDeviceModelID", SqlDbType.Int).Value = Item.PageDeviceModelID;

            if (Item.PageDeviceTypeID > 0)
                oComm.Parameters.Add("@PageDeviceTypeID", SqlDbType.Int).Value = Item.PageDeviceTypeID;

            if (Item.PageDeviceID > 0)
                oComm.Parameters.Add("@PageDeviceID", SqlDbType.Int).Value = Item.PageDeviceID;

            if (Item.PageTestDeviceID > 0)
                oComm.Parameters.Add("@PageTestDeviceID", SqlDbType.Int).Value = Item.PageTestDeviceID;

            oComm.Parameters.Add("@PageLocationID", SqlDbType.VarChar).Value = Item.PageLocationID;

            oComm.Parameters.Add("@PageScrollX", SqlDbType.Int).Value = Item.PageScrollX;
            oComm.Parameters.Add("@PageScrollY", SqlDbType.Int).Value = Item.PageScrollY;

            oComm.Parameters.Add("@PageLayout", SqlDbType.Int).Value = Item.PageLayout;
            oComm.Parameters.Add("@PageGetParent", SqlDbType.Int).Value = Item.PageGetParent;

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

        public int PageDel(int PageID)
        {
            SqlCommand oComm = null;
            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "PageDel";
            oComm.Parameters.Add("@PageID", SqlDbType.Int).Value = PageID;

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
