using Landscape.DB.DAL;
using Landscape.DB.DML;
using Landscape.DB.Utility;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace Landscape.DB.BLL
{
    public class LogOperator_BLL : BLLBase
    {
        private LogOperator_DAL ItemDAL;

        public SqlTransaction BeginTran() { return ItemDAL.BeginTran(); }
        public SqlTransaction GetTran() { return ItemDAL.GetTran(); }
        public bool SetTran(SqlTransaction tran) { return ItemDAL.SetTran(tran); }
        public bool CommitTran() { return ItemDAL.CommitTran(); }
        public bool RollbackTran() { return ItemDAL.RollbackTran(); }
        public void CloseConnection() { ItemDAL.CloseConnection(); }

        public LogOperator_BLL()
        {
            ItemDAL = new LogOperator_DAL();
        }

        //public List<LogOperator> LogOperatorGet(int TenantID, int AcsBadgeID, string AcsBadgeCode, string AcsBadgeSN, int AcsBadgeTypeID, string AcsBadgeTypeName, int PageNumber, int PageSize)
        //{
        //    AcsBadge _Item = default(AcsBadge);
        //    List<AcsBadge> Lista = new List<AcsBadge>();
        //    SqlDataReader oReader;

        //    try
        //    {
        //        oReader = ItemDAL.AcsBadgeGet(TenantID, AcsBadgeID, AcsBadgeCode, AcsBadgeSN, AcsBadgeTypeID, AcsBadgeTypeName, PageNumber, PageSize);
        //        while (oReader.Read())
        //        {
        //            _Item = new AcsBadge();
        //            _Item = PopulateFromReader(oReader);
        //            Lista.Add(_Item);
        //        }
        //        oReader.Close();
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //    return Lista;
        //}
        public List<LogOperator> LogOperatorGet(int UserID,
                                            int TenantID,
                                            LogOperatorGetParam Params)
        {
            LogOperator _Item = default(LogOperator);
            List<LogOperator> Lista = new List<LogOperator>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.LogOperatorGet(UserID, TenantID, Params);
                while (oReader.Read())
                {
                    _Item = new LogOperator();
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
        public List<LogOperator> LogOperatorTenantGet(int UserID,
                                            int TenantID,
                                            LogOperatorGetParam Params)
        {
            LogOperator _Item = default(LogOperator);
            List<LogOperator> Lista = new List<LogOperator>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.LogOperatorTenantGet(UserID, TenantID, Params);
                while (oReader.Read())
                {
                    _Item = new LogOperator();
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

        public int LogOperatorUpd(LogOperator Item)
        {
            return ItemDAL.LogOperatorUpd(Item);
        }

        //public int AcsBadgeDel(int TenantID, int AcsBadgeID)
        //{
        //    return ItemDAL.AcsBadgeDel(TenantID, AcsBadgeID);
        //}



        LogOperator PopulateFromReader(SqlDataReader dr)
        {
            LogOperator Item = new LogOperator();
            Item.LogOperatorID = Util.NullNumberToZero(dr["LogOperatorID"]);
            Item.LogOperatorDate = Util.NullDateTimeToMin(dr["LogOperatorDate"]);
            Item.LogOperatorOperation = Util.NullStringToEmpty(dr["LogOperatorOperation"]);
            Item.LogOperatorEntity = Util.NullStringToEmpty(dr["LogOperatorEntity"]);
            Item.LogOperatorEntityID = Util.NullStringToEmpty(dr["LogOperatorEntityID"]);
            Item.LogOperatorEntityName = Util.NullStringToEmpty(dr["LogOperatorEntityName"]);
            Item.LogOperatorEntityOld = Util.NullStringToEmpty(dr["LogOperatorEntityOld"]);
            Item.LogOperatorEntityNew = Util.NullStringToEmpty(dr["LogOperatorEntityNew"]);
            Item.LogOperatorUserID = Util.NullNumberToZero(dr["LogOperatorUserID"]);
            Item.LogOperatorUserName = Util.NullStringToEmpty(dr["UserName"]);
            Item.LogOperatorUserGivenName = Util.NullStringToEmpty(dr["UserGivenName"]);
            Item.LogOperatorUserSurname = Util.NullStringToEmpty(dr["UserSurname"]);
            Item.LogOperatorRoleID = Util.NullNumberToZero(dr["LogOperatorRoleID"]);
            Item.LogOperatorRoleName = Util.NullStringToEmpty(dr["RoleName"]);
            Item.LogOperatorTenantID = Util.NullNumberToZero(dr["LogOperatorTenantID"]);
            Item.LogOperatorTenantName = Util.NullStringToEmpty(dr["TenantName"]);
            Item.TotalCount = Util.NullNumberToZero(dr["TotalCount"]);
            Item.TotalPages = Util.NullNumberToZero(dr["TotalPages"]);

            return Item;
        }
    }
}
