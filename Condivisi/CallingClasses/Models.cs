using Landscape.DB.DML;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WriteLog.Models;

namespace CallingClasses
{
    public partial class acsAccess
    {
        public acsAccess()
        {
        }
        public AcsAccessGetParam param { get; set; }
        public int UserID { get; set; }
    }

    public partial class acsAccessGet
    {
        public acsAccessGet()
        {
        }
        public AcsAreaAccessGetParam param { get; set; }
        public int UserID { get; set; }
    }

    public partial class acsBadge
    {
        public acsBadge()
        {
        }
        public AcsBadge item { get; set; }
        public int UserID { get; set; }
        public int RoleID { get; set; }
        public int TenantID { get; set; }
    }

    public partial class badgeCSVUpl
    {
        public badgeCSVUpl()
        {
        }
        public byte[] file { get; set; }
        public int UserID { get; set; }
        public int RoleID { get; set; }
        public int TenantID { get; set; }
    }

    public partial class acsCategory
    {
        public acsCategory()
        {
        }
        public AcsCategory item { get; set; }
        public int UserID { get; set; }
        public int RoleID { get; set; }
        public int TenantID { get; set; }
    }
    public partial class acsGateGroup
    {
        public acsGateGroup()
        {
        }
        public AcsGateGroup item { get; set; }
        public int UserID { get; set; }
        public int RoleID { get; set; }
        public int TenantID { get; set; }
    }
    public partial class acsHoliday
    {
        public acsHoliday()
        {
        }
        public AcsHoliday item { get; set; }
        public int UserID { get; set; }
        public int RoleID { get; set; }
        public int TenantID { get; set; }
    }

    public partial class acsTime
    {
        public acsTime()
        {
        }
        public AcsTime item { get; set; }
        public int UserID { get; set; }
        public int RoleID { get; set; }
        public int TenantID { get; set; }
    }
    public partial class acsUserBadgeDelivery
    {
        public acsUserBadgeDelivery()
        {
        }
        public AcsUserBadgeDelivery item { get; set; }
        public int UserID { get; set; }
        public int RoleID { get; set; }
        public int TenantID { get; set; }
    }

    public partial class acsUser_ALL
    {
        public acsUser_ALL()
        {
        }
        public AcsUser_ALL item { get; set; }
        public int UserID { get; set; }
        public int RoleID { get; set; }
        public int TenantID { get; set; }
    }

    public partial class acsFile
    {
        public acsFile()
        {
        }
        public AcsFile item { get; set; }
        public int UserID { get; set; }
    }

    public partial class acsUser
    {
        public acsUser()
        {
        }
        public AcsUser item { get; set; }
        public int UserID { get; set; }
        public int RoleID { get; set; }
        public int TenantID { get; set; }
    }

    public partial class command
    {
        public command()
        {
        }
        public Command item { get; set; }
        public int UserID { get; set; }
        public int RoleID { get; set; }
        public int TenantID { get; set; }
    }

    public partial class statusUpdParams
    {
        public statusUpdParams()
        {
        }
        public StatusUpdParams item { get; set; }
        public int UserID { get; set; }
        public int RoleID { get; set; }
        public int TenantID { get; set; }
    }

    public partial class statusDeviceParam
    {
        public statusDeviceParam()
        {
        }
        public StatusDeviceParam item { get; set; }
        public int UserID { get; set; }
        public int RoleID { get; set; }
        public int TenantID { get; set; }
    }

    public partial class statusAttribParam
    {
        public statusAttribParam()
        {
        }
        public StatusAttribParam item { get; set; }
        public int UserID { get; set; }
        public int RoleID { get; set; }
        public int TenantID { get; set; }
    }

    public partial class statusAlarmParam
    {
        public statusAlarmParam()
        {
        }
        public StatusAlarmParam item { get; set; }
        public int UserID { get; set; }
        public int RoleID { get; set; }
        public int TenantID { get; set; }
    }
    public partial class statusHistoryParam
    {
        public statusHistoryParam()
        {
        }
        public StatusHistoryParam item { get; set; }
        public int UserID { get; set; }
        public int RoleID { get; set; }
        public int TenantID { get; set; }
    }

    public partial class acsAuthBadgeGroup
    {
        public acsAuthBadgeGroup()
        {
        }
        public AcsAuthBadgeGroup item { get; set; }
        public int UserID { get; set; }
        public int RoleID { get; set; }
        public int TenantID { get; set; }
    }

    public partial class acsAuthCategoryGroup
    {
        public acsAuthCategoryGroup()
        {
        }
        public AcsAuthCategoryGroup item { get; set; }
        public int UserID { get; set; }
        public int RoleID { get; set; }
        public int TenantID { get; set; }
    }

    public partial class acsBadgeCategory
    {
        public acsBadgeCategory()
        {
        }
        public AcsBadgeCategory item { get; set; }
        public int UserID { get; set; }
        public int RoleID { get; set; }
        public int TenantID { get; set; }
    }

