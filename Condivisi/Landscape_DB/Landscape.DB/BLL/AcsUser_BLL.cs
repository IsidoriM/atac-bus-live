using Landscape.DB.DAL;
using Landscape.DB.DML;
using Landscape.DB.Utility;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;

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

        public int AcsUserUpd(int UserID, AcsUser Item)
        {
            return ItemDAL.AcsUserUpd(UserID, Item);
        }

        //public int AcsUserDataUpd(int TenantID, AcsUser Item)
        //{
        //    return ItemDAL.AcsUserDataUpd(TenantID, Item);
        //}

        public int AcsUserMDGUpd(int TenantID, AcsUser Item)
        {
            return ItemDAL.AcsUserMDGUpd(TenantID, Item);
        }

        public int AcsUserDel(int UserID, int AcsUserID)
        {
            return ItemDAL.AcsUserDel(UserID, AcsUserID);
        }

        public List<AcsUserFilterResultDTO> AcsUserFilterGet(int userId, AcsUserFilter filter, out int totalPages, out int totalCount)
        {
            totalPages = 0;
            totalCount = 0;

            List<AcsUserFilterResultDTO> result = new List<AcsUserFilterResultDTO>();
                
            DateTime? parsedBirthDate = null;

            if (!string.IsNullOrWhiteSpace(filter.AcsUserBirthDate))
            {
                DateTime temp;
                if (DateTime.TryParse(filter.AcsUserBirthDate, out temp))
                {
                    parsedBirthDate = temp;
                }
                else
                {
                    throw new ArgumentException("Formato AcsUserBirthDate non valido.");
                }
            }

            try
            {
                using (SqlDataReader reader = ItemDAL.AcsUserFilterGet(userId, filter, parsedBirthDate))
                {
                    while (reader.Read())
                    {
                        AcsUserFilterResultDTO dto = new AcsUserFilterResultDTO
                        {
                            AcsUserID = Util.NullNumberToZero(reader["AcsUserID"]),
                            AcsUserName = Util.NullStringToEmpty(reader["AcsUserName"]),
                            AcsUserLastName = Util.NullStringToEmpty(reader["AcsUserLastName"]),
                            AcsUserBirthDate = reader.IsDBNull(reader.GetOrdinal("AcsUserBirthDate")) ? "" : reader.GetDateTime(reader.GetOrdinal("AcsUserBirthDate")).ToString("dd/MM/yyyy"),
                            AcsUserBirthPlace = Util.NullStringToEmpty(reader["AcsUserBirthPlace"]),
                            AcsUserFiscalCode = Util.NullStringToEmpty(reader["AcsUserFiscalCode"]),
                            AcsUserDocumentNumber = Util.NullStringToEmpty(reader["AcsUserDocumentNumber"]),
                            AcsUserNote = Util.NullStringToEmpty(reader["AcsUserNote"]),
                            AcsUserEmail = Util.NullStringToEmpty(reader["AcsUserEmail"]),
                            AcsUserPhone = Util.NullStringToEmpty(reader["AcsUserPhone"]),
                            AcsUserTenantID = Util.NullNumberToZero(reader["AcsUserTenantID"]),
                            AcsUserIdentCode = Util.NullStringToEmpty(reader["AcsUserIdentCode"]),
                            AcsUserCompanyID = Util.NullNumberToZero(reader["AcsUserCompanyID"]),
                            AcsCompanyName = Util.NullStringToEmpty(reader["AcsCompanyName"]),
                            AcsUserRoleID = Util.NullNumberToZero(reader["AcsUserRoleID"]),
                            AcsUserTypeID = Util.NullNumberToZero(reader["AcsUserTypeID"]),
                            AcsUserOperUnit = Util.NullStringToEmpty(reader["AcsUserOperUnit"]),
                            GenderID = Util.NullNumberToZero(reader["GenderID"]),
                            GenderName = Util.NullStringToEmpty(reader["GenderName"]),
                            AcsUserTypeName = Util.NullStringToEmpty(reader["AcsUserTypeName"]),
                            TenantCodTerr = Util.NullStringToEmpty(reader["TenantCodTerr"]),
                            TenantName = Util.NullStringToEmpty(reader["TenantName"]),

                            AcsUserStartWorkDate = reader.IsDBNull(reader.GetOrdinal("AcsUserStartWorkDate")) ? "" : reader.GetDateTime(reader.GetOrdinal("AcsUserStartWorkDate")).ToString("dd/MM/yyyy"), 
                            AcsUserEndWorkDate = reader.IsDBNull(reader.GetOrdinal("AcsUserEndWorkDate")) ? "" : reader.GetDateTime(reader.GetOrdinal("AcsUserEndWorkDate")).ToString("dd/MM/yyyy"),    


                            RowNum = Util.NullNumberToZero(reader["RowNum"])
                        };

                        // Imposta i totali solo dalla prima riga
                        if (totalCount == 0)
                        {
                            totalCount = Util.NullNumberToZero(reader["_TotalCount"]);
                            totalPages = Util.NullNumberToZero(reader["_TotalPages"]);
                        }

                        result.Add(dto);
                    }
                }
            }
            catch (Exception ex)
            {

                throw ex;
            }

            return result;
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
            Item.AcsUserCompanyName = Util.NullStringToEmpty(dr["AcsCompanyName"]);
            Item.AcsUserRoleID = Util.NullNumberToZero(dr["AcsUserRoleID"]);
            Item.AcsUserRoleName = Util.NullStringToEmpty(dr["AcsRoleName"]);
            Item.GenderID = Util.NullNumberToZero(dr["GenderID"]);
            Item.AcsUserTypeID = Util.NullNumberToZero(dr["AcsUserTypeID"]);
            Item.AcsUserTypeName = Util.NullStringToEmpty(dr["AcsUserTypeName"]);
            Item.AcsUserOperUnit = Util.NullStringToEmpty(dr["AcsUserOperUnit"]);
            Item.TotalCount = Util.NullNumberToZero(dr["TotalCount"]);
            Item.TotalPages = Util.NullNumberToZero(dr["TotalPages"]);
            return Item;
        }
    }
}
