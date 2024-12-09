using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;
using Landscape.DB.DAL;
using Landscape.DB.Utility;

namespace Landscape.DB.BLL
{
    public class CommandType_BLL : BLLBase
    {
        private CommandType_DAL ItemDAL;

        public SqlTransaction BeginTran() { return ItemDAL.BeginTran(); }
        public SqlTransaction GetTran() { return ItemDAL.GetTran(); }
        public bool SetTran(SqlTransaction tran) { return ItemDAL.SetTran(tran); }
        public bool CommitTran() { return ItemDAL.CommitTran(); }
        public bool RollbackTran() { return ItemDAL.RollbackTran(); }
        public void CloseConnection() { ItemDAL.CloseConnection(); }

        public CommandType_BLL()
        {
            ItemDAL = new CommandType_DAL();
        }

        public List<DML.CommandType> CommandTypeGet(int CommandTypeID, int PageNumber, int PageSize, String CommandTypeName)
        {
            DML.CommandType _Item = default(DML.CommandType);
            List<DML.CommandType> Lista = new List<DML.CommandType>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.CommandTypeGet(CommandTypeID, PageNumber, PageSize, CommandTypeName);
                while (oReader.Read())
                {
                    _Item = new DML.CommandType();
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

        public int CommandTypeUpd(DML.CommandType Item)
        {
            return ItemDAL.CommandTypeUpd(Item);
        }

        public int CommandTypeDel(int CommandTypeID)
        {
            return ItemDAL.CommandTypeDel(CommandTypeID);
        }

        DML.CommandType PopulateFromReader(SqlDataReader dr)
        {
            DML.CommandType Item = new DML.CommandType();
            Item.CommandTypeID = Util.NullNumberToZero(dr["CommandTypeID"]);
            Item.CommandTypeName = Util.NullStringToEmpty(dr["CommandTypeName"]);
            Item.CommandTypeDescr = Util.NullStringToEmpty(dr["CommandTypeDescr"]);
            Item.TotalCount = Util.NullNumberToZero(dr["TotalCount"]);
            Item.TotalPages = Util.NullNumberToZero(dr["TotalPages"]);
            return Item;
        }
    }
}
