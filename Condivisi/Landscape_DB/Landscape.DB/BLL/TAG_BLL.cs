using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;
using Landscape.DB.DAL;
using Landscape.DB.Utility;

namespace Landscape.DB.BLL
{
    public class Tag_BLL : BLLBase
    {
        private Tag_DAL ItemDAL;

        public SqlTransaction BeginTran() { return ItemDAL.BeginTran(); }
        public SqlTransaction GetTran() { return ItemDAL.GetTran(); }
        public bool SetTran(SqlTransaction tran) { return ItemDAL.SetTran(tran); }
        public bool CommitTran() { return ItemDAL.CommitTran(); }
        public bool RollbackTran() { return ItemDAL.RollbackTran(); }
        public void CloseConnection() { ItemDAL.CloseConnection(); }

        public Tag_BLL()
        {
            ItemDAL = new Tag_DAL();
        }

        public List<Tag> TagGet(int TagID, int PageNumber, int PageSize, String TagName)
        {
            Tag _Item = default(Tag);
            List<Tag> Lista = new List<Tag>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.TagGet(TagID, PageNumber, PageSize, TagName);
                while (oReader.Read())
                {
                    _Item = new Tag();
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

        public int TagUpd(Tag Item)
        {
            return ItemDAL.TagUpd(Item);
        }

        public int TagDel(int TagID)
        {
            return ItemDAL.TagDel(TagID);
        }

        Tag PopulateFromReader(SqlDataReader dr)
        {
            Tag Item = new Tag();
            Item.TagID = Util.NullNumberToZero(dr["TagID"]);
            Item.TagName = Util.NullStringToEmpty(dr["TagName"]);
            Item.TagDescr = Util.NullStringToEmpty(dr["TagDescr"]);
            Item.TagDeviceTypeID = Util.NullNumberToZero(dr["TagDeviceTypeID"]);
            Item.DeviceTypeName = Util.NullStringToEmpty(dr["DeviceTypeName"]);
            Item.TotalCount = Util.NullNumberToZero(dr["TotalCount"]);
            Item.TotalPages = Util.NullNumberToZero(dr["TotalPages"]);
            return Item;
        }
    }
}
