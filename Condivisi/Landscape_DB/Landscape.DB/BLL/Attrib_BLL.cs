using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;
using Landscape.DB.DAL;
using Landscape.DB.Utility;

namespace Landscape.DB.BLL
{
    public class Attrib_BLL : BLLBase
    {
        private Attrib_DAL ItemDAL;

        public SqlTransaction BeginTran() { return ItemDAL.BeginTran(); }
        public SqlTransaction GetTran() { return ItemDAL.GetTran(); }
        public bool SetTran(SqlTransaction tran) { return ItemDAL.SetTran(tran); }
        public bool CommitTran() { return ItemDAL.CommitTran(); }
        public bool RollbackTran() { return ItemDAL.RollbackTran(); }
        public void CloseConnection() { ItemDAL.CloseConnection(); }

        public Attrib_BLL()
        {
            ItemDAL = new Attrib_DAL();
        }

        public List<Attrib> AttribGet(int AttribID, bool FromPmlOnly, int PageNumber, int PageSize, String AttribName)
        {
            Attrib _Item = default(Attrib);
            List<Attrib> Lista = new List<Attrib>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.AttribGet(AttribID, FromPmlOnly, PageNumber, PageSize, AttribName);
                while (oReader.Read())
                {
                    _Item = new Attrib();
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

        public int AttribUpd(Attrib Item)
        {
            return ItemDAL.AttribUpd(Item);
        }

        public int AttribDel(int AttribID)
        {
            return ItemDAL.AttribDel(AttribID);
        }
       
        Attrib PopulateFromReader(SqlDataReader dr)
        {
            Attrib Item = new Attrib();
            Item.AttribID = Util.NullNumberToZero(dr["AttribID"]);
            Item.AttribName = Util.NullStringToEmpty(dr["AttribName"]);
            Item.AttribDescr = Util.NullStringToEmpty(dr["AttribDescr"]);
            Item.AttribValueTypeID = Util.NullNumberToZero(dr["AttribValueTypeID"]);
            Item.ValueTypeName = Util.NullStringToEmpty(dr["ValueTypeName"]);
            Item.AttribMultiAttribID = Util.NullNumberToZero(dr["AttribMultiAttribID"]);
            Item.AttribValueTextMaxLength = Util.NullNumberToZero(dr["AttribValueTextMaxLength"]);
            Item.AttribFromPML = Util.NullBooleanToFalse(dr["AttribFromPML"]);
            Item.AttribValueStat = Util.NullBooleanToFalse(dr["AttribValueStat"]);
            Item.DataTypeID = Util.NullNumberToZero(dr["DataTypeID"]);
            Item.TotalCount = Util.NullNumberToZero(dr["TotalCount"]);
            Item.TotalPages = Util.NullNumberToZero(dr["TotalPages"]);
            return Item;
        }
    }
}
