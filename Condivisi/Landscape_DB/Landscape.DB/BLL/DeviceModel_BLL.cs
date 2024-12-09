using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;
using Landscape.DB.DAL;
using Landscape.DB.Utility;

namespace Landscape.DB.BLL
{
    public class DeviceModel_BLL : BLLBase
    {
        private DeviceModel_DAL ItemDAL;

        public SqlTransaction BeginTran() { return ItemDAL.BeginTran(); }
        public SqlTransaction GetTran() { return ItemDAL.GetTran(); }
        public bool SetTran(SqlTransaction tran) { return ItemDAL.SetTran(tran); }
        public bool CommitTran() { return ItemDAL.CommitTran(); }
        public bool RollbackTran() { return ItemDAL.RollbackTran(); }
        public void CloseConnection() { ItemDAL.CloseConnection(); }

        public DeviceModel_BLL()
        {
            ItemDAL = new DeviceModel_DAL();
        }

        public List<DeviceModel> DeviceModelGet(int DeviceModelID, int PageNumber, int PageSize, String DeviceModelName)
        {
            DeviceModel _Item = default(DeviceModel);
            List<DeviceModel> Lista = new List<DeviceModel>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.DeviceModelGet(DeviceModelID, PageNumber, PageSize, DeviceModelName);
                while (oReader.Read())
                {
                    _Item = new DeviceModel();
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

        public List<DeviceModel> StatValueDeviceModelGet()
        {
            DeviceModel _Item = default(DeviceModel);
            List<DeviceModel> Lista = new List<DeviceModel>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.StatValueDeviceModelGet();
                while (oReader.Read())
                {
                    _Item = new DeviceModel();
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

        public int DeviceModelUpd(DeviceModel Item)
        {
            return ItemDAL.DeviceModelUpd(Item);
        }

        public int DeviceModelDel(int DeviceModelID)
        {
            return ItemDAL.DeviceModelDel(DeviceModelID);
        }

        DeviceModel PopulateFromReader(SqlDataReader dr)
        {
            DeviceModel Item = new DeviceModel();
            Item.DeviceModelID = Util.NullNumberToZero(dr["DeviceModelID"]);
            Item.DeviceModelName = Util.NullStringToEmpty(dr["DeviceModelName"]);
            Item.DeviceModelDescr = Util.NullStringToEmpty(dr["DeviceModelDescr"]);
            Item.DeviceModelDeviceBrandID = Util.NullNumberToZero(dr["DeviceModelDeviceBrandID"]);
            Item.DeviceModelDeviceTypeID = Util.NullNumberToZero(dr["DeviceModelDeviceTypeID"]);
            Item.DeviceTypeName = Util.NullStringToEmpty(dr["DeviceTypeName"]);
            Item.DeviceModelImgIconID = Util.NullNumberToZero(dr["DeviceModelImgIconID"]);

            if (Util.ColumnExists(dr, "TotalCount"))
                Item.TotalCount = Util.NullNumberToZero(dr["TotalCount"]);

            if (Util.ColumnExists(dr, "TotalPages"))
                Item.TotalPages = Util.NullNumberToZero(dr["TotalPages"]);

            return Item;
        }
    }
}
