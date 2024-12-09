using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;
using Landscape.DB.DAL;
using Landscape.DB.Utility;

namespace Landscape.DB.BLL
{
    public class SkedAction_BLL : BLLBase
    {
        private SkedAction_DAL ItemDAL;

        public SqlTransaction BeginTran() { return ItemDAL.BeginTran(); }
        public SqlTransaction GetTran() { return ItemDAL.GetTran(); }
        public bool SetTran(SqlTransaction tran) { return ItemDAL.SetTran(tran); }
        public bool CommitTran() { return ItemDAL.CommitTran(); }
        public bool RollbackTran() { return ItemDAL.RollbackTran(); }
        public void CloseConnection() { ItemDAL.CloseConnection(); }

        public SkedAction_BLL()
        {
            ItemDAL = new SkedAction_DAL();
        }

        public List<SkedAction> SkedActionGet(int SkedActionID, int SkedActionJobID, int PageNumber, int PageSize)
        {
            SkedAction _Item = default(SkedAction);
            List<SkedAction> Lista = new List<SkedAction>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.SkedActionGet(SkedActionID, SkedActionJobID, PageNumber, PageSize);
                while (oReader.Read())
                {
                    _Item = new SkedAction();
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

        public int SkedActionUpd(SkedAction Item)
        {
            return ItemDAL.SkedActionUpd(Item);
        }

        public int SkedActionDel(int SkedActionID)
        {
            return ItemDAL.SkedActionDel(SkedActionID);
        }

        SkedAction PopulateFromReader(SqlDataReader dr)
        {
            SkedAction Item = new SkedAction();
            Item.SkedActionID = Util.NullNumberToZero(dr["SkedActionID"]);
            Item.SkedActionJobID = Util.NullNumberToZero(dr["SkedActionJobID"]);
            Item.SkedActionDeviceID = Util.NullNumberToZero(dr["SkedActionDeviceID"]);
            Item.DeviceName = Util.NullStringToEmpty(dr["DeviceName"]);
            Item.CommandTypeName = Util.NullStringToEmpty(dr["CommandTypeName"]);
            Item.SkedActionDescr = Util.NullStringToEmpty(dr["SkedActionDescr"]);
            Item.SkedActionCommandTypeID = Util.NullNumberToZero(dr["SkedActionCommandTypeID"]);
            Item.SkedActionCommandParams = Util.NullStringToEmpty(dr["SkedActionCommandParams"]);
            return Item;
        }
    }
}
