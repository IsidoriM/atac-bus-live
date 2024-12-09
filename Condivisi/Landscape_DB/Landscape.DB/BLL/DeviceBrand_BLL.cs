using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;
using Landscape.DB.DAL;
using Landscape.DB.Utility;

namespace Landscape.DB.BLL
{
    public class DeviceBrand_BLL : BLLBase
    {
        private DeviceBrand_DAL ItemDAL;

        public SqlTransaction BeginTran() { return ItemDAL.BeginTran(); }
        public SqlTransaction GetTran() { return ItemDAL.GetTran(); }
        public bool SetTran(SqlTransaction tran) { return ItemDAL.SetTran(tran); }
        public bool CommitTran() { return ItemDAL.CommitTran(); }
        public bool RollbackTran() { return ItemDAL.RollbackTran(); }
        public void CloseConnection() { ItemDAL.CloseConnection(); }

        public DeviceBrand_BLL()
        {
            ItemDAL = new DeviceBrand_DAL();
        }

        public List<DeviceBrand> DeviceBrandGet(int DeviceBrandID, int PageNumber, int PageSize, String DeviceBrandName)
        {
            DeviceBrand _Item = default(DeviceBrand);
            List<DeviceBrand> Lista = new List<DeviceBrand>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.DeviceBrandGet(DeviceBrandID, PageNumber, PageSize, DeviceBrandName);
                while (oReader.Read())
                {
                    _Item = new DeviceBrand();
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

        public int DeviceBrandUpd(DeviceBrand Item)
        {
            return ItemDAL.DeviceBrandUpd(Item);
        }

        public int DeviceBrandDel(int DeviceBrandID)
        {
            return ItemDAL.DeviceBrandDel(DeviceBrandID);
        }

        DeviceBrand PopulateFromReader(SqlDataReader dr)
        {
            DeviceBrand Item = new DeviceBrand();
            Item.DeviceBrandID = Util.NullNumberToZero(dr["DeviceBrandID"]);
            Item.DeviceBrandName = Util.NullStringToEmpty(dr["DeviceBrandName"]);
            Item.DeviceBrandDescr = Util.NullStringToEmpty(dr["DeviceBrandDescr"]);
            Item.TotalCount = Util.NullNumberToZero(dr["TotalCount"]);
            Item.TotalPages = Util.NullNumberToZero(dr["TotalPages"]);
            return Item;
        }
    }
}
