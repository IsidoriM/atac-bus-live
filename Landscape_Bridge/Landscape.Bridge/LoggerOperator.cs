using Landscape.DB.BLL;
using Landscape.DB.DML;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using File = System.IO.File;

namespace Landscape.Server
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
            
        }
        public void SetNewValue(int entityId, int optEntityId = default(int), LoggerOperatorAcsUserBadge ubNew = null)
        {
        }

        public void StoreLog()
        {
           
        }
        public static void StaticLog(Crud crud, Entity entity, string entityID, string entityName, object entityOld, object entityNew,
            int userID, int roleID, int tenantID)
        {
        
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