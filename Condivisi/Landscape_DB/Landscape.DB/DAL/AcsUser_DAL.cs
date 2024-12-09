using Landscape.DB.DML;
using Landscape.DB.Utility;
using System;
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

        public int AcsUserUpd(int TenantID, AcsUser Item)
        {
            SqlCommand oComm = null;

            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "AcsUserUpd";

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

        public int AcsUserDataUpd(int TenantID, AcsUser Item)
        {
            SqlCommand oComm = null;

            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "AcsUserDataUpd";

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

        public int AcsUserDel(int AcsUserID)
        {
            SqlCommand oComm = null;
            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "AcsUserDel";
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
    }

}