    public partial class acsGateGroupDevice
    {
        public acsGateGroupDevice()
        {
        }
        public AcsGateGroupDevice item { get; set; }
        public int UserID { get; set; }
        public int RoleID { get; set; }
        public int TenantID { get; set; }
    }

    public partial class acsGroupFreeAccess
    {
        public acsGroupFreeAccess()
        {
        }
        public AcsGroupFreeAccess item { get; set; }
        public int UserID { get; set; }
        public int RoleID { get; set; }
        public int TenantID { get; set; }
    }

    public partial class acsTimeBadgeGroup
    {
        public acsTimeBadgeGroup()
        {
        }
        public AcsTimeBadgeGroup item { get; set; }
        public int UserID { get; set; }
        public int RoleID { get; set; }
        public int TenantID { get; set; }
    }

    public partial class acsUserBadge
    {
        public acsUserBadge()
        {
        }
        public AcsUserBadge item { get; set; }
        public int UserID { get; set; }
        public int RoleID { get; set; }
        public int TenantID { get; set; }
    }

    public partial class notifyGroup_ALL
    {
        public notifyGroup_ALL()
        {
        }
        public NotifyGroup_ALL item { get; set; }
        public int UserID { get; set; }
        public int RoleID { get; set; }
        public int TenantID { get; set; }
    }

    public partial class notifyLevelUpdParam
    {
        public notifyLevelUpdParam()
        {
        }
        public NotifyLevelUpdParam item { get; set; }
        public int UserID { get; set; }
        public int RoleID { get; set; }
        public int TenantID { get; set; }
    }

    public partial class notifyTime
    {
        public notifyTime()
        {
        }
        public NotifyTime item { get; set; }
        public int UserID { get; set; }
        public int RoleID { get; set; }
        public int TenantID { get; set; }
    }

    public partial class user
    {
        public user()
        {
        }
        public User item { get; set; }
        public int UserID { get; set; }
        public int RoleID { get; set; }
        public int TenantID { get; set; }
    }

    public partial class rule
    {
        public rule()
        {
        }
        public Rule item { get; set; }
        public int UserID { get; set; }
        public int RoleID { get; set; }
        public int TenantID { get; set; }
    }

    public partial class device
    {
        public device()
        {
        }
        public Device item { get; set; }
        public int UserID { get; set; }
        public int RoleID { get; set; }
        public int TenantID { get; set; }
    }

    public partial class statusHistoryStatParam
    {
        public statusHistoryStatParam()
        {
        }
        public StatusHistoryStatParam item { get; set; }
        public int UserID { get; set; }
        public int RoleID { get; set; }
        public int TenantID { get; set; }
    }

    public partial class statValueParam
    {
        public statValueParam()
        {
        }
        public StatValueParam item { get; set; }
        public int UserID { get; set; }
        public int RoleID { get; set; }
        public int TenantID { get; set; }
    }

    public partial class procedureStepLog
    {
        public procedureStepLog()
        {
        }
        public ProcedureStepLog item { get; set; }
        public int UserID { get; set; }
        public int RoleID { get; set; }
        public int TenantID { get; set; }
    }

    public partial class location
    {
        public location()
        {
        }
        public Location item { get; set; }
        public int UserID { get; set; }
        public int RoleID { get; set; }
        public int TenantID { get; set; }
    }

    public partial class plan
    {
        public plan()
        {
        }
        public Plan item { get; set; }
        public int UserID { get; set; }
        public int RoleID { get; set; }
        public int TenantID { get; set; }
    }
    public partial class logOperatorGetParam
    {
        public logOperatorGetParam()
        {
        }
        public LogOperatorGetParam item { get; set; }
        public int UserID { get; set; }
        public int RoleID { get; set; }
        public int TenantID { get; set; }
    }
    public partial class logOperator
    {
        public logOperator()
        {
        }
        public LogOperator item { get; set; }
        public int UserID { get; set; }
        public int RoleID { get; set; }
        public int TenantID { get; set; }
    }
    public partial class tenant
    {
        public tenant()
        {
        }
        public Tenant item { get; set; }
        public int UserID { get; set; }
        public int RoleID { get; set; }
        public int TenantID { get; set; }
    }
    public partial class ticket
    {
        public ticket()
        {
        }
        public Ticket item { get; set; }
        public int UserID { get; set; }
        public int RoleID { get; set; }
        public int TenantID { get; set; }
    }
    public partial class ticketUpdate
    {
        public ticketUpdate()
        {
        }
        public TicketUpdate item { get; set; }
        public int UserID { get; set; }
        public int RoleID { get; set; }
        public int TenantID { get; set; }
    }
    public partial class site
    {
        public site()
        {
        }
        public Site item { get; set; }
        public int UserID { get; set; }
        public int RoleID { get; set; }
        public int TenantID { get; set; }
    }

    public partial class logDati
    {
        public logDati()
        {
        }
        public LogPar App { get; set; }
        public LogParCom logCom { get; set; }
        public int Tipo { get; set; }
        public Exception Err { get; set; }
    }

}



