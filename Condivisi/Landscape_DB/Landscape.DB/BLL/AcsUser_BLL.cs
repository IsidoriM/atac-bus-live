using Landscape.DB.DAL;
using Landscape.DB.DML;
using Landscape.DB.Utility;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace Landscape.DB.BLL
{
    public class AcsUser_BLL : BLLBase
    {
        private AcsUser_DAL ItemDAL;

        public SqlTransaction BeginTran() { return ItemDAL.BeginTran(); }
        public SqlTransaction GetTran() { return ItemDAL.GetTran(); }
        public bool SetTran(SqlTransaction tran) { return ItemDAL.SetTran(tran); }
        public bool CommitTran() { return ItemDAL.CommitTran(); }
        public bool RollbackTran() { return ItemDAL.RollbackTran(); }
        public void CloseConnection() { ItemDAL.CloseConnection(); }

        public AcsUser_BLL()
        {
            ItemDAL = new AcsUser_DAL();
        }

        public List<AcsUser> AcsUserGet(int AcsUserID, string AcsUserName, string AcsUserLastName,
            string AcsUserBirthDate, string AcsUserBirthPlace, string AcsUserFiscalCode, string AcsUserDocumentNumber,
            string AcsUserNote, string AcsUserEmail, string AcsUserPhone, string AcsBadge, string AcsUserIdentCode, 
            DateTime? AcsUserStartWorkDate, DateTime? AcsUserEndWorkDate, int AcsUserCompanyID, int AcsUserRoleID, int PageNumber, int PageSize)
        {
            AcsUser _Item = default(AcsUser);
            List<AcsUser> Lista = new List<AcsUser>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.AcsUserGet(AcsUserID, AcsUserName, AcsUserLastName,
                                            AcsUserBirthDate, AcsUserBirthPlace, AcsUserFiscalCode, AcsUserDocumentNumber,
                                            AcsUserNote, AcsUserEmail, AcsUserPhone, AcsBadge, AcsUserIdentCode, AcsUserStartWorkDate,
                                            AcsUserEndWorkDate, AcsUserCompanyID, AcsUserRoleID, PageNumber, PageSize);
                while (oReader.Read())
                {
                    _Item = new AcsUser();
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

        public int AcsUserUpd(int TenantID, AcsUser Item)
        {
            return ItemDAL.AcsUserUpd(TenantID, Item);
        }

        public int AcsUserDataUpd(int TenantID, AcsUser Item)
        {
            return ItemDAL.AcsUserDataUpd(TenantID, Item);
        }

        public int AcsUserMDGUpd(int TenantID, AcsUser Item)
        {
            return ItemDAL.AcsUserMDGUpd(TenantID, Item);
        }

        public int AcsUserDel(int AcsUserID)
        {
            return ItemDAL.AcsUserDel(AcsUserID);
        }

        AcsUser PopulateFromReader(SqlDataReader dr)
        {
            AcsUser Item = new AcsUser();
            Item.AcsUserID = Util.NullNumberToZero(dr["AcsUserID"]);
            Item.AcsUserName = Util.NullStringToEmpty(dr["AcsUserName"]);
            Item.AcsUserLastName = Util.NullStringToEmpty(dr["AcsUserLastName"]);
            Item.AcsUserFullName = Util.NullStringToEmpty(dr["AcsUserFullName"]);
            Item.AcsUserBirthDate = Util.DateToString(Util.NullDateTimeToDBNull(dr["AcsUserBirthDate"]));
            Item.AcsUserBirthPlace = Util.NullStringToEmpty(dr["AcsUserBirthPlace"]);
            Item.AcsUserFiscalCode = Util.NullStringToEmpty(dr["AcsUserFiscalCode"]);
            Item.AcsUserDocumentNumber = Util.NullStringToEmpty(dr["AcsUserDocumentNumber"]);
            Item.AcsUserNote = Util.NullStringToEmpty(dr["AcsUserNote"]);
            Item.AcsUserEmail = Util.NullStringToEmpty(dr["AcsUserEmail"]);
            Item.AcsUserPhone = Util.NullStringToEmpty(dr["AcsUserPhone"]);
            Item.AcsUserTenantID = Util.NullNumberToZero(dr["AcsUserTenantID"]);
            Item.AcsUserStartWorkDate = Util.DateToString(Util.NullDateTimeToDBNull(dr["AcsUserStartWorkDate"]));
            Item.AcsUserEndWorkDate = Util.DateToString(Util.NullDateTimeToDBNull(dr["AcsUserEndWorkDate"]));
            Item.TenantName = Util.NullStringToEmpty(dr["TenantName"]);
            Item.AcsUserIdentCode = Util.NullStringToEmpty(dr["AcsUserIdentCode"]);
            Item.AcsUserCompanyID = Util.NullNumberToZero(dr["AcsUserCompanyID"]);
            Item.AcsUserRoleID = Util.NullNumberToZero(dr["AcsUserRoleID"]);
            Item.TotalCount = Util.NullNumberToZero(dr["TotalCount"]);
            Item.TotalPages = Util.NullNumberToZero(dr["TotalPages"]);
            return Item;
        }
    }
}
