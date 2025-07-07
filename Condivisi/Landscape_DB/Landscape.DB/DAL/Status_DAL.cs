using System;
using System.Data;
using System.Linq;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;

namespace Landscape.DB.DAL
{
    public class Status_DAL : DALBase
    {
        public Status_DAL()
        {
        }

        public SqlDataReader StatusAlarmGet(StatusAlarmParam Params)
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
                oComm.CommandText = "StatusAlarmGet";

                oComm.Parameters.Add("@UserID", SqlDbType.Int).Value = Params.UserID;
                oComm.Parameters.Add("@DeviceID", SqlDbType.Int).Value = Params.DeviceID;
                oComm.Parameters.Add("@GetChildren", SqlDbType.Bit).Value = Params.GetChildren;
                oComm.Parameters.Add("@FromPMLOnly", SqlDbType.Bit).Value = Params.FromPMLOnly;
                oComm.Parameters.Add("@HideArea", SqlDbType.Bit).Value = Params.HideArea;

                if (Params.MaxPriorityID > 0)
                    oComm.Parameters.Add("@MaxPriorityID", SqlDbType.Int).Value = Params.MaxPriorityID;

                oComm.Parameters.Add("@PriorityID", SqlDbType.Int).Value = Params.PriorityID;

                if (Params.MaxAlarmStateID > 0)
                    oComm.Parameters.Add("@MaxAlarmStateID", SqlDbType.Int).Value = Params.MaxAlarmStateID;

                oComm.Parameters.Add("@DeviceClassID", SqlDbType.Int).Value = Params.DeviceClassID;
                oComm.Parameters.Add("@DeviceTypeID", SqlDbType.Int).Value = Params.DeviceTypeID;
                oComm.Parameters.Add("@DeviceModelID", SqlDbType.Int).Value = Params.DeviceModelID;
                oComm.Parameters.Add("@AttribID", SqlDbType.Int).Value = Params.AttribID;
                oComm.Parameters.Add("@MultiAttribStateID", SqlDbType.Int).Value = Params.MultiAttribStateID;
                oComm.Parameters.Add("@SiteID", SqlDbType.Int).Value = Params.SiteID;
                oComm.Parameters.Add("@LocationID", SqlDbType.Int).Value = Params.LocationID;
                oComm.Parameters.Add("@PlanID", SqlDbType.Int).Value = Params.PlanID;

