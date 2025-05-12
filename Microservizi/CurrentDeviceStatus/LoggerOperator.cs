using Landscape.DB.BLL;
using Landscape.DB.DML;
using Landscape.LogController;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using File = System.IO.File;

namespace Landscape.CurrentDeviceStatus
{
    public class LoggerOperator
    {
        private Crud crud;
        private Entity entity;
        private string entityID;
        private string entityName;
        private Object oldValue = null;
        private Object newValue = null;
        private int userID;
        private int roleID;
        private int tenantID;
        private BLLBase bll;

        public enum Crud
        {
            CREATE,
            READ,
            UPDATE,
            DELETE,
            LOGIN,
            FEEDBACK
        }
        public enum Entity
        {
            USER,
            TENANT,
            DEVICE,
            SITE,
            PLAN,
            LOCATION,
            ACS_HOLIDAY,
            ACS_TIME,
            ACS_ZONE,
            ACS_CATEGORY,
            ACS_BADGE,
            ACS_USER,
            IMPORT_ACS_BADGE,
            IMPORT_ACS_USER,
            STATUS_HISTORY,
        }
        public LoggerOperator(Crud crud, Entity entity, int userID, int roleID, int tenantID, BLLBase bll)
        {
            this.crud = crud;
            this.entity = entity;
            this.userID = userID;
            this.roleID = roleID;
            this.tenantID = tenantID;
            this.bll = bll;

            //Log.WriteInfo( $"LoggerOperator() => CRUD: {Enum.GetName(typeof(Crud), crud)}   ENTITY: {Enum.GetName(typeof(Entity), entity)}   USERID: {userID}   TENANTID: {tenantID}" );
        }
        public void SetOldValue(int entityId, int optEntityId = default(int), LoggerOperatorAcsUserBadge ubOld = null)
        {
            try
            {
                if (this.roleID == (int)Const.UserRoles.SystemRole)
                    return;
                if (this.bll is Tenant_BLL tenant_bll)
                {
                    var res = tenant_bll.TenantGet(0, entityId, null, 0, 0)[0];
                    oldValue = res;
                    if (this.crud == Crud.DELETE)
                    {
                        this.entityID = res.TenantID.Value.ToString(); this.entityName = res.TenantName;
                    }
                }
                else if (this.bll is Device_BLL device_bll)
                {
                    int UserID = this.userID;
                    int TenantID = this.roleID == (int)Const.UserRoles.Admin ? -1 : this.tenantID;
                    var res = device_bll.DeviceGet(UserID, TenantID, entityId, 0, 0, 0, 0, 0, 0, 0, 0, null, null, null)[0];
                    oldValue = res;
                    if (this.crud == Crud.DELETE)
                    {
                        this.entityID = res.DeviceID.Value.ToString(); this.entityName = res.DeviceName;
                    }
                }
                else if (this.bll is Status_BLL statusAttrib_bll)
                {
                    int UserID = this.userID;
                    int TenantID = this.roleID == (int)Const.UserRoles.Admin ? -1 : this.tenantID;
                    var sap = new StatusAttribParam();
                    sap.DeviceID = entityId;
                    //sap.AttribID = optEntityId;
                    var res = statusAttrib_bll.StatusAttribGet(UserID, TenantID, sap).Where(x => x.AttribID == optEntityId).FirstOrDefault();
                    if (res == null)
                        return;
                    oldValue = res;
                    if (this.crud == Crud.DELETE)
                    {
                        this.entityID = res.DeviceID + "§" + res.AttribID; this.entityName = res.DeviceName + "§" + res.AttribName;
                    }
                }
                else if (this.bll is Site_BLL site_bll)
                {
                    int UserID = this.userID;
                    int TenantID = this.roleID == (int)Const.UserRoles.Admin ? -1 : this.tenantID;
                    var res = site_bll.SiteGet(UserID, TenantID, entityId, null, null, null, null, 0, 0)[0];
                    oldValue = res;
                    if (this.crud == Crud.DELETE)
                    {
                        this.entityID = res.SiteID.Value.ToString(); this.entityName = res.SiteName;
                    }
                }
                else if (this.bll is Plan_BLL plan_bll)
                {
                    var res = plan_bll.PlanGet(this.userID, entityId, 0, 0, 0, null, null)[0];
                    oldValue = res;
                    if (this.crud == Crud.DELETE)
                    {
                        this.entityID = res.PlanID.Value.ToString(); this.entityName = res.PlanName;
                    }
                }
                else if (this.bll is Location_BLL location_bll)
                {
                    int UserID = this.userID;
                    int TenantID = this.roleID == (int)Const.UserRoles.Admin ? -1 : this.tenantID;
                    var res = location_bll.LocationGet(UserID, TenantID, entityId, 0, 0, 0, 0, 0, null)[0];
                    oldValue = res;
                    if (this.crud == Crud.DELETE)
                    {
                        this.entityID = res.LocationID.Value.ToString(); this.entityName = res.LocationName;
                    }
                }
                else if (this.bll is User_BLL user_bll)
                {
                    var res = user_bll.UserGet(-1, entityId, 0, 0, null, 0, 0, null, null, null)[0];
                    oldValue = res;
                    if (this.crud == Crud.DELETE)
                    {
                        this.entityID = res.UserID.ToString(); this.entityName = res.UserName;
                    }
                }
                else if (this.bll is AcsHoliday_BLL acsHoliday_bll)
                {
                    var res = acsHoliday_bll.AcsHolidayGet(entityId, null, null, 0, 0, 0, 0, 0)[0];
                    oldValue = res;
                    if (this.crud == Crud.DELETE)
                    {
                        this.entityID = res.AcsHolidayID.ToString(); this.entityName = res.AcsHolidayName;
                    }
                }
                else if (this.bll is AcsTime_BLL acsTime_bll)
                {
                    var res = acsTime_bll.AcsTimeGet(entityId, null, null, null, 0, 0)[0];
                    oldValue = res;
                    if (this.crud == Crud.DELETE)
                    {
                        this.entityID = res.AcsTimeID.ToString(); this.entityName = res.AcsTimeName;
                    }
                }
                else if (this.bll is AcsGateGroup_BLL acsGateGroup_bll)
                {
                    var res = acsGateGroup_bll.AcsGateGroupGet(this.userID, this.tenantID, entityId, null, 0, null, 0, 0)[0];
                    oldValue = res;
                    if (this.crud == Crud.DELETE)
                    {
                        this.entityID = res.AcsGateGroupID.ToString(); this.entityName = res.AcsGateGroupName;
                    }
                }
                else if (this.bll is AcsCategory_BLL acsCategory_bll)
                {
                    var res = acsCategory_bll.AcsCategoryGet(this.userID, this.tenantID, entityId, null, null, null, null, 0, 0)[0];
                    oldValue = res;
                    if (this.crud == Crud.DELETE)
                    {
                        this.entityID = res.AcsCategoryID.ToString(); this.entityName = res.AcsCategoryName;
                    }
                }
                else if (this.bll is AcsBadge_BLL acsBadge_bll)
                {
                    var res = acsBadge_bll.AcsBadgeGet(0, this.tenantID, entityId, null, null, null, 0, null, 0, 0, 0)[0];
                    oldValue = res;
                    if (this.crud == Crud.DELETE)
                    {
                        this.entityID = res.AcsBadgeID.ToString(); this.entityName = res.AcsBadgeCode;
                    }
                }
                else if (this.bll is AcsUser_BLL acsUser_bll)
                {
                    var res = acsUser_bll.AcsUserGet(entityId, null, null, null, null, null, null, null, null, null, null, null, null, null, 0, 0, 0, 0)[0];
                    oldValue = res;
                    if (this.crud == Crud.DELETE)
                    {
                        this.entityID = res.AcsUserID.ToString(); this.entityName = res.AcsUserFullName;
                    }
                }
                else if (this.bll is AcsUserBadge_BLL acsUserBadge_bll)
                {
                    oldValue = ubOld;
                    if (this.crud == Crud.DELETE)
                    {
                        this.entityID = ubOld.au.AcsUserID + "§" + ubOld.ab.AcsBadgeID; this.entityName = ubOld.au.AcsUserFullName + "§" + ubOld.ab.AcsBadgeTypeName + " - " + ubOld.ab.AcsBadgeSN; ;
                    }
                }
                else if (this.bll is Status_BLL status_bll)
                {
                    oldValue = entityId;
                    if (this.crud == Crud.DELETE)
                    {
                        this.entityID = entityId.ToString(); ;
                    }
                }
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR LoggerOperator.SetOldValue: " + e.Message, "SetOldValue", "LoggerOperator", "Landscape.CurrentDeviceStatus", e);
            }
        }
        public void SetNewValue(int entityId, int optEntityId = default(int), LoggerOperatorAcsUserBadge ubNew = null)
        {
            try
            {
                if (this.roleID == (int)Const.UserRoles.SystemRole)
                    return;
                if (this.bll is Tenant_BLL tenant_bll)
                {
                    var res = tenant_bll.TenantGet(0, entityId, null, 0, 0)[0];
                    newValue = res;
                    if (this.crud == Crud.CREATE || this.crud == Crud.UPDATE)
                    {
                        this.entityID = res.TenantID.Value.ToString(); this.entityName = res.TenantName;
                    }
                }
                else if (this.bll is Device_BLL device_bll)
                {
                    int UserID = this.userID;
                    int TenantID = this.roleID == (int)Const.UserRoles.Admin ? -1 : this.tenantID;
                    var res = device_bll.DeviceGet(UserID, TenantID, entityId, 0, 0, 0, 0, 0, 0, 0, 0, null, null, null)[0];
                    newValue = res;
                    if (this.crud == Crud.CREATE || this.crud == Crud.UPDATE)
                    {
                        this.entityID = res.DeviceID.Value.ToString(); this.entityName = res.DeviceName;
                    }
                }
                else if (this.bll is Status_BLL statusAttrib_bll)
                {
                    int UserID = this.userID;
                    int TenantID = this.roleID == (int)Const.UserRoles.Admin ? -1 : this.tenantID;
                    if (this.crud == Crud.FEEDBACK)
                    {
                        var res = statusAttrib_bll.StatusHistoryGet(userID, new StatusHistoryParam { StatusHistoryID = entityId, Tenants = new int[] { tenantID } })[0];
                        newValue = res;
                        this.entityID = res.StatusHistoryStatusID.ToString(); this.entityName = res.DeviceName + "§" + res.MultiAttribName + ": " + res.MultiAttribStateName;

                    }
                    else
                    {
                        var sap = new StatusAttribParam();
                        sap.DeviceID = entityId;
                        //sap.AttribID = optEntityId;
                        var res = statusAttrib_bll.StatusAttribGet(UserID, TenantID, sap).Where(x => x.AttribID == optEntityId).FirstOrDefault();

                        if(res == null)
                            return;

                        newValue = res;
                        if (this.crud == Crud.CREATE || this.crud == Crud.UPDATE)
                        {
                            this.entityID = res.DeviceID + "§" + res.AttribID; this.entityName = res.DeviceName + "§" + res.AttribName;
                        }
                    }
                }
                else if (this.bll is Site_BLL site_bll)
                {
                    int UserID = this.userID;
                    int TenantID = this.roleID == (int)Const.UserRoles.Admin ? -1 : this.tenantID;
                    var res = site_bll.SiteGet(UserID, TenantID, entityId, null, null, null, null, 0, 0)[0];
                    newValue = res;
                    if (this.crud == Crud.CREATE || this.crud == Crud.UPDATE)
                    {
                        this.entityID = res.SiteID.Value.ToString(); this.entityName = res.SiteName;
                    }
                }
                else if (this.bll is Plan_BLL plan_bll)
                {
                    var res = plan_bll.PlanGet(this.userID, entityId, 0, 0, 0, null, null)[0];
                    newValue = res;
                    if (this.crud == Crud.CREATE || this.crud == Crud.UPDATE)
                    {
                        this.entityID = res.PlanID.Value.ToString(); this.entityName = res.PlanName;
                    }
                }
                else if (this.bll is Location_BLL location_bll)
                {
                    int UserID = this.userID;
                    int TenantID = this.roleID == (int)Const.UserRoles.Admin ? -1 : this.tenantID;
                    var res = location_bll.LocationGet(UserID, TenantID, entityId, 0, 0, 0, 0, 0, null)[0];
                    newValue = res;
                    if (this.crud == Crud.CREATE || this.crud == Crud.UPDATE)
                    {
                        this.entityID = res.LocationID.Value.ToString(); this.entityName = res.LocationName;
                    }
                }
                else if (this.bll is User_BLL user_bll)
                {
                    var res = user_bll.UserGet(-1, entityId, 0, 0, null, 0, 0, null, null, null)[0];
                    newValue = res;
                    if (this.crud == Crud.CREATE || this.crud == Crud.UPDATE)
                    {
                        this.entityID = res.UserID.ToString(); this.entityName = res.UserName;
                    }
                }
                else if (this.bll is AcsHoliday_BLL acsHoliday_bll)
                {
                    var res = acsHoliday_bll.AcsHolidayGet(entityId, null, null, 0, 0, 0, 0, 0)[0];
                    newValue = res;
                    if (this.crud == Crud.CREATE || this.crud == Crud.UPDATE)
                    {
                        this.entityID = res.AcsHolidayID.ToString(); this.entityName = res.AcsHolidayName;
                    }
                }
                else if (this.bll is AcsTime_BLL acsTime_bll)
                {
                    var res = acsTime_bll.AcsTimeGet(entityId, null, null, null, 0, 0)[0];
                    newValue = res;
                    if (this.crud == Crud.CREATE || this.crud == Crud.UPDATE)
                    {
                        this.entityID = res.AcsTimeID.ToString(); this.entityName = res.AcsTimeName;
                    }
                }
                else if (this.bll is AcsGateGroup_BLL acsGateGroup_bll)
                {
                    var res = acsGateGroup_bll.AcsGateGroupGet(this.userID, this.tenantID, entityId, null, 0, null, 0, 0)[0];
                    newValue = res;
                    if (this.crud == Crud.CREATE || this.crud == Crud.UPDATE)
                    {
                        this.entityID = res.AcsGateGroupID.ToString(); this.entityName = res.AcsGateGroupName;
                    }
                }
                else if (this.bll is AcsCategory_BLL acsCategory_bll)
                {
                    var res = acsCategory_bll.AcsCategoryGet(this.userID, this.tenantID, entityId, null, null, null, null, 0, 0)[0];
                    newValue = res;
                    if (this.crud == Crud.CREATE || this.crud == Crud.UPDATE)
                    {
                        this.entityID = res.AcsCategoryID.ToString(); this.entityName = res.AcsCategoryName;
                    }
                }
                else if (this.bll is AcsBadge_BLL acsBadge_bll)
                {
                    var res = acsBadge_bll.AcsBadgeGet(0, this.tenantID, entityId, null, null, null, 0, null, 0, 0, 0)[0];
                    newValue = res;
                    if (this.crud == Crud.CREATE || this.crud == Crud.UPDATE)
                    {
                        this.entityID = res.AcsBadgeID.ToString(); this.entityName = res.AcsBadgeCode;
                    }
                }
                else if (this.bll is AcsUser_BLL acsUser_bll)
                {
                    var res = acsUser_bll.AcsUserGet(entityId, null, null, null, null, null, null, null, null, null, null, null, null, null, 0, 0, 0, 0)[0];
                    newValue = res;
                    if (this.crud == Crud.CREATE || this.crud == Crud.UPDATE)
                    {
                        this.entityID = res.AcsUserID.ToString(); this.entityName = res.AcsUserFullName;
                    }
                }
                else if (this.bll is AcsUserBadge_BLL acsUserBadge_bll)
                {
                    newValue = ubNew;
                    if (this.crud == Crud.CREATE || this.crud == Crud.UPDATE)
                    {
                        this.entityID = ubNew.au.AcsUserID + "§" + ubNew.ab.AcsBadgeID; this.entityName = ubNew.au.AcsUserFullName + "§" + ubNew.ab.AcsBadgeTypeName + " - " + ubNew.ab.AcsBadgeSN;
                    }
                }
                else if (this.bll is Status_BLL status_BLL)
                {

                }
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR LoggerOperator.SetNewValue: " + e.Message, "SetNewValue", "LoggerOperator", "Landscape.CurrentDeviceStatus", e);
            }
        }

