using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;
using Landscape.DB.DAL;
using Landscape.DB.Utility;

namespace Landscape.DB.BLL
{
    public class DeviceType_BLL : BLLBase
    {
        private DeviceType_DAL ItemDAL;

        public SqlTransaction BeginTran() { return ItemDAL.BeginTran(); }
        public SqlTransaction GetTran() { return ItemDAL.GetTran(); }
        public bool SetTran(SqlTransaction tran) { return ItemDAL.SetTran(tran); }
        public bool CommitTran() { return ItemDAL.CommitTran(); }
        public bool RollbackTran() { return ItemDAL.RollbackTran(); }
        public void CloseConnection() { ItemDAL.CloseConnection(); }

        public DeviceType_BLL()
        {
            ItemDAL = new DeviceType_DAL();
        }

        public List<DeviceType> DeviceTypeGet(int DeviceTypeID, int PageNumber, int PageSize, String DeviceTypeName)
        {
            DeviceType _Item = default(DeviceType);
            List<DeviceType> Lista = new List<DeviceType>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.DeviceTypeGet(DeviceTypeID, PageNumber, PageSize, DeviceTypeName);
                while (oReader.Read())
                {
                    _Item = new DeviceType();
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

        public List<DeviceType> StatValueDeviceTypeGet()
        {
            DeviceType _Item = default(DeviceType);
            List<DeviceType> Lista = new List<DeviceType>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.StatValueDeviceTypeGet();
                while (oReader.Read())
                {
                    _Item = new DeviceType();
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

        public List<DeviceType> DeviceTypeGet()
        {
            DeviceType _Item = default(DeviceType);
            List<DeviceType> Lista = new List<DeviceType>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.StatValueDeviceTypeGet();
                while (oReader.Read())
                {
                    _Item = new DeviceType();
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

        public int DeviceTypeUpd(DeviceType Item)
        {
            return ItemDAL.DeviceTypeUpd(Item);
        }

        public int DeviceTypeDel(int DeviceTypeID)
        {
            return ItemDAL.DeviceTypeDel(DeviceTypeID);
        }

        DeviceType PopulateFromReader(SqlDataReader dr)
        {
            DeviceType Item = new DeviceType();
            Item.DeviceTypeID = Util.NullNumberToZero(dr["DeviceTypeID"]);
            Item.DeviceTypeName = Util.NullStringToEmpty(dr["DeviceTypeName"]);
            Item.DeviceTypeDescr = Util.NullStringToEmpty(dr["DeviceTypeDescr"]);
            Item.DeviceTypeIconID = Util.NullNumberToZero(dr["DeviceTypeIconID"]);
            Item.DeviceTypeImgIconID = Util.NullNumberToZero(dr["DeviceTypeImgIconID"]);
            Item.DeviceTypeDeviceClassID = Util.NullNumberToZero(dr["DeviceTypeDeviceClassID"]);
            Item.DevicePageUrl = Util.NullStringToEmpty(dr["DevicePageUrl"]);

            if (Util.ColumnExists(dr, "TotalCount"))
                Item.TotalCount = Util.NullNumberToZero(dr["TotalCount"]);

            if (Util.ColumnExists(dr, "TotalPages"))
                Item.TotalPages = Util.NullNumberToZero(dr["TotalPages"]);

            return Item;
        }
    }
}
