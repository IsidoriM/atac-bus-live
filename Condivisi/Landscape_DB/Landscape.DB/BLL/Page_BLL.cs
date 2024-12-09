using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;
using Landscape.DB.DAL;
using Landscape.DB.Utility;

namespace Landscape.DB.BLL
{
    public class Page_BLL : BLLBase
    {
        private Page_DAL ItemDAL;

        public SqlTransaction BeginTran() { return ItemDAL.BeginTran(); }
        public SqlTransaction GetTran() { return ItemDAL.GetTran(); }
        public bool SetTran(SqlTransaction tran) { return ItemDAL.SetTran(tran); }
        public bool CommitTran() { return ItemDAL.CommitTran(); }
        public bool RollbackTran() { return ItemDAL.RollbackTran(); }
        public void CloseConnection() { ItemDAL.CloseConnection(); }

        public Page_BLL()
        {
            ItemDAL = new Page_DAL();
        }

        public List<Page> PageGet(int PageID, int DeviceID, int LocationID, int PageNumber, int PageSize)
        {
            Page _Item = default(Page);
            List<Page> Lista = new List<Page>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.PageGet(PageID, DeviceID, LocationID, PageNumber, PageSize);
                while (oReader.Read())
                {
                    _Item = new Page();
                    _Item = PopulateFromReader(oReader);
                    Lista.Add(_Item);
                }
                oReader.Close();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Lista;
        }

        public List<StatusDevice> PageDeviceNavGet(int DeviceID, bool SameModel, int UserID, int TenantID)
        {
            StatusDevice _Item = default(StatusDevice);
            List<StatusDevice> Lista = new List<StatusDevice>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.PageDeviceNavGet(DeviceID, SameModel, UserID, TenantID);
                while (oReader.Read())
                {
                    _Item = PopulateFromReaderDevice(oReader);
                    Lista.Add(_Item);
                }
                oReader.Close();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Lista;
        }

        public List<int> PageLocationGet(int PageID)
        {
            int _Item = default(int);
            List<int> Lista = new List<int>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.PageLocationGet(PageID);
                while (oReader.Read())
                {
                    _Item = PopulateFromReaderLocation(oReader);
                    Lista.Add(_Item);
                }
                oReader.Close();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Lista;
        }

        public int PageUpd(Page Item)
        {
            return ItemDAL.PageUpd(Item);
        }

        public int PageDel(int PageID)
        {
            return ItemDAL.PageDel(PageID);
        }

        Page PopulateFromReader(SqlDataReader dr)
        {
            Page Item = new Page();
            Item.PageID = Util.NullNumberToZero(dr["PageID"]);
            Item.PageName = Util.NullStringToEmpty(dr["PageName"]);
            Item.PageDescr = Util.NullStringToEmpty(dr["PageDescr"]);
            Item.PageDeviceModelID = Util.NullNumberToZero(dr["PageDeviceModelID"]);
            Item.PageDeviceTypeID = Util.NullNumberToZero(dr["PageDeviceTypeID"]);
            Item.PageDeviceID = Util.NullNumberToZero(dr["PageDeviceID"]);
            Item.PageTestDeviceID = Util.NullNumberToZero(dr["PageTestDeviceID"]);
            Item.TotalCount = Util.NullNumberToZero(dr["TotalCount"]);
            Item.TotalPages = Util.NullNumberToZero(dr["TotalPages"]);
            Item.PageScrollX = Util.NullNumberToZero(dr["PageScrollX"]);
            Item.PageScrollY = Util.NullNumberToZero(dr["PageScrollY"]);
            Item.PageLayout = Util.NullNumberToZero(dr["PageLayout"]);
            Item.PageGetParent = Util.NullBooleanToFalse(dr["PageGetParent"]);
            return Item;
        }

        StatusDevice PopulateFromReaderDevice(SqlDataReader dr)
        {
            StatusDevice Item = new StatusDevice();
            Item.DeviceID = Util.NullNumberToZero(dr["DeviceID"]);
            Item.DeviceName = Util.NullStringToEmpty(dr["DeviceName"]);
            Item.DevicePageUrl = Util.NullStringToEmpty(dr["DevicePageUrl"]);
            Item.LocationID = Util.NullNumberToZero(dr["DeviceLocationID"]);
            Item.DeviceSubLocationID = Util.NullNumberToZero(dr["DeviceSubLocationID"]);
            Item.DeviceTypeID = Util.NullNumberToZero(dr["DeviceModelDeviceTypeID"]);
            return Item;
        }

        int PopulateFromReaderLocation(SqlDataReader dr)
        {
            return Util.NullNumberToZero(dr["LocationID"]);
        }
    }
}
