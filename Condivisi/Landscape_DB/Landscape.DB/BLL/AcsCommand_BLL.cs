using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;
using Landscape.DB.DAL;
using Landscape.DB.Utility;

namespace Landscape.DB.BLL
{
    public class AcsCommand_BLL : BLLBase
    {
        private AcsCommand_DAL ItemDAL;

        public SqlTransaction BeginTran() { return ItemDAL.BeginTran(); }
        public SqlTransaction GetTran() { return ItemDAL.GetTran(); }
        public bool SetTran(SqlTransaction tran) { return ItemDAL.SetTran(tran); }
        public bool CommitTran() { return ItemDAL.CommitTran(); }
        public bool RollbackTran() { return ItemDAL.RollbackTran(); }
        public void CloseConnection() { ItemDAL.CloseConnection(); }

        public AcsCommand_BLL()
        {
            ItemDAL = new AcsCommand_DAL();
        }

        public List<AcsCommand> AcsCommandGet()
        {
            AcsCommand _Item = default(AcsCommand);
            List<AcsCommand> Lista = new List<AcsCommand>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.AcsCommandGet();
                while (oReader.Read())
                {
                    _Item = new AcsCommand();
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

        public int AcsCommandDel(int AcsCommandID)
        {
            return ItemDAL.AcsCommandDel(AcsCommandID);
        }

        public void AcsCommandsUpd()
        {
            ItemDAL.AcsCommandsUpd();
        }

        AcsCommand PopulateFromReader(SqlDataReader dr)
        {
            AcsCommand Item = new AcsCommand();
            Item.AcsCommandID = Util.NullNumberToZero(dr["AcsCommandID"]);
            Item.AcsCommandDate = Util.NullDateTimeToMin(dr["AcsCommandDate"]);
            Item.AcsCommandStartDate = Util.NullDateTimeToDBNull(dr["AcsCommandStartDate"]);
            Item.AcsCommandEndDate = Util.NullDateTimeToDBNull(dr["AcsCommandEndDate"]);
            Item.DeviceID = Util.NullNumberToZero(dr["DeviceID"]);
            Item.DeviceParentID = Util.NullNumberToZero(dr["DeviceParentID"]);
            Item.DeviceName = Util.NullStringToEmpty(dr["DeviceName"]);
            Item.PmlDeviceID = Util.NullNumberToZero(dr["PmlDeviceID"]);
            Item.DeviceHardwareID = Util.NullStringToEmpty(dr["DeviceHardwareID"]);
            Item.AcsCommandTypeID = Util.NullNumberToZero(dr["AcsCommandTypeID"]);
            Item.AcsCommandTypeName = Util.NullStringToEmpty(dr["AcsCommandTypeName"]);
            Item.AcsBadgeID = Util.NullNumberToZero(dr["AcsBadgeID"]);
            Item.AcsBadgeCode = Util.NullStringToEmpty(dr["AcsBadgeCode"]);
            Item.AcsBadgeTypeID = Util.NullNumberToZero(dr["AcsBadgeTypeID"]);
            return Item;
        }
    }
}