                foreach (int t in Params.Tenants)
                {
                    row = table.NewRow();
                    row["Value"] = t;
                    table.Rows.Add(row);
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

        public SqlDataReader StatusDeviceGet(StatusDeviceParam Params)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "StatusDeviceGet";

                oComm.Parameters.Add("@UserID", SqlDbType.Int).Value = Params.UserID;
                oComm.Parameters.Add("@DeviceID", SqlDbType.Int).Value = Params.DeviceID;
                oComm.Parameters.Add("@GetChildren", SqlDbType.Bit).Value = Params.GetChildren;
                oComm.Parameters.Add("@DeviceClassID", SqlDbType.Int).Value = Params.DeviceClassID;
                oComm.Parameters.Add("@HidePML", SqlDbType.Bit).Value = Params.HidePML;
                oComm.Parameters.Add("@FromPMLOnly", SqlDbType.Bit).Value = Params.FromPMLOnly;
                oComm.Parameters.Add("@HideArea", SqlDbType.Int).Value = Params.HideArea;
                oComm.Parameters.Add("@DeviceTypeID", SqlDbType.Int).Value = Params.DeviceTypeID;
                oComm.Parameters.Add("@SiteID", SqlDbType.Int).Value = Params.SiteID;
                oComm.Parameters.Add("@LocationID", SqlDbType.Int).Value = Params.LocationID;
                oComm.Parameters.Add("@PlanID", SqlDbType.Int).Value = Params.PlanID;

                oReader = oComm.ExecuteReader();
                return oReader;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public SqlDataReader StatusAttribGet(StatusAttribParam Params)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "StatusAttribGet";

                oComm.Parameters.Add("@UserID", SqlDbType.Int).Value = Params.UserID;
                oComm.Parameters.Add("@DeviceID", SqlDbType.Int).Value = Params.DeviceID;
                oComm.Parameters.Add("@GetChildren", SqlDbType.Bit).Value = Params.GetChildren;
                oComm.Parameters.Add("@FromPmlOnly", SqlDbType.Bit).Value = Params.FromPmlOnly;
                oComm.Parameters.Add("@DeviceClassID", SqlDbType.Int).Value = Params.DeviceClassID;
                oComm.Parameters.Add("@DeviceTypeID", SqlDbType.Int).Value = Params.DeviceTypeID;
                oComm.Parameters.Add("@AttribID", SqlDbType.Int).Value = Params.AttribID;
                oComm.Parameters.Add("@MultiAttribStateID", SqlDbType.Int).Value = Params.MultiAttribStateID;
                oComm.Parameters.Add("@ToolTipOnly", SqlDbType.Bit).Value = Params.ToolTipOnly;
                oComm.Parameters.Add("@SiteID", SqlDbType.Int).Value = Params.SiteID;
                oComm.Parameters.Add("@LocationID", SqlDbType.Int).Value = Params.LocationID;
                oComm.Parameters.Add("@ExcludeDeviceType", SqlDbType.Int).Value = Params.ExcludeDeviceType;
                oComm.Parameters.Add("@PlanID", SqlDbType.Int).Value = Params.PlanID;
                oComm.Parameters.Add("@PageID", SqlDbType.Int).Value = Params.PageID;

                if (Params.DateMin != null)
                    oComm.Parameters.Add("@DateMin", SqlDbType.DateTime).Value = Params.DateMin;


                if (Params.DateMax != null)
                    oComm.Parameters.Add("@DateMax", SqlDbType.DateTime).Value = Params.DateMax;

                oReader = oComm.ExecuteReader();
                return oReader;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public SqlDataReader StatusDisplayGet(StatusUpdParams item)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "StatusDisplayGet";

                oComm.Parameters.Add("@DeviceID", SqlDbType.Int).Value = item.DeviceID;
                oComm.Parameters.Add("@AttribID", SqlDbType.Int).Value = item.AttribID;
                oComm.Parameters.Add("@MultiAttribStateID", SqlDbType.Int).Value = item.MultiAttribStateID;
                oComm.Parameters.Add("@StatusValueInteger", SqlDbType.Int).Value = item.ValueInteger;
                oComm.Parameters.Add("@StatusValueDecimal", SqlDbType.Decimal).Value = item.ValueDecimal;
                oComm.Parameters.Add("@StatusValueVarchar", SqlDbType.VarChar).Value = item.ValueVarchar;
                oComm.Parameters.Add("@StatusValueDateTime", SqlDbType.DateTime).Value = item.ValueDateTime;

                oReader = oComm.ExecuteReader();
                return oReader;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public SqlDataReader StatusHistoryGet(int UserID, StatusHistoryParam Params)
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
                oComm.CommandText = "StatusHistoryGet";
                if(Params.StatusHistoryID>0) oComm.Parameters.Add("@StatusHistoryID", SqlDbType.Int).Value = Params.StatusHistoryID;
                oComm.Parameters.Add("@UserID", SqlDbType.Int).Value = UserID;
                oComm.Parameters.Add("@DeviceID", SqlDbType.Int).Value = Params.DeviceID;
                oComm.Parameters.Add("@GetChildren", SqlDbType.Bit).Value = Params.GetChildren;
                oComm.Parameters.Add("@FromPML", SqlDbType.Bit).Value = Params.FromPML;
                oComm.Parameters.Add("@DeviceClassID", SqlDbType.Int).Value = Params.DeviceClassID;
                oComm.Parameters.Add("@DeviceTypeID", SqlDbType.Int).Value = Params.DeviceTypeID;
                oComm.Parameters.Add("@DeviceModelID", SqlDbType.Int).Value = Params.DeviceModelID;
                oComm.Parameters.Add("@MaxAlarmStateID", SqlDbType.Int).Value = Params.MaxAlarmStateID;
                oComm.Parameters.Add("@MaxPriorityID", SqlDbType.Int).Value = Params.MaxPriorityID;
                oComm.Parameters.Add("@AttribID", SqlDbType.Int).Value = Params.AttribID;
                oComm.Parameters.Add("@MultiAttribStateID", SqlDbType.Int).Value = Params.MultiAttribStateID;
                oComm.Parameters.Add("@SiteID", SqlDbType.Int).Value = Params.SiteID;
                oComm.Parameters.Add("@LocationID", SqlDbType.Int).Value = Params.LocationID;
                oComm.Parameters.Add("@PlanID", SqlDbType.Int).Value = Params.PlanID;
                oComm.Parameters.Add("@DateMin", SqlDbType.DateTime).Value = Params.DateMin;
                oComm.Parameters.Add("@DateMax", SqlDbType.DateTime).Value = Params.DateMax;
                oComm.Parameters.Add("@MultiAttribStateClassID", SqlDbType.Int).Value = Params.MultiAttribStateClassID;
                oComm.Parameters.Add("@PageNumber", SqlDbType.Int).Value = Params.PageNumber;
                oComm.Parameters.Add("@PageSize", SqlDbType.Int).Value = Params.PageSize;

                if (Params.AttribList != null && Params.AttribList.Length > 0)
                    oComm.Parameters.Add("@AttribList", SqlDbType.VarChar).Value = Params.AttribList;

                if (Params.MaxRows > 0)
                    oComm.Parameters.Add("@MaxRows", SqlDbType.Int).Value = Params.MaxRows;

                foreach (int t in Params.Tenants)
                {
                    row = table.NewRow();
                    row["Value"] = t;
                    table.Rows.Add(row);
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


        public SqlDataReader StatusClassHistoryGet(StatusClassHistoryParam Params)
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
                oComm.CommandText = "StatusClassHistoryGet";

                oComm.Parameters.Add("@DeviceID", SqlDbType.Int).Value = Params.DeviceID;
                oComm.Parameters.Add("@AttribID", SqlDbType.Int).Value = Params.AttribID;
                oComm.Parameters.Add("@MultiAttribStateID", SqlDbType.Int).Value = Params.MultiAttribStateID;

                oComm.Parameters.Add("@StatusHistoryID", SqlDbType.Int).Value = Params.StatusHistoryID;
                oComm.Parameters.Add("@MultiAttribStateClassID", SqlDbType.Int).Value = Params.MultiAttribStateClassID;
                oComm.Parameters.Add("@MultiAttribStateClassName", SqlDbType.VarChar).Value = Params.MultiAttribStateClassName;

                oComm.Parameters.Add("@DateMin", SqlDbType.DateTime).Value = Params.DateMin;
                oComm.Parameters.Add("@DateMax", SqlDbType.DateTime).Value = Params.DateMax;

                foreach (int t in Params.Tenants)
                {
                    row = table.NewRow();
                    row["Value"] = t;
                    table.Rows.Add(row);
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

        public SqlDataReader StatusClassHistoryGetNotify(StatusClassHistoryParam Params)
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
                oComm.CommandText = "StatusClassHistoryGetNotify";

                oComm.Parameters.Add("@DeviceID", SqlDbType.Int).Value = Params.DeviceID;
                oComm.Parameters.Add("@AttribID", SqlDbType.Int).Value = Params.AttribID;
                oComm.Parameters.Add("@MultiAttribStateID", SqlDbType.Int).Value = Params.MultiAttribStateID;

                oComm.Parameters.Add("@StatusHistoryID", SqlDbType.Int).Value = Params.StatusHistoryID;
                oComm.Parameters.Add("@MultiAttribStateClassID", SqlDbType.Int).Value = Params.MultiAttribStateClassID;
                oComm.Parameters.Add("@MultiAttribStateClassName", SqlDbType.VarChar).Value = Params.MultiAttribStateClassName;

                oComm.Parameters.Add("@DateMin", SqlDbType.DateTime).Value = Params.DateMin;
                oComm.Parameters.Add("@DateMax", SqlDbType.DateTime).Value = Params.DateMax;

                foreach (int t in Params.Tenants)
                {
                    row = table.NewRow();
                    row["Value"] = t;
                    table.Rows.Add(row);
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


        public SqlDataReader StatusManintenanceGet(int UserID, int DeviceID, int LocationID)
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "StatusManintenanceGet";

                oComm.Parameters.Add("@UserID", SqlDbType.Int).Value = UserID;
                oComm.Parameters.Add("@DeviceID", SqlDbType.Int).Value = DeviceID;
                oComm.Parameters.Add("@LocationID", SqlDbType.Int).Value = LocationID;

                oReader = oComm.ExecuteReader();
                return oReader;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public SqlDataReader StatusAlarmNotifyLevelGet()
        {
            SqlCommand oComm = null;
            SqlDataReader oReader = null;
            try
            {
                oComm = new SqlCommand();
                oComm.Connection = DAL_Conn;
                oComm.CommandType = System.Data.CommandType.StoredProcedure;
                oComm.CommandText = "StatusAlarmNotifyLevelGet";

                oReader = oComm.ExecuteReader();
                return oReader;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public int StatusUpd(int UserID, StatusUpdParams Params, ref int[] SiteID, ref int[] CmdPmlDeviceID, ref int StatusHistoryID, ref string[] Commands)
        {
            SqlCommand oComm = null;

            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "StatusUpd";

            oComm.Parameters.Add("@UserID", SqlDbType.Int).Value = UserID;
            oComm.Parameters.Add("@StatusUpdate", SqlDbType.DateTime).Value = Params.StatusUpdate;
            oComm.Parameters.Add("@AttribID", SqlDbType.Int).Value = Params.AttribID;
            oComm.Parameters.Add("@DeviceID", SqlDbType.Int).Value = Params.DeviceID;
            oComm.Parameters.Add("@MultiAttribStateID", SqlDbType.Int).Value = Params.MultiAttribStateID;
            oComm.Parameters.Add("@ValueInteger", SqlDbType.Int).Value = Params.ValueInteger;
            oComm.Parameters.Add("@ValueDecimal", SqlDbType.Decimal).Value = Params.ValueDecimal;
            oComm.Parameters.Add("@ValueVarchar", SqlDbType.VarChar).Value = Params.ValueVarchar;
            oComm.Parameters.Add("@ValueDateTime", SqlDbType.DateTime).Value = Params.ValueDateTime;

            if (Params.StatusInfo != null && Params.StatusInfo.Length > 0)
                oComm.Parameters.Add("@StatusInfo", SqlDbType.VarChar).Value = Params.StatusInfo;

            SqlParameter oParamOutput = new SqlParameter("@Result", SqlDbType.Int);
            oParamOutput.Direction = ParameterDirection.Output;
            oComm.Parameters.Add(oParamOutput);

            SqlParameter oParamOutputSiteID = new SqlParameter("@SiteID", SqlDbType.VarChar);
            oParamOutputSiteID.Direction = ParameterDirection.Output;
            oParamOutputSiteID.Size = 4096;
            oComm.Parameters.Add(oParamOutputSiteID);

            SqlParameter oParamOutputCmdPml = new SqlParameter("@CmdPmlDeviceID", SqlDbType.VarChar);
            oParamOutputCmdPml.Direction = ParameterDirection.Output;
            oParamOutputCmdPml.Size = 4096;
            oComm.Parameters.Add(oParamOutputCmdPml);

            SqlParameter oParamOutputHistory = new SqlParameter("@StatusHistoryID", SqlDbType.Int);
            oParamOutputHistory.Direction = ParameterDirection.Output;
            oComm.Parameters.Add(oParamOutputHistory);

            SqlParameter oParamOutputCommands = new SqlParameter("@Commands", SqlDbType.VarChar);
            oParamOutputCommands.Direction = ParameterDirection.Output;
            oParamOutputCommands.Size = 4096;
            oComm.Parameters.Add(oParamOutputCommands);

            oComm.Transaction = DAL_Tran;

            try
            {
                oComm.ExecuteNonQuery();
                CmdPmlDeviceID = oParamOutputCmdPml.Value.ToString().Split(',').Where(x => !string.IsNullOrEmpty(x)).Distinct().Select(int.Parse).ToArray();
                Commands = oParamOutputCommands.Value.ToString().Split(',').Where(x => !string.IsNullOrEmpty(x)).Distinct().ToArray();
                SiteID = oParamOutputSiteID.Value.ToString().Split(',').Where(x => !string.IsNullOrEmpty(x)).Distinct().Select(int.Parse).ToArray();
                StatusHistoryID = int.Parse(oParamOutputHistory.Value.ToString());
                return int.Parse(oParamOutput.Value.ToString());
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public int StatusAlarmStateUpd(int UserID, int StatusID, int AlarmStateID)
        {
            SqlCommand oComm = null;
            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "StatusAlarmStateUpd";

            oComm.Parameters.Add("@UserID", SqlDbType.Int).Value = UserID;
            oComm.Parameters.Add("@StatusID", SqlDbType.Int).Value = StatusID;
            oComm.Parameters.Add("@AlarmStateID", SqlDbType.Int).Value = AlarmStateID;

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

        public int StatusHistoryBackup(int RetentionDays, bool CleanHistory, bool BackupHistory)
        {
            SqlCommand oComm = null;
            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "StatusHistoryBackup";
            oComm.Parameters.Add("@CleanHistory", SqlDbType.Bit).Value = CleanHistory;
            oComm.Parameters.Add("@BackupHistory", SqlDbType.Bit).Value = BackupHistory;
            oComm.Parameters.Add("@RetentionDays", SqlDbType.Int).Value = RetentionDays;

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

        public void StatusDelayedExec(ref int[] SiteID, ref int[] CmdPmlDeviceID)
        {
            SqlCommand oComm = null;
            SiteID = new int[] { };
            CmdPmlDeviceID = new int[] { };

            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "StatusDelayedExec";

            SqlParameter oParamOutputSiteID = new SqlParameter("@SiteID", SqlDbType.VarChar);
            oParamOutputSiteID.Direction = ParameterDirection.Output;
            oParamOutputSiteID.Size = 4096;
            oComm.Parameters.Add(oParamOutputSiteID);

            SqlParameter oParamOutputCmdPml = new SqlParameter("@CmdPmlDeviceID", SqlDbType.VarChar);
            oParamOutputCmdPml.Direction = ParameterDirection.Output;
            oParamOutputCmdPml.Size = 4096;
            oComm.Parameters.Add(oParamOutputCmdPml);

            oComm.Transaction = DAL_Tran;

            try
            {
                oComm.ExecuteNonQuery();
                CmdPmlDeviceID = oParamOutputCmdPml.Value.ToString().Split(',').Where(x => !string.IsNullOrEmpty(x)).Distinct().Select(int.Parse).ToArray();
                SiteID = oParamOutputSiteID.Value.ToString().Split(',').Where(x => !string.IsNullOrEmpty(x)).Distinct().Select(int.Parse).ToArray();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public int StatusNotifiedUpd(String StatusID)
        {
            SqlCommand oComm = null;
            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "StatusNotifiedUpd";

            oComm.Parameters.Add("@StatusID", SqlDbType.VarChar).Value = StatusID;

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

        public int StatusUpdClass(int StatusHistoryID)
        {
            SqlCommand oComm = null;
            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "StatusUpdClass";

            oComm.Parameters.Add("@StatusHistoryID", SqlDbType.Int).Value = StatusHistoryID;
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


        public int StatusClassHistoryNotifyUpd(int StatusHistoryID, DateTime FeedbackDate)
        {
            SqlCommand oComm = null;
            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "StatusClassHistoryNotifyUpd";

            oComm.Parameters.Add("@StatusHistoryID", SqlDbType.Int).Value = StatusHistoryID;
            oComm.Parameters.Add("@FeedbackDate", SqlDbType.DateTime).Value = FeedbackDate;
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
        internal int StatusHistoryUserFeedbackUpd(int StatusID, int UserID, int RoleID, DateTime FeedbackDate)
        {
            SqlCommand oComm = null;
            oComm = new SqlCommand();
            oComm.Connection = DAL_Conn;
            oComm.CommandType = System.Data.CommandType.StoredProcedure;
            oComm.CommandText = "StatusHistoryUserFeedbackUpd";

            oComm.Parameters.Add("@StatusID", SqlDbType.Int).Value = StatusID;
            oComm.Parameters.Add("@FeedbackDate", SqlDbType.DateTime).Value = FeedbackDate;
            oComm.Parameters.Add("@UserID", SqlDbType.Int).Value = UserID;
            oComm.Parameters.Add("@RoleID", SqlDbType.Int).Value = RoleID;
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
