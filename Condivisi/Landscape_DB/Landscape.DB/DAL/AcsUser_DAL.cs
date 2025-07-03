using Landscape.DB.DML;
using Landscape.DB.Utility;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace Landscape.DB.DAL
{
    public class AcsUser_DAL : DALBase
    {
        public AcsUser_DAL()
        {
        }

        public SqlDataReader AcsUserGet(int AcsUserID, string AcsUserName, string AcsUserLastName,
                                        string AcsUserBirthDate, string AcsUserBirthPlace, string AcsUserFiscalCode, string AcsUserDocumentNumber,
                                        string AcsUserNote, string AcsUserEmail, string AcsUserPhone, string AcsBadge, string AcsUserIdentCode, 
                                        DateTime? AcsUserStartWorkDate,DateTime? AcsUserEndWorkDate,int AcsUserCompanyID, int AcsUserRoleID, int PageNumber, int PageSize)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "AcsUserGet";
                oComm.Parameters.Add("@AcsUserID", SqlDbType.Int).Value = AcsUserID;
                oComm.Parameters.Add("@AcsUserName", SqlDbType.VarChar).Value = AcsUserName;
                oComm.Parameters.Add("@AcsUserLastName", SqlDbType.VarChar).Value = AcsUserLastName;
                oComm.Parameters.Add("@AcsUserBirthDate", SqlDbType.DateTime).Value = Util.StringToDate(AcsUserBirthDate);
                oComm.Parameters.Add("@AcsUserBirthPlace", SqlDbType.VarChar).Value = AcsUserBirthPlace;
                oComm.Parameters.Add("@AcsUserFiscalCode", SqlDbType.VarChar).Value = AcsUserFiscalCode;
                oComm.Parameters.Add("@AcsUserDocumentNumber", SqlDbType.VarChar).Value = AcsUserDocumentNumber;
                oComm.Parameters.Add("@AcsUserNote", SqlDbType.VarChar).Value = AcsUserNote;
                oComm.Parameters.Add("@AcsUserEmail", SqlDbType.VarChar).Value = AcsUserEmail;
                oComm.Parameters.Add("@AcsUserPhone", SqlDbType.VarChar).Value = AcsUserPhone;
                oComm.Parameters.Add("@AcsBadge", SqlDbType.VarChar).Value = AcsBadge;
                oComm.Parameters.Add("@AcsUserIdentCode", SqlDbType.VarChar).Value = AcsUserIdentCode;
                oComm.Parameters.Add("@AcsUserStartWorkDate", SqlDbType.DateTime).Value =AcsUserStartWorkDate;
                oComm.Parameters.Add("@AcsUserEndWorkDate", SqlDbType.DateTime).Value = AcsUserEndWorkDate;
                oComm.Parameters.Add("@AcsUserRoleID", SqlDbType.Int).Value = AcsUserRoleID;
                oComm.Parameters.Add("@AcsUserCompanyID", SqlDbType.Int).Value = AcsUserCompanyID;
                oComm.Parameters.Add("@PageNumber", SqlDbType.Int).Value = PageNumber;
                oComm.Parameters.Add("@PageSize", SqlDbType.Int).Value = PageSize;

                oComm.Transaction = DAL_Tran;

                oReader = oComm.ExecuteReader();
                return oReader;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public int AcsUserUpd(int UserID, AcsUser Item)
        {
            SqlCommand oComm = null;

            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "AcsUserUpd";

            if (Item.AcsUserID > 0)
                oComm.Parameters.Add("@AcsUserID", SqlDbType.Int).Value = Item.AcsUserID;

            oComm.Parameters.Add("@UserID", SqlDbType.Int).Value = UserID;
            oComm.Parameters.Add("@AcsUserTenantID", SqlDbType.Int).Value = Item.AcsUserTenantID;
            oComm.Parameters.Add("@AcsUserName", SqlDbType.VarChar).Value = Item.AcsUserName;
            oComm.Parameters.Add("@AcsUserLastName", SqlDbType.VarChar).Value = Item.AcsUserLastName;
            oComm.Parameters.Add("@AcsUserBirthDate", SqlDbType.DateTime).Value = Util.StringToDate(Item.AcsUserBirthDate);
            oComm.Parameters.Add("@AcsUserBirthPlace", SqlDbType.VarChar).Value = Item.AcsUserBirthPlace;
            oComm.Parameters.Add("@AcsUserFiscalCode", SqlDbType.VarChar).Value = Item.AcsUserFiscalCode;
            oComm.Parameters.Add("@AcsUserDocumentNumber", SqlDbType.VarChar).Value = Item.AcsUserDocumentNumber;
            oComm.Parameters.Add("@AcsUserNote", SqlDbType.VarChar).Value = Item.AcsUserNote;
            oComm.Parameters.Add("@AcsUserEmail", SqlDbType.VarChar).Value = Item.AcsUserEmail;
            oComm.Parameters.Add("@AcsUserPhone", SqlDbType.VarChar).Value = Item.AcsUserPhone;
            oComm.Parameters.Add("@AcsUserIdentCode", SqlDbType.VarChar).Value = Item.AcsUserIdentCode;
            oComm.Parameters.Add("@AcsUserStartWorkDate", SqlDbType.DateTime).Value = Util.StringToDate(Item.AcsUserStartWorkDate);
            oComm.Parameters.Add("@AcsUserEndWorkDate", SqlDbType.DateTime).Value = Util.StringToDate(Item.AcsUserEndWorkDate);
            if (Item.AcsUserCompanyID > 0)
                oComm.Parameters.Add("@AcsUserCompanyID", SqlDbType.Int).Value = Item.AcsUserCompanyID;
            if (Item.AcsUserRoleID > 0)
                oComm.Parameters.Add("@AcsUserRoleID", SqlDbType.Int).Value = Item.AcsUserRoleID;
            if (Item.GenderID > 0)
                oComm.Parameters.Add("@GenderID", SqlDbType.Int).Value = Item.GenderID;
            if (Item.AcsUserTypeID > 0)
                oComm.Parameters.Add("@AcsUserTypeID", SqlDbType.Int).Value = Item.AcsUserTypeID;
            oComm.Parameters.Add("@AcsUserOperUnit", SqlDbType.VarChar).Value = Item.AcsUserOperUnit;

            SqlParameter oParamOutput = new SqlParameter("@Result", SqlDbType.Int);
            oParamOutput.Direction = ParameterDirection.Output;
            oComm.Parameters.Add(oParamOutput);

            oComm.Transaction = DAL_Tran;

            try
            {
                oComm.ExecuteNonQuery();
                return int.Parse(oParamOutput.Value.ToString());
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        //public int AcsUserDataUpd(int TenantID, AcsUser Item)
        //{
        //    SqlCommand oComm = null;

        //    oComm = new SqlCommand();
        //    oComm.Connection = DAL_Conn;
        //    oComm.CommandType = System.Data.CommandType.StoredProcedure;
        //    oComm.CommandText = "AcsUserDataUpd";

        //    if (Item.AcsUserID > 0)
        //        oComm.Parameters.Add("@AcsUserID", SqlDbType.Int).Value = Item.AcsUserID;

        //    oComm.Parameters.Add("@TenantID", SqlDbType.Int).Value = TenantID;
        //    oComm.Parameters.Add("@AcsUserName", SqlDbType.VarChar).Value = Item.AcsUserName;
        //    oComm.Parameters.Add("@AcsUserLastName", SqlDbType.VarChar).Value = Item.AcsUserLastName;
        //    oComm.Parameters.Add("@AcsUserBirthDate", SqlDbType.DateTime).Value = Util.StringToDate(Item.AcsUserBirthDate);
        //    oComm.Parameters.Add("@AcsUserBirthPlace", SqlDbType.VarChar).Value = Item.AcsUserBirthPlace;
        //    oComm.Parameters.Add("@AcsUserFiscalCode", SqlDbType.VarChar).Value = Item.AcsUserFiscalCode;
        //    oComm.Parameters.Add("@AcsUserDocumentNumber", SqlDbType.VarChar).Value = Item.AcsUserDocumentNumber;
        //    oComm.Parameters.Add("@AcsUserNote", SqlDbType.VarChar).Value = Item.AcsUserNote;
        //    oComm.Parameters.Add("@AcsUserEmail", SqlDbType.VarChar).Value = Item.AcsUserEmail;
        //    oComm.Parameters.Add("@AcsUserPhone", SqlDbType.VarChar).Value = Item.AcsUserPhone;
        //    oComm.Parameters.Add("@AcsUserIdentCode", SqlDbType.VarChar).Value = Item.AcsUserIdentCode;
        //    oComm.Parameters.Add("@AcsUserStartWorkDate", SqlDbType.DateTime).Value = Util.StringToDate(Item.AcsUserStartWorkDate);
        //    oComm.Parameters.Add("@AcsUserEndWorkDate", SqlDbType.DateTime).Value = Util.StringToDate(Item.AcsUserEndWorkDate);

        //    if (Item.AcsUserCompanyID > 0)
        //        oComm.Parameters.Add("@AcsUserCompanyID", SqlDbType.Int).Value = Item.AcsUserCompanyID;

        //    if (Item.AcsUserRoleID > 0)
        //        oComm.Parameters.Add("@AcsUserRoleID", SqlDbType.Int).Value = Item.AcsUserRoleID;

        //    SqlParameter oParamOutput = new SqlParameter("@Result", SqlDbType.Int);
        //    oParamOutput.Direction = ParameterDirection.Output;
        //    oComm.Parameters.Add(oParamOutput);

        //    oComm.Transaction = DAL_Tran;

        //    try
        //    {
        //        oComm.ExecuteNonQuery();
        //        return int.Parse(oParamOutput.Value.ToString());
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //}

        public int AcsUserMDGUpd(int TenantID, AcsUser Item)
        {
            SqlCommand oComm = null;

            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "AcsUserMDGUpd";

            if (Item.AcsUserID > 0)
                oComm.Parameters.Add("@AcsUserID", SqlDbType.Int).Value = Item.AcsUserID;

            oComm.Parameters.Add("@TenantID", SqlDbType.Int).Value = TenantID;
            oComm.Parameters.Add("@AcsUserName", SqlDbType.VarChar).Value = Item.AcsUserName;
            oComm.Parameters.Add("@AcsUserLastName", SqlDbType.VarChar).Value = Item.AcsUserLastName;
            oComm.Parameters.Add("@AcsUserBirthDate", SqlDbType.DateTime).Value = Util.StringToDate(Item.AcsUserBirthDate);
            oComm.Parameters.Add("@AcsUserBirthPlace", SqlDbType.VarChar).Value = Item.AcsUserBirthPlace;
            oComm.Parameters.Add("@AcsUserFiscalCode", SqlDbType.VarChar).Value = Item.AcsUserFiscalCode;
            oComm.Parameters.Add("@AcsUserDocumentNumber", SqlDbType.VarChar).Value = Item.AcsUserDocumentNumber;
            oComm.Parameters.Add("@AcsUserNote", SqlDbType.VarChar).Value = Item.AcsUserNote;
            oComm.Parameters.Add("@AcsUserEmail", SqlDbType.VarChar).Value = Item.AcsUserEmail;
            oComm.Parameters.Add("@AcsUserPhone", SqlDbType.VarChar).Value = Item.AcsUserPhone;
            oComm.Parameters.Add("@AcsUserIdentCode", SqlDbType.VarChar).Value = Item.AcsUserIdentCode;
            oComm.Parameters.Add("@AcsUserStartWorkDate", SqlDbType.DateTime).Value = Util.StringToDate(Item.AcsUserStartWorkDate);
            oComm.Parameters.Add("@AcsUserEndWorkDate", SqlDbType.DateTime).Value = Util.StringToDate(Item.AcsUserEndWorkDate);
            if (Item.AcsUserCompanyID > 0)
                oComm.Parameters.Add("@AcsUserCompanyID", SqlDbType.Int).Value = Item.AcsUserCompanyID;
            if (Item.AcsUserRoleID > 0)
                oComm.Parameters.Add("@AcsUserRoleID", SqlDbType.Int).Value = Item.AcsUserRoleID;
            SqlParameter oParamOutput = new SqlParameter("@Result", SqlDbType.Int);
            oParamOutput.Direction = ParameterDirection.Output;
            oComm.Parameters.Add(oParamOutput);

            oComm.Transaction = DAL_Tran;

            try
            {
                oComm.ExecuteNonQuery();
                return int.Parse(oParamOutput.Value.ToString());
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public int AcsUserDel(int UserID, int AcsUserID)
        {
            SqlCommand oComm = null;
            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "AcsUserDel";

            oComm.Parameters.Add("@UserID", SqlDbType.Int).Value = UserID;
            oComm.Parameters.Add("@AcsUserID", SqlDbType.Int).Value = AcsUserID;

            SqlParameter oParamOutput = new SqlParameter("@Result", SqlDbType.Int);
            oParamOutput.Direction = ParameterDirection.Output;
            oComm.Parameters.Add(oParamOutput);

            oComm.Transaction = DAL_Tran;

            try
            {
                oComm.ExecuteNonQuery();
                return int.Parse(oParamOutput.Value.ToString());
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public SqlDataReader AcsUserFilterGet(int userId, AcsUserFilter filter, DateTime? parsedBirthDate)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "AcsUserFilterGet";

                oComm.Parameters.Add("@UserID", SqlDbType.Int).Value = userId;

                oComm.Parameters.Add("@AcsUserID", SqlDbType.Int).Value = filter.AcsUserID != null ? (object)filter.AcsUserID : DBNull.Value;
                oComm.Parameters.Add("@AcsUserName", SqlDbType.VarChar).Value = !string.IsNullOrEmpty(filter.AcsUserName) ? (object)filter.AcsUserName : DBNull.Value;
                oComm.Parameters.Add("@AcsUserLastName", SqlDbType.VarChar).Value = !string.IsNullOrEmpty(filter.AcsUserLastName) ? (object)filter.AcsUserLastName : DBNull.Value;

                oComm.Parameters.Add("@AcsUserBirthDate", SqlDbType.DateTime).Value = parsedBirthDate.HasValue ? (object)parsedBirthDate.Value : DBNull.Value;

                oComm.Parameters.Add("@AcsUserBirthStartDate", SqlDbType.DateTime).Value = !string.IsNullOrWhiteSpace(filter.AcsUserBirthStartDate)
                       ? (object)(Util.StringToDate(filter.AcsUserBirthStartDate) ?? (object)DBNull.Value) : DBNull.Value;

                oComm.Parameters.Add("@AcsUserBirthEndDate", SqlDbType.DateTime).Value = !string.IsNullOrWhiteSpace(filter.AcsUserBirthEndDate)
                        ? (object)(Util.StringToDate(filter.AcsUserBirthEndDate) ?? (object)DBNull.Value) : DBNull.Value;


                oComm.Parameters.Add("@AcsUserBirthPlace", SqlDbType.VarChar).Value = !string.IsNullOrEmpty(filter.AcsUserBirthPlace) ? (object)filter.AcsUserBirthPlace : DBNull.Value;
                oComm.Parameters.Add("@AcsUserFiscalCode", SqlDbType.VarChar).Value = !string.IsNullOrEmpty(filter.AcsUserFiscalCode) ? (object)filter.AcsUserFiscalCode : DBNull.Value;
                oComm.Parameters.Add("@AcsUserDocumentNumber", SqlDbType.VarChar).Value = !string.IsNullOrEmpty(filter.AcsUserDocumentNumber) ? (object)filter.AcsUserDocumentNumber : DBNull.Value;
                oComm.Parameters.Add("@AcsUserNote", SqlDbType.VarChar).Value = !string.IsNullOrEmpty(filter.AcsUserNote) ? (object)filter.AcsUserNote : DBNull.Value;
                oComm.Parameters.Add("@AcsUserEmail", SqlDbType.VarChar).Value = !string.IsNullOrEmpty(filter.AcsUserEmail) ? (object)filter.AcsUserEmail : DBNull.Value;
                oComm.Parameters.Add("@AcsUserPhone", SqlDbType.VarChar).Value = !string.IsNullOrEmpty(filter.AcsUserPhone) ? (object)filter.AcsUserPhone : DBNull.Value;
                oComm.Parameters.Add("@AcsUserIdentCode", SqlDbType.VarChar).Value = !string.IsNullOrEmpty(filter.AcsUserIdentCode) ? (object)filter.AcsUserIdentCode : DBNull.Value;
                //oComm.Parameters.Add("@AcsUserCompanyID", SqlDbType.Int).Value = filter.AcsUserCompanyID != null ? (object)filter.AcsUserCompanyID : DBNull.Value;
                //oComm.Parameters.Add("@AcsUserRoleID", SqlDbType.Int).Value = filter.AcsUserRoleID != null ? (object)filter.AcsUserRoleID : DBNull.Value;
                oComm.Parameters.Add("@AcsUserTypeID", SqlDbType.Int).Value = filter.AcsUserTypeID != null ? (object)filter.AcsUserTypeID : DBNull.Value;
                oComm.Parameters.Add("@AcsUserOperUnitCode", SqlDbType.VarChar).Value = !string.IsNullOrEmpty(filter.AcsUserOperUnit) ? (object)filter.AcsUserOperUnit : DBNull.Value;
                oComm.Parameters.Add("@GenderID", SqlDbType.Int).Value = filter.GenderID != null ? (object)filter.GenderID : DBNull.Value;
                oComm.Parameters.Add("@TenantCodTerr", SqlDbType.VarChar).Value = !string.IsNullOrEmpty(filter.TenantCodTerr) ? (object)filter.TenantCodTerr : DBNull.Value;
                oComm.Parameters.Add("@PageNumber", SqlDbType.Int).Value = filter.PageNumber;
                oComm.Parameters.Add("@PageSize", SqlDbType.Int).Value = filter.PageSize;
                oComm.Parameters.Add("@OrderByField", SqlDbType.VarChar).Value = string.IsNullOrEmpty(filter.OrderByField) ? (object)DBNull.Value : filter.OrderByField;
                oComm.Parameters.Add("@OrderByDir", SqlDbType.VarChar).Value = string.IsNullOrEmpty(filter.OrderByDir) ? (object)DBNull.Value : filter.OrderByDir.ToUpper();

                //oComm.Parameters.Add("@OrderByField", SqlDbType.VarChar).Value = !string.IsNullOrEmpty(filter.OrderByField) ? (object)filter.OrderByField : "AcsUserID";
                //oComm.Parameters.Add("@OrderByDir", SqlDbType.VarChar).Value = !string.IsNullOrEmpty(filter.OrderByDir) ? (object)filter.OrderByDir.ToUpper() : "ASC";


                // AcsUserTenantIDs 
                DataTable tvp = new DataTable();
                tvp.Columns.Add("Value", typeof(int));
                if (filter.AcsUserTenantIDs != null)
                {
                    foreach (int id in filter.AcsUserTenantIDs)
                    {
                        tvp.Rows.Add(id);
                    }
                }
                SqlParameter tvpParam = oComm.Parameters.Add("@AcsUserTenantIDs", SqlDbType.Structured);
                tvpParam.TypeName = "dbo.Table_INT";
                tvpParam.Value = tvp;

                
                // AcsUserCompanyIDs 
                DataTable tvpCompany = new DataTable();
                tvpCompany.Columns.Add("Value", typeof(int));
                if (filter.AcsUserCompanyIDs != null)
                {
                    foreach (int id in filter.AcsUserCompanyIDs)
                        tvpCompany.Rows.Add(id);
                }
                SqlParameter tvpCompanyParam = oComm.Parameters.Add("@AcsUserCompanyIDs", SqlDbType.Structured);
                tvpCompanyParam.TypeName = "dbo.Table_INT";
                tvpCompanyParam.Value = tvpCompany;

                
                // AcsUserRoleIDs 
                DataTable tvpRole = new DataTable();
                tvpRole.Columns.Add("Value", typeof(int));
                if (filter.AcsUserRoleIDs != null)
                {
                    foreach (int id in filter.AcsUserRoleIDs)
                        tvpRole.Rows.Add(id);
                }
                SqlParameter tvpRoleParam = oComm.Parameters.Add("@AcsUserRoleIDs", SqlDbType.Structured);
                tvpRoleParam.TypeName = "dbo.Table_INT";
                tvpRoleParam.Value = tvpRole;

                oReader = oComm.ExecuteReader();

                return oReader;
            }
            catch (Exception ex)
            {
                throw ;
            }
        }
    }

}
