using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;
using Landscape.DB.DAL;
using Landscape.DB.Utility;

namespace Landscape.DB.BLL
{
    public class ViewLayoutRect_BLL : BLLBase
    {
        private ViewLayoutRect_DAL ItemDAL;

        public SqlTransaction BeginTran() { return ItemDAL.BeginTran(); }
        public SqlTransaction GetTran() { return ItemDAL.GetTran(); }
        public bool SetTran(SqlTransaction tran) { return ItemDAL.SetTran(tran); }
        public bool CommitTran() { return ItemDAL.CommitTran(); }
        public bool RollbackTran() { return ItemDAL.RollbackTran(); }
        public void CloseConnection() { ItemDAL.CloseConnection(); }

        public ViewLayoutRect_BLL()
        {
            ItemDAL = new ViewLayoutRect_DAL();
        }

        public List<ViewLayoutRect> ViewLayoutRectGet(int ViewLayoutRectID)
        {
            ViewLayoutRect _Item = default(ViewLayoutRect);
            List<ViewLayoutRect> Lista = new List<ViewLayoutRect>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.ViewLayoutRectGet(ViewLayoutRectID);
                while (oReader.Read())
                {
                    _Item = new ViewLayoutRect();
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

        //public int ViewLayoutRectUpd(ViewLayoutRect Item)
        //{
        //    return ItemDAL.ViewLayoutRectUpd(Item);
        //}

        //public int ViewLayoutRectDel(int ViewLayoutRectID)
        //{
        //    return ItemDAL.ViewLayoutRectDel(ViewLayoutRectID);
        //}

        ViewLayoutRect PopulateFromReader(SqlDataReader dr)
        {
            ViewLayoutRect Item = new ViewLayoutRect();
            Item.ViewLayoutRectID = Util.NullNumberToZero(dr["ViewLayoutRectID"]);
            Item.ViewLayoutViewLayoutID = Util.NullNumberToZero(dr["ViewLayoutViewLayoutID"]);
            Item.ViewLayoutRectX = (float)Util.NullDecimalToZero(dr["ViewLayoutRectX"]);
            Item.ViewLayoutRectY = (float)Util.NullDecimalToZero(dr["ViewLayoutRectY"]);
            Item.ViewLayoutRectWidth = (float)Util.NullDecimalToZero(dr["ViewLayoutRectWidth"]);
            Item.ViewLayoutRectHeight = (float)Util.NullDecimalToZero(dr["ViewLayoutRectHeight"]);
            return Item;
        }
    }
}
