using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;
using Landscape.DB.DAL;
using Landscape.DB.Utility;

namespace Landscape.DB.BLL
{
    public class MultiAttribState_BLL : BLLBase
    {
        private MultiAttribState_DAL ItemDAL;

        public SqlTransaction BeginTran() { return ItemDAL.BeginTran(); }
        public SqlTransaction GetTran() { return ItemDAL.GetTran(); }
        public bool SetTran(SqlTransaction tran) { return ItemDAL.SetTran(tran); }
        public bool CommitTran() { return ItemDAL.CommitTran(); }
        public bool RollbackTran() { return ItemDAL.RollbackTran(); }
        public void CloseConnection() { ItemDAL.CloseConnection(); }

        public MultiAttribState_BLL()
        {
            ItemDAL = new MultiAttribState_DAL();
        }

        public List<MultiAttribState> MultiAttribStateGet(int MultiAttribStateID, int MultiAttribID, int IconID, int PageNumber, int PageSize, String MultiAttribStateName, String MultiAttribName)
        {
            MultiAttribState _Item = default(MultiAttribState);
            List<MultiAttribState> Lista = new List<MultiAttribState>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.MultiAttribStateGet(MultiAttribStateID, MultiAttribID, IconID, PageNumber, PageSize, MultiAttribStateName, MultiAttribName);
                while (oReader.Read())
                {
                    _Item = new MultiAttribState();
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

        public int MultiAttribStateUpd(MultiAttribState Item)
        {
            return ItemDAL.MultiAttribStateUpd(Item);
        }

        public int MultiAttribStateDel(int MultiAttribStateID)
        {
            return ItemDAL.MultiAttribStateDel(MultiAttribStateID);
        }

        MultiAttribState PopulateFromReader(SqlDataReader dr)
        {
            MultiAttribState Item = new MultiAttribState();
            Item.MultiAttribStateID = Util.NullNumberToZero(dr["MultiAttribStateID"]);
            Item.MultiAttribStateName = Util.NullStringToEmpty(dr["MultiAttribStateName"]);
            Item.MultiAttribName = Util.NullStringToEmpty(dr["MultiAttribName"]);
            Item.MultiAttribStateDescr = Util.NullStringToEmpty(dr["MultiAttribStateDescr"]);
            Item.MultiAttribStateMultiAttribID = Util.NullNumberToZero(dr["MultiAttribStateMultiAttribID"]);
            Item.MultiAttribStatePriorityID = Util.NullNumberToZero(dr["MultiAttribStatePriorityID"]);
            Item.MultiAttribStateColorText = Util.NullStringToEmpty(dr["MultiAttribStateColorText"]);
            Item.MultiAttribStateColorBg = Util.NullStringToEmpty(dr["MultiAttribStateColorBg"]);
            Item.MultiAttribStateColorMarker = Util.NullStringToEmpty(dr["MultiAttribStateColorMarker"]);
            Item.MultiAttribStateIconID = Util.NullNumberToZero(dr["MultiAttribStateIconID"]);
            Item.MultiAttribStateToChildren = Util.NullBooleanToFalse(dr["MultiAttribStateToChildren"]);
            Item.MultiAttribStateNoHide = Util.NullBooleanToFalse(dr["MultiAttribStateNoHide"]);
            Item.StatePriorityName = Util.NullStringToEmpty(dr["StatePriorityName"]);
            Item.AttribID = Util.NullNumberToZero(dr["AttribID"]);
            Item.TotalCount = Util.NullNumberToZero(dr["TotalCount"]);
            Item.TotalPages = Util.NullNumberToZero(dr["TotalPages"]);
            return Item;
        }
    }
}
