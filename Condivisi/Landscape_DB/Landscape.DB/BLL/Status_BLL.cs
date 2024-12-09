using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.DML;
using Landscape.DB.DAL;
using Landscape.DB.Utility;

namespace Landscape.DB.BLL
{
    public class Status_BLL : BLLBase
    {
        private Status_DAL ItemDAL;

        public SqlTransaction BeginTran() { return ItemDAL.BeginTran(); }
        public SqlTransaction GetTran() { return ItemDAL.GetTran(); }
        public bool SetTran(SqlTransaction tran) { return ItemDAL.SetTran(tran); }
        public bool CommitTran() { return ItemDAL.CommitTran(); }
        public bool RollbackTran() { return ItemDAL.RollbackTran(); }
        public void CloseConnection() { ItemDAL.CloseConnection(); }

        public Status_BLL()
        {
            ItemDAL = new Status_DAL();
        }

        public List<StatusDevice> StatusDeviceGet(int UserID, int TenantID, StatusDeviceParam Params)
        {
            StatusDevice _Item = default(StatusDevice);
            List<StatusDevice> Lista = new List<StatusDevice>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.StatusDeviceGet(UserID, TenantID, Params);
                while (oReader.Read())
                {
                    _Item = new StatusDevice();
                    _Item = PopulateFromReaderDevice(oReader);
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

        public List<StatusAlarm> StatusAlarmGet(int UserID, int TenantID, StatusAlarmParam Params)
        {
            StatusAlarm _Item = default(StatusAlarm);
            List<StatusAlarm> Lista = new List<StatusAlarm>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.StatusAlarmGet(UserID, TenantID, Params);
                while (oReader.Read())
                {
                    _Item = new StatusAlarm();
                    _Item = PopulateFromReaderAlarm(oReader);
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

        public List<StatusAttrib> StatusAttribGet(int UserID, int TenantID, StatusAttribParam Params)
        {
            StatusAttrib _Item = default(StatusAttrib);
            List<StatusAttrib> Lista = new List<StatusAttrib>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.StatusAttribGet(UserID, TenantID, Params);
                while (oReader.Read())
                {
                    _Item = new StatusAttrib();
                    _Item = PopulateFromReaderAttrib(oReader);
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

        public List<StatusHistory> StatusHistoryGet(int UserID, StatusHistoryParam Params)
        {
            StatusHistory _Item = default(StatusHistory);
            List<StatusHistory> Lista = new List<StatusHistory>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.StatusHistoryGet(UserID, Params);
                while (oReader.Read())
                {
                    _Item = new StatusHistory();
                    _Item = PopulateFromReaderHistory(oReader);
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

        public List<StatusClassHistory> StatusClassHistoryGet(StatusClassHistoryParam Params)
        {
            StatusClassHistory _Item = default(StatusClassHistory);
            List<StatusClassHistory> Lista = new List<StatusClassHistory>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.StatusClassHistoryGet(Params);

                while (oReader.Read())
                {
                    _Item = new StatusClassHistory();
                    _Item = PopulateFromReaderClassHistory(oReader);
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

        public List<StatusClassHistory> StatusClassHistoryGetNotify(StatusClassHistoryParam Params)
        {
            StatusClassHistory _Item = default(StatusClassHistory);
            List<StatusClassHistory> Lista = new List<StatusClassHistory>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.StatusClassHistoryGetNotify(Params);

                while (oReader.Read())
                {
                    _Item = new StatusClassHistory();
                    _Item = PopulateFromReaderClassHistory(oReader);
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

        public List<StatusMaintenance> StatusManintenanceGet(int UserID, int TenantID, int DeviceID, int LocationID)
        {
            StatusMaintenance _Item = default(StatusMaintenance);
            List<StatusMaintenance> Lista = new List<StatusMaintenance>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.StatusManintenanceGet(UserID, TenantID, DeviceID, LocationID);

                while (oReader.Read())
                {
                    _Item = new StatusMaintenance();
                    _Item = PopulateFromReaderMaint(oReader);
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

        public List<StatusAlarmNotifyLevel> StatusAlarmNotifyLevelGet()
        {
            StatusAlarmNotifyLevel _Item = default(StatusAlarmNotifyLevel);
            List<StatusAlarmNotifyLevel> Lista = new List<StatusAlarmNotifyLevel>();
            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.StatusAlarmNotifyLevelGet();
                while (oReader.Read())
                {
                    _Item = new StatusAlarmNotifyLevel();
                    _Item = PopulateFromReaderAlarmLevel(oReader);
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

        public StatusAttrib StatusDisplayGet(StatusUpdParams Params)
        {
            StatusAttrib _Item = default(StatusAttrib);


            SqlDataReader oReader;

            try
            {
                oReader = ItemDAL.StatusDisplayGet(Params);
                oReader.Read();
                _Item = new StatusAttrib();
                _Item = PopulateFromReaderAttrib(oReader);
                oReader.Close();
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return _Item;
        }

        public int StatusUpd(int UserID, StatusUpdParams Params, ref int[] SiteID, ref int[] CmdPmlDeviceID, ref int StatusHistoryID, ref string[] Commands)
        {
            return ItemDAL.StatusUpd(UserID, Params, ref SiteID, ref CmdPmlDeviceID, ref StatusHistoryID, ref Commands);
        }

        public int StatusClassUpd(int StatusHistoryID)
        {
            return ItemDAL.StatusUpdClass(StatusHistoryID);
        }


        public int StatusAlarmStateUpd(int UserID, int StatusID, int AlarmStateID)
        {
            return ItemDAL.StatusAlarmStateUpd(UserID, StatusID, AlarmStateID);
        }

        public int StatusNotifiedUpd(String StatusID)
        {
            return ItemDAL.StatusNotifiedUpd(StatusID);
        }

        public int StatusHistoryBackup(int RetentionDays, bool CleanHistory, bool BackupHistory)
        {
            return ItemDAL.StatusHistoryBackup(RetentionDays, CleanHistory, BackupHistory);
        }

        public void StatusDelayedExec(ref int[] SiteID, ref int[] CmdPmlDeviceID)
        {
            ItemDAL.StatusDelayedExec(ref SiteID, ref CmdPmlDeviceID);
        }

        public int StatusClassHistoryNotifyUpd(int StatusHistoryID, DateTime FeedbackDate)
        {
            return ItemDAL.StatusClassHistoryNotifyUpd(StatusHistoryID, FeedbackDate);
        }

        public int StatusHistoryUserFeedbackUpd(int StatusHID, int UserID, int RoleID, DateTime FeedbackDate)
        {
            return ItemDAL.StatusHistoryUserFeedbackUpd(StatusHID, UserID, RoleID, FeedbackDate);
        }


        StatusDevice PopulateFromReaderDevice(SqlDataReader dr)
        {
            StatusDevice Item = new StatusDevice();
            Item.AreaID = Util.NullNumberToZero(dr["AreaID"]);
            Item.DeviceID = Util.NullNumberToZero(dr["DeviceID"]);
            Item.ElementID = Util.NullStringToEmpty(dr["ElementID"]);
            Item.DeviceName = Util.NullStringToEmpty(dr["DeviceName"]);
            Item.IsArea = Util.NullBooleanToFalse(dr["IsArea"]);
            Item.AreaIsPhysical = Util.NullBooleanToFalse(dr["AreaIsPhysical"]);
            Item.FromParent = Util.NullBooleanToFalse(dr["FromParent"]);
            Item.FromChildren = Util.NullBooleanToFalse(dr["FromChildren"]);
            Item.StatusDeviceParentID = Util.NullNumberToZero(dr["StatusDeviceParentID"]);
            Item.StatusDeviceChildID = Util.NullNumberToZero(dr["StatusDeviceChildID"]);
            Item.StatusDeviceParentName = Util.NullStringToEmpty(dr["StatusDeviceParentName"]);
            Item.StatusDeviceChildName = Util.NullStringToEmpty(dr["StatusDeviceChildName"]);
            Item.AreaPolygon = Util.NullStringToEmpty(dr["AreaPolygon"]);
            Item.StatusDescr = Util.NullStringToEmpty(dr["StatusDescr"]);
            Item.AlarmArea = Util.NullBooleanToFalse(dr["AlarmArea"]);
            Item.DeviceSerialNumb = Util.NullStringToEmpty(dr["DeviceSerialNumb"]);
            Item.DeviceTypeID = Util.NullNumberToZero(dr["DeviceTypeID"]);
            Item.DeviceTypeName = Util.NullStringToEmpty(dr["DeviceTypeName"]);
            Item.IconId = Util.NullNumberToZero(dr["IconId"]);
            Item.IconImgId = Util.NullNumberToZero(dr["IconImgId"]);
            Item.StatusAttribID = Util.NullNumberToZero(dr["StatusAttribID"]);
            Item.StatusMultiAttribID = Util.NullNumberToZero(dr["StatusMultiAttribID"]);
            Item.MultiAttribName = Util.NullStringToEmpty(dr["MultiAttribName"]);
            Item.StatusMultiAttribStateID = Util.NullNumberToZero(dr["StatusMultiAttribStateID"]);
            Item.MultiAttribStateName = Util.NullStringToEmpty(dr["MultiAttribStateName"]);
            Item.MultiAttribStatePriorityID = Util.NullNumberToZero(dr["MultiAttribStatePriorityID"]);
            Item.StatePriorityName = Util.NullStringToEmpty(dr["StatePriorityName"]);
            Item.MarkerColor = Util.NullStringToEmpty(dr["MarkerColor"]);
            Item.TextColor = Util.NullStringToEmpty(dr["TextColor"]);
            Item.TextBgColor = Util.NullStringToEmpty(dr["TextBgColor"]);
            Item.DeviceModelID = Util.NullNumberToZero(dr["DeviceModelID"]);
            Item.DeviceModelName = Util.NullStringToEmpty(dr["DeviceModelName"]);
            Item.DeviceClassID = Util.NullNumberToZero(dr["DeviceClassID"]);
            Item.DeviceClassName = Util.NullStringToEmpty(dr["DeviceClassName"]);
            Item.TagID = Util.NullNumberToZero(dr["TagID"]);
            Item.TagName = Util.NullStringToEmpty(dr["TagName"]);
            Item.SiteID = Util.NullNumberToZero(dr["SiteID"]);
            Item.LocationID = Util.NullNumberToZero(dr["LocationID"]);
            Item.DeviceSubLocationID = Util.NullNumberToZero(dr["SubLocationID"]);
            Item.DeviceParentLocationID = Util.NullNumberToZero(dr["ParentLocationID"]);
            Item.LocationName = Util.NullStringToEmpty(dr["LocationName"]);
            Item.PlanID = Util.NullNumberToZero(dr["PlanID"]);
            Item.PlanName = Util.NullStringToEmpty(dr["PlanName"]);
            Item.DeviceParentID = Util.NullNumberToZero(dr["DeviceParentID"]);
            Item.DeviceLinkID = Util.NullNumberToZero(dr["DeviceLinkID"]);
            Item.DevicePageUrl = Util.NullStringToEmpty(dr["DevicePageUrl"]);
            Item.DevicePlanPosX = Util.NullNumberToZero(dr["DevicePlanPosX"]);
            Item.DevicePlanPosY = Util.NullNumberToZero(dr["DevicePlanPosY"]);
            Item.DeviceSubPlanPosX = Util.NullNumberToZero(dr["DeviceSubPlanPosX"]);
            Item.DeviceSubPlanPosY = Util.NullNumberToZero(dr["DeviceSubPlanPosY"]);
            Item.DeviceShowPlan = Util.NullBooleanToFalse(dr["DeviceShowPlan"]);
            Item.DeviceShowTree = Util.NullBooleanToFalse(dr["DeviceShowTree"]);
            Item.NodeLevel = Util.NullNumberToZero(dr["NodeLevel"]);
            return Item;
        }

        StatusAlarm PopulateFromReaderAlarm(SqlDataReader dr)
        {
            StatusAlarm Item = new StatusAlarm();
            Item.StatusID = Util.NullNumberToZero(dr["StatusID"]);
            Item.StatusUpdate = Util.NullDateTimeToDBNull(dr["StatusUpdate"]);
            Item.Elapsed = Util.NullNumberToZero(dr["Elapsed"]);
            Item.AreaID = Util.NullNumberToZero(dr["AreaID"]);
            Item.DeviceID = Util.NullNumberToZero(dr["DeviceID"]);
            Item.DeviceName = Util.NullStringToEmpty(dr["DeviceName"]);
            Item.IsArea = Util.NullBooleanToFalse(dr["IsArea"]);
            Item.StatusDescr = Util.NullStringToEmpty(dr["StatusDescr"]);
            Item.AlarmArea = Util.NullBooleanToFalse(dr["AlarmArea"]);
            Item.DeviceSerialNumb = Util.NullStringToEmpty(dr["DeviceSerialNumb"]);
            Item.DeviceTypeID = Util.NullNumberToZero(dr["DeviceTypeID"]);
            Item.DeviceTypeName = Util.NullStringToEmpty(dr["DeviceTypeName"]);
            Item.IconId = Util.NullNumberToZero(dr["IconId"]);
            Item.StatusAttribID = Util.NullNumberToZero(dr["StatusAttribID"]);
            Item.StatusMultiAttribID = Util.NullNumberToZero(dr["StatusMultiAttribID"]);
            Item.MultiAttribName = Util.NullStringToEmpty(dr["MultiAttribName"]);
            Item.StatusMultiAttribStateID = Util.NullNumberToZero(dr["StatusMultiAttribStateID"]);
            Item.MultiAttribStateName = Util.NullStringToEmpty(dr["MultiAttribStateName"]);
            Item.MultiAttribStatePriorityID = Util.NullNumberToZero(dr["MultiAttribStatePriorityID"]);
            Item.StatePriorityName = Util.NullStringToEmpty(dr["StatePriorityName"]);
            Item.AlarmStateID = Util.NullNumberToZero(dr["AlarmStateID"]);
            Item.AlarmStateName = Util.NullStringToEmpty(dr["AlarmStateName"]);
            Item.StatusProcedureID = Util.NullNumberToZero(dr["StatusProcedureID"]);
            Item.StatusProcedureMandatory = Util.NullBooleanToFalse(dr["StatusProcedureMandatory"]);
            Item.MarkerColor = Util.NullStringToEmpty(dr["MarkerColor"]);
            Item.TextColor = Util.NullStringToEmpty(dr["TextColor"]);
            Item.TextBgColor = Util.NullStringToEmpty(dr["TextBgColor"]);
            Item.CamRecRequestID = Util.NullNumberToZero(dr["CamRecRequestID"]);
            Item.StatusStatusHistoryID = Util.NullNumberToZero(dr["StatusStatusHistoryID"]);
            Item.DeviceModelID = Util.NullNumberToZero(dr["DeviceModelID"]);
            Item.DeviceModelName = Util.NullStringToEmpty(dr["DeviceModelName"]);
            Item.DeviceClassID = Util.NullNumberToZero(dr["DeviceClassID"]);
            Item.DeviceClassName = Util.NullStringToEmpty(dr["DeviceClassName"]);
            Item.TagID = Util.NullNumberToZero(dr["TagID"]);
            Item.TagName = Util.NullStringToEmpty(dr["TagName"]);
            Item.SiteID = Util.NullNumberToZero(dr["SiteID"]);
            Item.SiteName = Util.NullStringToEmpty(dr["SiteName"]);
            Item.LocationID = Util.NullNumberToZero(dr["LocationID"]);
            Item.SubLocationID = Util.NullNumberToZero(dr["SubLocationID"]);
            Item.ParentLocationID = Util.NullNumberToZero(dr["ParentLocationID"]);
            Item.LocationName = Util.NullStringToEmpty(dr["LocationName"]);
            Item.PlanID = Util.NullNumberToZero(dr["PlanID"]);
            Item.PlanName = Util.NullStringToEmpty(dr["PlanName"]);
            Item.DeviceParentID = Util.NullNumberToZero(dr["DeviceParentID"]);
            Item.NodeLevel = Util.NullNumberToZero(dr["NodeLevel"]);
            return Item;
        }

        StatusAttrib PopulateFromReaderAttrib(SqlDataReader dr)
        {
            StatusAttrib Item = new StatusAttrib();
            Item.DeviceID = Util.NullNumberToZero(dr["DeviceID"]);
            Item.DeviceName = Util.NullStringToEmpty(dr["DeviceName"]);
            Item.DeviceTypeID = Util.NullNumberToZero(dr["DeviceTypeID"]);
            Item.DeviceTypeName = Util.NullStringToEmpty(dr["DeviceTypeName"]);
            Item.MultiAttribID = Util.NullNumberToZero(dr["MultiAttribID"]);
            Item.MultiAttribStateID = Util.NullNumberToZero(dr["MultiAttribStateID"]);
            Item.MultiAttribStateName = Util.NullStringToEmpty(dr["MultiAttribStateName"]);
            Item.DeviceModelID = Util.NullNumberToZero(dr["DeviceModelID"]);
            Item.TagID = Util.NullNumberToZero(dr["TagID"]);
            Item.TagName = Util.NullStringToEmpty(dr["TagName"]);
            Item.DeviceParentID = Util.NullNumberToZero(dr["DeviceParentID"]);
            Item.AttribID = Util.NullNumberToZero(dr["AttribID"]);
            Item.AttribName = Util.NullStringToEmpty(dr["AttribName"]);
            Item.DisplayValue = Util.NullStringToEmpty(dr["DisplayValue"]);
            Item.ValueTypeID = Util.NullNumberToZero(dr["ValueTypeID"]);
            Item.StatusValueInteger = Util.NullNumberToZero(dr["StatusValueInteger"]);
            Item.StatusValueDecimal = Util.NullDecimalToZero(dr["StatusValueDecimal"]);
            Item.StatusValueVarchar = Util.NullStringToEmpty(dr["StatusValueVarchar"]);
            Item.StatusValueDateTime = Util.NullDateTimeToDBNull(dr["StatusValueDateTime"]);
            Item.ValueTypeRegEx = Util.NullStringToEmpty(dr["ValueTypeRegEx"]);
            Item.ToolTip = Util.NullBooleanToFalse(dr["AttribAssignToolTip"]);
            Item.ToolTipOrder = Util.NullNumberToZero(dr["ToolTipOrder"]);
            Item.ValueTypeDataTypeID = Util.NullNumberToZero(dr["ValueTypeDataTypeID"]);
            return Item;
        }

        StatusHistory PopulateFromReaderHistory(SqlDataReader dr)
        {
            StatusHistory Item = new StatusHistory();
            Item.StatusHistoryID = Util.NullNumberToZero(dr["StatusHistoryID"]);
            Item.StatusHistoryDate = Util.NullDateTimeToDBNull(dr["StatusHistoryDate"]);
            Item.StatusHistoryEndDate = Util.NullDateTimeToDBNull(dr["StatusHistoryEndDate"]);
            Item.Elapsed = Util.NullNumberToZero(dr["Elapsed"]);
            Item.UserID = Util.NullNumberToZero(dr["UserID"]);
            Item.UserName = Util.NullStringToEmpty(dr["UserName"]);
            Item.DeviceID = Util.NullNumberToZero(dr["DeviceID"]);
            Item.DeviceName = Util.NullStringToEmpty(dr["DeviceName"]);
            Item.DeviceSerialNumb = Util.NullStringToEmpty(dr["DeviceSerialNumb"]);
            Item.DeviceTypeID = Util.NullNumberToZero(dr["DeviceTypeID"]);
            Item.DeviceTypeName = Util.NullStringToEmpty(dr["DeviceTypeName"]);
            Item.IconId = Util.NullNumberToZero(dr["IconId"]);
            Item.DeviceModelID = Util.NullNumberToZero(dr["DeviceModelID"]);
            Item.DeviceModelName = Util.NullStringToEmpty(dr["DeviceModelName"]);
            Item.DeviceClassID = Util.NullNumberToZero(dr["DeviceClassID"]);
            Item.DeviceClassName = Util.NullStringToEmpty(dr["DeviceClassName"]);
            Item.TagID = Util.NullNumberToZero(dr["TagID"]);
            Item.TagName = Util.NullStringToEmpty(dr["TagName"]);
            Item.AttribID = Util.NullNumberToZero(dr["AttribID"]);
            Item.AttribName = Util.NullStringToEmpty(dr["AttribName"]);
            Item.ValueTypeID = Util.NullNumberToZero(dr["ValueTypeID"]);
            Item.MultiAttribID = Util.NullNumberToZero(dr["MultiAttribID"]);
            Item.MultiAttribName = Util.NullStringToEmpty(dr["MultiAttribName"]);
            Item.MultiAttribStateID = Util.NullNumberToZero(dr["MultiAttribStateID"]);
            Item.MultiAttribStateName = Util.NullStringToEmpty(dr["MultiAttribStateName"]);
            Item.StatusHistoryValueInteger = Util.NullNumberToZero(dr["StatusHistoryValueInteger"]);
            Item.StatusHistoryValueDecimal = Util.NullNumberToZero(dr["StatusHistoryValueDecimal"]);
            Item.StatusHistoryValueVarchar = Util.NullStringToEmpty(dr["StatusHistoryValueVarchar"]);
            Item.StatusHistoryValueDateTime = Util.NullDateTimeToDBNull(dr["StatusHistoryValueDateTime"]);
            Item.DisplayValue = Util.NullStringToEmpty(dr["DisplayValue"]);
            Item.ValueTypeRegEx = Util.NullStringToEmpty(dr["ValueTypeRegEx"]);
            Item.ValueMandatory = Util.NullBooleanToFalse(dr["ValueMandatory"]);
            Item.StatePriorityID = Util.NullNumberToZero(dr["StatePriorityID"]);
            Item.AlarmStateID = Util.NullNumberToZero(dr["AlarmStateID"]);
            Item.AlarmStateName = Util.NullStringToEmpty(dr["AlarmStateName"]);
            Item.StatePriorityColorText = Util.NullStringToEmpty(dr["StatePriorityColorText"]);
            Item.StatePriorityColorBg = Util.NullStringToEmpty(dr["StatePriorityColorBg"]);
            Item.StatePriorityColorMarker = Util.NullStringToEmpty(dr["StatePriorityColorMarker"]);
            Item.CamRecRequestID = Util.NullNumberToZero(dr["CamRecRequestID"]);
            Item.SiteID = Util.NullNumberToZero(dr["SiteID"]);
            Item.SiteName = Util.NullStringToEmpty(dr["SiteName"]);
            Item.LocationID = Util.NullNumberToZero(dr["LocationID"]);
            Item.LocationName = Util.NullStringToEmpty(dr["LocationName"]);
            Item.PlanID = Util.NullNumberToZero(dr["PlanID"]);
            Item.PlanName = Util.NullStringToEmpty(dr["PlanName"]);
            Item.StatusHistoryInfo = Util.NullStringToEmpty(dr["StatusHistoryInfo"]);
            Item.DeviceParentID = Util.NullNumberToZero(dr["DeviceParentID"]);
            Item.StatusHistoryStatusID = Util.NullNumberToZero(dr["StatusHistoryStatusID"]);
            Item.NodeLevel = Util.NullNumberToZero(dr["NodeLevel"]);

            if (Util.ColumnExists(dr, "MultiAttribStateClassDescr"))
                Item.MultiAttribStateClassDescr = Util.NullStringToEmpty(dr["MultiAttribStateClassDescr"]);

            if (Util.ColumnExists(dr, "MultiAttribStateClassName"))
                Item.MultiAttribStateClassName = Util.NullStringToEmpty(dr["MultiAttribStateClassName"]);

            if (Util.ColumnExists(dr, "StatusHistoryMultiAttribStateClassID"))
                Item.StatusHistoryMultiAttribStateClassID = Util.NullNumberToZero(dr["StatusHistoryMultiAttribStateClassID"]);

            if (Util.ColumnExists(dr, "StatusHistoryFeedbackDate"))
                Item.StatusHistoryFeedbackDate = Util.NullDateTimeToDBNull(dr["StatusHistoryFeedbackDate"]);
            if (Util.ColumnExists(dr, "StatusHistoryUserFeedbackID"))
                Item.StatusHistoryUserFeedbackID = Util.NullNumberToZero(dr["StatusHistoryUserFeedbackID"]);
            if (Util.ColumnExists(dr, "StatusHistoryUserFeedbackRole"))
                Item.StatusHistoryUserFeedbackRole = Util.NullNumberToZero(dr["StatusHistoryUserFeedbackRole"]);
            if (Util.ColumnExists(dr, "StatusHistoryUserFeedbackName"))
                Item.StatusHistoryUserFeedbackName = Util.NullStringToEmpty(dr["StatusHistoryUserFeedbackName"]);
            if (Util.ColumnExists(dr, "StatusHistoryUserFeedbackDate"))
            {
                var date = Util.NullDateTimeToDBNull(dr["StatusHistoryUserFeedbackDate"]);
                if (date.HasValue)
                {
                    Item.StatusHistoryUserFeedbackDate = date.Value.ToLocalTime();
                }
            }
            Item.TotalPages = Util.NullNumberToZero(dr["TotalPages"]);
            Item.TotalCount = Util.NullNumberToZero(dr["TotalCount"]);
            return Item;
        }

        StatusClassHistory PopulateFromReaderClassHistory(SqlDataReader dr)
        {
            StatusClassHistory Item = new StatusClassHistory();
            Item.StatusHistoryID = Util.NullNumberToZero(dr["StatusHistoryID"]);
            Item.StatusHistoryDate = Util.NullDateTimeToDBNull(dr["StatusHistoryDate"]);
            Item.StatusHistoryEndDate = Util.NullDateTimeToDBNull(dr["StatusHistoryEndDate"]);
            Item.DeviceID = Util.NullNumberToZero(dr["DeviceID"]);
            Item.DeviceName = Util.NullStringToEmpty(dr["DeviceName"]);
            Item.AttribID = Util.NullNumberToZero(dr["AttribID"]);
            Item.AttribName = Util.NullStringToEmpty(dr["AttribName"]);
            Item.MultiAttribStateID = Util.NullNumberToZero(dr["MultiAttribStateID"]);
            Item.MultiAttribStateName = Util.NullStringToEmpty(dr["MultiAttribStateName"]);
            Item.DisplayValue = Util.NullStringToEmpty(dr["DisplayValue"]);
            Item.MultiAttribStateClassID = Util.NullNumberToZero(dr["MultiAttribStateClassID"]);
            Item.MultiAttribStateClassName = Util.NullStringToEmpty(dr["MultiAttribStateClassName"]);
            Item.MultiAttribStateClassDescr = Util.NullStringToEmpty(dr["MultiAttribStateClassDescr"]);
            Item.CamRecRequestID = Util.NullNumberToZero(dr["CamRecRequestID"]);
            if (Util.ColumnExists(dr, "StatusHistoryFeedbackDate"))
                Item.StatusHistoryFeedbackDate = Util.NullDateTimeToDBNull(dr["StatusHistoryFeedbackDate"]);
            return Item;
        }

        StatusAlarmNotifyLevel PopulateFromReaderAlarmLevel(SqlDataReader dr)
        {
            StatusAlarmNotifyLevel Item = new StatusAlarmNotifyLevel();
            Item.StatusID = Util.NullNumberToZero(dr["StatusID"]);
            Item.StatusStatusHistoryID = Util.NullNumberToZero(dr["StatusStatusHistoryID"]);
            Item.DeviceID = Util.NullNumberToZero(dr["DeviceID"]);
            Item.DeviceName = Util.NullStringToEmpty(dr["DeviceName"]);
            Item.MultiAttribID = Util.NullNumberToZero(dr["MultiAttribID"]);
            Item.MultiAttribName = Util.NullStringToEmpty(dr["MultiAttribName"]);
            Item.MultiAttribStateID = Util.NullNumberToZero(dr["MultiAttribStateID"]);
            Item.MultiAttribStateName = Util.NullStringToEmpty(dr["MultiAttribStateName"]);
            Item.NotifyLevelID = Util.NullNumberToZero(dr["NotifyLevelID"]);
            Item.NotifyActionID = Util.NullNumberToZero(dr["NotifyActionID"]);
            Item.NotifyActionName = Util.NullStringToEmpty(dr["NotifyActionName"]);
            Item.StatusNotified = Util.NullBooleanToFalse(dr["StatusNotified"]);
            Item.TimeSlotOk = Util.NullBooleanToFalse(dr["TimeSlotOk"]);

            Item.UserName = Util.NullStringToEmpty(dr["UserName"]);
            Item.UserNotifyEmail = Util.NullStringToEmpty(dr["UserNotifyEmail"]);
            Item.UserNotifyEmailOn = Util.NullBooleanToFalse(dr["UserNotifyEmailOn"]);
            Item.UserNotifySms = Util.NullStringToEmpty(dr["UserNotifySms"]);
            Item.UserNotifySmsOn = Util.NullBooleanToFalse(dr["UserNotifySmsOn"]);
            Item.UserNotifyTelegram = Util.NullStringToEmpty(dr["UserNotifyTelegram"]);
            Item.UserNotifyTelegramOn = Util.NullBooleanToFalse(dr["UserNotifyTelegramOn"]);
            return Item;
        }

        StatusMaintenance PopulateFromReaderMaint(SqlDataReader dr)
        {
            StatusMaintenance Item = new StatusMaintenance();
            Item.DeviceID = Util.NullNumberToZero(dr["DeviceID"]);
            Item.DeviceName = Util.NullStringToEmpty(dr["DeviceName"]);
            Item.DeviceTypeID = Util.NullNumberToZero(dr["DeviceTypeID"]);
            Item.DeviceTypeName = Util.NullStringToEmpty(dr["DeviceTypeName"]);
            Item.DeviceClassID = Util.NullNumberToZero(dr["DeviceClassID"]);
            Item.LocationID = Util.NullNumberToZero(dr["LocationID"]);
            Item.DeviceTypeIconID = Util.NullNumberToZero(dr["DeviceTypeIconID"]);
            Item.DeviceOnMaintenanceDate = Util.NullDateTimeToMin(dr["DeviceOnMaintenanceDate"]);
            return Item;
        }
    }
}
