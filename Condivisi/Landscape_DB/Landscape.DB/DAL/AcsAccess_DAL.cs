using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;
using System.Linq;

namespace Landscape.DB.DAL
{
    public class AcsAccess_DAL : DALBase
    {
        public AcsAccess_DAL()
        {

        }

        public SqlDataReader AcsAccessGet(int UserID, AcsAccessGetParam Param)
        {
            DataRow row;
            SqlCommand oComm = null;
            var table = new DataTable();
            table.Columns.Add("Value", typeof(int));
            SqlDataReader oReader = null;

            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "AcsAccessGet";

                oComm.Parameters.Add("@UserID", SqlDbType.Int).Value = UserID;

                if (Param.AcsUserID > 0)
                    oComm.Parameters.Add("@AcsUserID", SqlDbType.Int).Value = Param.AcsUserID;

                if(Param.DeviceID > 0)
                    oComm.Parameters.Add("@DeviceID", SqlDbType.Int).Value = Param.DeviceID;

                if (Param.DateFrom != null)
                    oComm.Parameters.Add("@DateFrom", SqlDbType.DateTime).Value = Param.DateFrom;

                if (Param.DateTo != null)
                    oComm.Parameters.Add("@DateTo", SqlDbType.DateTime).Value = Param.DateTo;

                oComm.Parameters.Add("@ShowAttribs", SqlDbType.Bit).Value = Param.ShowAttribs;
                oComm.Parameters.Add("@AcsBadgeID", SqlDbType.Int).Value = Param.AcsBadgeID;
                oComm.Parameters.Add("@AcsGateGroupID", SqlDbType.Int).Value = Param.AcsGateGroupID;
                oComm.Parameters.Add("@AcsEventID", SqlDbType.Int).Value = Param.AcsEventID;
                oComm.Parameters.Add("@LocationID", SqlDbType.Int).Value = Param.LocationID;
                oComm.Parameters.Add("@SiteID", SqlDbType.Int).Value = Param.SiteID;
                oComm.Parameters.Add("@AcsCategoryID", SqlDbType.Int).Value = Param.AcsCategoryID;
                oComm.Parameters.Add("@AcsAreaID", SqlDbType.Int).Value = Param.AcsAreaID;
                oComm.Parameters.Add("@PageNumber", SqlDbType.Int).Value = Param.PageNumber;
                oComm.Parameters.Add("@PageSize", SqlDbType.Int).Value = Param.PageSize;


                if(Param.Tenants?.Count() > 0 )
                { 
                    foreach (int t in Param.Tenants)
                    {
                        row = table.NewRow();
                        row["Value"] = t;
                        table.Rows.Add(row);
                    }
                }

                var parameter = oComm.CreateParameter();
                parameter.TypeName = "Table_INT";
                parameter.Value = table;
                parameter.ParameterName = "@Tenants";
                oComm.Parameters.Add(parameter);

                oReader = oComm.ExecuteReader();
                return oReader;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public SqlDataReader AcsAuthActiveGateGet(int PmlDeviceID)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "AcsAuthActiveGateGet";

                oComm.Parameters.Add("@PmlDeviceID", SqlDbType.Int).Value = PmlDeviceID;

                oReader = oComm.ExecuteReader();
                return oReader;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public int AcsAccessAuthGet(int DeviceID, String GroupID, String AcsBadgeCode, String AcsAccessNotes, int SkipInsert, ref DateTime? FreeAccessEnd)
        {
            SqlCommand oComm = null;

            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "AcsAccessAuthGet";

            if (DeviceID > 0)
                oComm.Parameters.Add("@DeviceID", SqlDbType.Int).Value = DeviceID;

            if (GroupID != null)
                oComm.Parameters.Add("@GroupID", SqlDbType.VarChar).Value = GroupID;

            oComm.Parameters.Add("@AcsBadgeCode", SqlDbType.VarChar).Value = AcsBadgeCode;

            if (AcsAccessNotes != null)
                oComm.Parameters.Add("@AcsAccessNotes", SqlDbType.VarChar).Value = AcsAccessNotes;

            oComm.Parameters.Add("@SkipInsert", SqlDbType.Bit).Value = SkipInsert;

            SqlParameter oParamOutput = new SqlParameter("@Result", SqlDbType.Int);
            oParamOutput.Direction = ParameterDirection.Output;
            oComm.Parameters.Add(oParamOutput);

            SqlParameter oParamOutput1 = new SqlParameter("@FreeAccessEnd", SqlDbType.DateTime);
            oParamOutput1.Direction = ParameterDirection.Output;
            oComm.Parameters.Add(oParamOutput1);

            oComm.Transaction = DAL_Tran;

            try
            {
                oComm.ExecuteNonQuery();

                if (oParamOutput1.Value != DBNull.Value)
                    FreeAccessEnd = DateTime.Parse(oParamOutput1.Value.ToString());

                return int.Parse(oParamOutput.Value.ToString());
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public int AcsAccessAdd(AcsAccessAdd Item)
        {
            SqlCommand oComm = null;
            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "AcsAccessAdd";

            oComm.Parameters.Add("@GateDeviceID", SqlDbType.Int).Value = Item.GateDeviceID;
            oComm.Parameters.Add("@HWDeviceID", SqlDbType.VarChar).Value = Item.HWDeviceID;
            oComm.Parameters.Add("@AcsBadgeCode", SqlDbType.VarChar).Value = Item.AcsBadgeCode;
            oComm.Parameters.Add("@AcsEventID", SqlDbType.Int).Value = Item.AcsEventID;
            oComm.Parameters.Add("@AcsAccessDate", SqlDbType.DateTime).Value = Item.AcsAccessDate;

            if (Item.AcsAccessNotes != null && Item.AcsAccessNotes.Length > 0)
                oComm.Parameters.Add("@AcsAccessNotes", SqlDbType.VarChar).Value = Item.AcsAccessNotes;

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

        internal SqlDataReader AcsAreaAccessGet(int userID, AcsAreaAccessGetParam param)
        {
            DataRow row;
            SqlCommand oComm = null;
            var table = new DataTable();
            table.Columns.Add("Value", typeof(int));
            SqlDataReader oReader = null;

            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "AcsAreaAccessGet";

                oComm.Parameters.Add("@UserID", SqlDbType.Int).Value = userID;

                if (param.AcsUserID > 0)
                    oComm.Parameters.Add("@AcsUserID", SqlDbType.Int).Value = param.AcsUserID;

               

                if (param.DateFrom != null)
                    oComm.Parameters.Add("@DateFrom", SqlDbType.DateTime).Value = param.DateFrom.Value.ToLocalTime();

                if (param.DateTo != null)
                    oComm.Parameters.Add("@DateTo", SqlDbType.DateTime).Value = param.DateTo.Value.ToLocalTime();

                oComm.Parameters.Add("@AcsBadgeID", SqlDbType.Int).Value = param.AcsBadgeID;
                oComm.Parameters.Add("@AcsAreaID", SqlDbType.Int).Value = param.AcsAreaID;
                oComm.Parameters.Add("@AcsAreaName", SqlDbType.VarChar).Value = param.AcsAreaName;
                //foreach (int t in param.Tenants)
                //{
                //    row = table.NewRow();
                //    row["Value"] = t;
                //    table.Rows.Add(row);
                //}

                //var parameter = oComm.CreateParameter();
                //parameter.TypeName = "Table_INT";
                //parameter.Value = table;
                //parameter.ParameterName = "@Tenants";
                //oComm.Parameters.Add(parameter);

                oReader = oComm.ExecuteReader();
                return oReader;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public SqlDataReader AcsEventGet()
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "AcsEventGet";
                oReader = oComm.ExecuteReader();
                return oReader;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

    }

}
