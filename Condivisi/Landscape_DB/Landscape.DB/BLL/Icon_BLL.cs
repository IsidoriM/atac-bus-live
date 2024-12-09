using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;
using Landscape.DB.DAL;
using Landscape.DB.Utility;

namespace Landscape.DB.BLL
{
    public class Icon_BLL : BLLBase
    {
        private Icon_DAL ItemDAL;

        public SqlTransaction BeginTran() { return ItemDAL.BeginTran(); }
        public SqlTransaction GetTran() { return ItemDAL.GetTran(); }
        public bool SetTran(SqlTransaction tran) { return ItemDAL.SetTran(tran); }
        public bool CommitTran() { return ItemDAL.CommitTran(); }
        public bool RollbackTran() { return ItemDAL.RollbackTran(); }
        public void CloseConnection() { ItemDAL.CloseConnection(); }

        public Icon_BLL()
        {
            ItemDAL = new Icon_DAL();
        }

        public List<Icon> IconGet(int IconID, bool GetImage, int PageNumber, int PageSize, String IconName)
        {
            Icon _Item = default(Icon);
            List<Icon> Lista = new List<Icon>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.IconGet(IconID, PageNumber, PageSize, IconName);
                while (oReader.Read())
                {
                    _Item = new Icon();
                    _Item = PopulateFromReader(oReader, GetImage);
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

        public int IconUpd(Icon Item)
        {
            return ItemDAL.IconUpd(Item);
        }

        public int IconDel(int IconID)
        {
            return ItemDAL.IconDel(IconID);
        }

        Icon PopulateFromReader(SqlDataReader dr, bool GetImage)
        {
            Icon Item = new Icon();
            Item.IconID = Util.NullNumberToZero(dr["IconID"]);
            Item.IconName = Util.NullStringToEmpty(dr["IconName"]);
            Item.IconDescr = Util.NullStringToEmpty(dr["IconDescr"]);
            if (GetImage)
                Item.IconImg = !dr.IsDBNull(dr.GetOrdinal("IconImg")) ? dr.GetSqlBinary(dr.GetOrdinal("IconImg")).Value : null;
            Item.TotalCount = Util.NullNumberToZero(dr["TotalCount"]);
            Item.TotalPages = Util.NullNumberToZero(dr["TotalPages"]);
            return Item;
        }
    }
}