        public void StoreLog()
        {
            if (this.roleID == (int)Const.UserRoles.SystemRole)
                return;
            StaticLog(
                this.crud,
                this.entity,
                this.entityID,
                this.entityName,
                this.oldValue,
                this.newValue,
                this.userID,
                this.roleID,
                this.tenantID
                );
        }
        public static void StaticLog(Crud crud, Entity entity, string entityID, string entityName, object entityOld, object entityNew,
            int userID, int roleID, int tenantID)
        {
            try
            {
                if (roleID == (int)Const.UserRoles.SystemRole)
                    return;
                int result;
                LogOperator item = new LogOperator();
                item.LogOperatorOperation = crud.ToString();
                item.LogOperatorEntity = entity.ToString();
                item.LogOperatorEntityID = entityID;
                item.LogOperatorEntityName = entityName;
                item.LogOperatorEntityOld = Newtonsoft.Json.JsonConvert.SerializeObject(entityOld);
                item.LogOperatorEntityNew = Newtonsoft.Json.JsonConvert.SerializeObject(entityNew);
                item.LogOperatorUserID = userID;
                item.LogOperatorRoleID = roleID;
                item.LogOperatorTenantID = tenantID;

                if (item.LogOperatorEntityID is null || item.LogOperatorEntityName is null)
                    return;

                LogOperator_BLL LogOperator_bll = new LogOperator_BLL();
                result = LogOperator_bll.LogOperatorUpd(item);
                LogOperator_bll.CloseConnection();


            }
            catch (Exception e)
            {
                Log.WriteError("ERROR LoggerOperator.StaticLog: " + e.Message, "StaticLog", "LoggerOperator", "Landscape.CurrentDeviceStatus", e);
            }
        }

        public static void DumpLog()
        {
            //using (StreamReader r = File.OpenText(@"C:\Users\daniele.riccio\Documents\logDaniele.txt"))
            //{
            //    string line;
            //    while ((line = r.ReadLine()) != null)
            //    {
            //        Console.WriteLine(line);
            //    }
            //}
        }
    }
}

public class LoggerOperatorAcsUserBadge
{
    public AcsUserBadge aub;
    public AcsUser au;
    public AcsBadge ab;
    public LoggerOperatorAcsUserBadge()
    {

    }
}