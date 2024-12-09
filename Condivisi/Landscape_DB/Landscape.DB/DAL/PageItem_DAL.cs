using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;

namespace Landscape.DB.DAL
{
    public class PageItem_DAL : DALBase
    {
        public PageItem_DAL()
        {
        }

        public SqlDataReader PageItemGet(int PageID, int PageItemParentID)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "PageItemGet";
                oComm.Parameters.Add("@PageID", SqlDbType.Int).Value = PageID;

                if (PageItemParentID > 0)
                    oComm.Parameters.Add("@PageItemParentID", SqlDbType.Int).Value = PageItemParentID;

                oReader = oComm.ExecuteReader();
                return oReader;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public int PageItemUpd(PageItem Item)
        {
            SqlCommand oComm = null;

            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "PageItemUpd";

            if (Item.PageItemID > 0)
                oComm.Parameters.Add("@PageItemID", SqlDbType.Int).Value = Item.PageItemID;

            oComm.Parameters.Add("@PageItemName", SqlDbType.VarChar).Value = Item.PageItemName;

            oComm.Parameters.Add("@PageItemPageID", SqlDbType.Int).Value = Item.PageItemPageID;
            oComm.Parameters.Add("@PageItemPageItemTypeID", SqlDbType.Int).Value = Item.PageItemPageItemTypeID;

            if (Item.PageItemParentID > 0)
                oComm.Parameters.Add("@PageItemParentID", SqlDbType.Int).Value = Item.PageItemParentID;

            oComm.Parameters.Add("@PageItemAttribs", SqlDbType.VarChar).Value = Item.PageItemAttribs;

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

        public int PageItemDel(int PageItemID)
        {
            SqlCommand oComm = null;
            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "PageItemDel";
            oComm.Parameters.Add("@PageItemID", SqlDbType.Int).Value = PageItemID;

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
