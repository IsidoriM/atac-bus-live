using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;
using Landscape.DB.DAL;
using Landscape.DB.Utility;

namespace Landscape.DB.BLL
{
    public class PatrolView_BLL : BLLBase
    {
        private PatrolView_DAL ItemDAL;

        public SqlTransaction BeginTran() { return ItemDAL.BeginTran(); }
        public SqlTransaction GetTran() { return ItemDAL.GetTran(); }
        public bool SetTran(SqlTransaction tran) { return ItemDAL.SetTran(tran); }
        public bool CommitTran() { return ItemDAL.CommitTran(); }
        public bool RollbackTran() { return ItemDAL.RollbackTran(); }
        public void CloseConnection() { ItemDAL.CloseConnection(); }

        public PatrolView_BLL()
        {
            ItemDAL = new PatrolView_DAL();
        }

        public List<PatrolView> PatrolViewGet(int PatrolID)
        {
            PatrolView _Item = default(PatrolView);
            List<PatrolView> Lista = new List<PatrolView>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.PatrolViewGet(PatrolID);
                while (oReader.Read())
                {
                    _Item = new PatrolView();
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

        public int PatrolViewUpd(PatrolView Item)
        {
            return ItemDAL.PatrolViewUpd(Item);
        }

        public int PatrolViewDel(int PatrolViewID)
        {
            return ItemDAL.PatrolViewDel(PatrolViewID);
        }

        public int PatrolViewSwp(int PatrolViewID1, int PatrolViewID2,
                                    int PatrolViewOrder1, int PatrolViewOrder2)
        {
            return ItemDAL.PatrolViewSwp(PatrolViewID1, PatrolViewID2,
                                        PatrolViewOrder1, PatrolViewOrder2);
        }

        PatrolView PopulateFromReader(SqlDataReader dr)
        {
            PatrolView Item = new PatrolView();
            Item.PatrolViewID = Util.NullNumberToZero(dr["PatrolViewID"]);
            Item.PatrolID = Util.NullNumberToZero(dr["PatrolID"]);
            Item.CamDeviceID = Util.NullNumberToZero(dr["CamDeviceID"]);
            Item.ViewID = Util.NullNumberToZero(dr["ViewID"]);
            Item.ViewOrder = Util.NullNumberToZero(dr["ViewOrder"]);
            Item.ObjName = Util.NullStringToEmpty(dr["ObjName"]);
            return Item;
        }
    }
}
