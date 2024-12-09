using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;
using Landscape.DB.DAL;
using Landscape.DB.Utility;

namespace Landscape.DB.BLL
{
    public class Sked_BLL : BLLBase
    {
        private Sked_DAL ItemDAL;

        public SqlTransaction BeginTran() { return ItemDAL.BeginTran(); }
        public SqlTransaction GetTran() { return ItemDAL.GetTran(); }
        public bool SetTran(SqlTransaction tran) { return ItemDAL.SetTran(tran); }
        public bool CommitTran() { return ItemDAL.CommitTran(); }
        public bool RollbackTran() { return ItemDAL.RollbackTran(); }
        public void CloseConnection() { ItemDAL.CloseConnection(); }

        public List<SkedCurrentAction> SkedExec()
        {
            SkedCurrentAction _Item = default(SkedCurrentAction);
            List<SkedCurrentAction> Lista = new List<SkedCurrentAction>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.SkedExec();
                while (oReader.Read())
                {
                    _Item = new SkedCurrentAction();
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

        public Sked_BLL()
        {
            ItemDAL = new Sked_DAL();
        }

        public int SkedUpd(Sked Item)
        {
            return ItemDAL.SkedUpd(Item);
        }

        public int SkedDel(int SkedID, DateTime? SkedDate)
        {
            return ItemDAL.SkedDel(SkedID, SkedDate);
        }

        public int SkedDone(int SkedID)
        {
            return ItemDAL.SkedDone(SkedID);
        }

        SkedCurrentAction PopulateFromReader(SqlDataReader dr)
        {
            SkedCurrentAction Item = new SkedCurrentAction();
            Item.SkedID = Util.NullNumberToZero(dr["SkedID"]);
            Item.SkedActionID = Util.NullNumberToZero(dr["SkedActionID"]);
            Item.SkedActionCommandTypeID = Util.NullNumberToZero(dr["SkedActionCommandTypeID"]);
            Item.SkedActionDeviceID = Util.NullNumberToZero(dr["SkedActionDeviceID"]);
            return Item;
        }
    }
}
