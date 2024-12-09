using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;
using Landscape.DB.DAL;
using Landscape.DB.Utility;

namespace Landscape.DB.BLL
{
    public class CamRecState_BLL : BLLBase
    {
        private CamRecState_DAL ItemDAL;

        public SqlTransaction BeginTran() { return ItemDAL.BeginTran(); }
        public SqlTransaction GetTran() { return ItemDAL.GetTran(); }
        public bool SetTran(SqlTransaction tran) { return ItemDAL.SetTran(tran); }
        public bool CommitTran() { return ItemDAL.CommitTran(); }
        public bool RollbackTran() { return ItemDAL.RollbackTran(); }
        public void CloseConnection() { ItemDAL.CloseConnection(); }

        public CamRecState_BLL()
        {
            ItemDAL = new CamRecState_DAL();
        }

        public List<CamRecState> CamRecStateGet()
        {
            CamRecState _Item = default(CamRecState);
            List<CamRecState> Lista = new List<CamRecState>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.CamRecStateGet();
                while (oReader.Read())
                {
                    _Item = new CamRecState();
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

        CamRecState PopulateFromReader(SqlDataReader dr)
        {
            CamRecState Item = new CamRecState();
            Item.CamRecStateMultiAttribStateID = Util.NullNumberToZero(dr["CamRecStateMultiAttribStateID"]);
            Item.CamRecStatePostTimeSec = Util.NullNumberToZero(dr["CamRecStatePostTimeSec"]);
            Item.CamRecStatePreTimeSec = Util.NullNumberToZero(dr["CamRecStatePreTimeSec"]);
            return Item;
        }
    }
}
