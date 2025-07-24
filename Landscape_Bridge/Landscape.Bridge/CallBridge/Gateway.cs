using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CallBridge
{
    public class Gateway
    {
        public static string ports(string apiUrl)
        {
            int index = apiUrl.IndexOf("/");
            string route = string.Empty;
            if (index > 0)
                route = apiUrl.Substring(0, index);
            else
                route = apiUrl;
            string port = string.Empty;
            switch (route)
            {
                case "AcsAccess":
                    port = "5002"
                ; break;
                case "AcsArea":
                    port = "5002"
                ; break;
                case "AcsAuthBadgeGroup":
                    port = "5002"
                ; break;
                case "AcsAuthCategoryGroup":
                    port = "5002"
                ; break;
                case "AcsBadgeCategory":
                    port = "5002"
                ; break;
                case "AcsBadgeClassification":
                    port = "5002"
                ; break;
                case "AcsBadge":
                    port = "5002"
                ; break;
                case "AcsBadgeType":
                    port = "5002"
                ; break;
                case "AcsCategory":
                    port = "5002"
                ; break;
                case "AcsCommand":
                    port = "5002"
                ; break;
                case "AcsCompany":
                    port = "5002"
                ; break;
                case "AcsFileImport":
                    port = "5002"
                ; break;
                case "AcsUserBadgeImport":
                    port = "5002"
                ; break;
                case "AcsBadgeCategoryImport":
                    port = "5002"
                ; break;
                case "AcsUserImport":
                    port = "5002"
                ; break;
                case "SiteImport":
                    port = "5002"
                ; break;
                case "AcsGateGroup":
                    port = "5002"
                ; break;
                case "AcsGateGroupDevice":
                    port = "5002"
                ; break;
                case "AcsGroupFreeAccess":
                    port = "5002"
                ; break;
                case "AcsHoliday":
                    port = "5002"
                ; break;
                case "AcsMDG":
                    port = "5002"
                ; break;
                case "AcsRole":
                    port = "5002"
                ; break;
                case "AcsTimeBadgeGroup":
                    port = "5002"
                ; break;
                case "AcsTimeCategoryGroup":
                    port = "5002"
                ; break;
                case "AcsTime":
                    port = "5002"
                ; break;
                case "AcsUserBadge":
                    port = "5002"
                ; break;
                case "AcsUserBadgeDelivery":
                    port = "5002"
                ; break;
                case "AcsUser":
                    port = "5002"
                ; break;
                case "AcsUserGate":
                    port = "5002"
                ; break;
                case "EncodingSelea":
                    port = "5002"
                ; break;
                case "LogAcsFileImport":
                    port = "5002"
                ; break;
                case "Wiegand24":
                    port = "5002"
                ; break;
                case "EncodingW24":
                    port = "5002"
                ; break;
                //*** port = "5003"
                case "RuleAction":
                    port = "5003"
                ; break;
                case "RuleCondition":
                    port = "5003"
                ; break;
                case "RuleConditionType":
                    port = "5003"
                ; break;
                case "Rule":
                    port = "5003"
                ; break;
                case "SkedAction":
                    port = "5003"
                ; break;
                case "Sked":
                    port = "5003"
                ; break;
                case "SkedJob":
                    port = "5003"
                ; break;
                case "CommandType":
                    port = "5003"
                ; break;
                case "Command":
                    port = "5009"
                ; break;
                case "Page":
                    port = "5003"
                ; break;
                case "PageItem":
                    port = "5003"
                ; break;
                //*** port = "5004"
                case "AttribAssign":
                    port = "5004"
                ; break;
                case "Attrib":
                    port = "5004"
                ; break;
                case "MultiAttrib":
                    port = "5004"
                ; break;
                case "MultiAttribStateClass":
                    port = "5004"
                ; break;
                case "MultiAttribState":
                    port = "5004"
                ; break;
                case "ValueType":
                    port = "5004"
                ; break;
                //*** port = "5005"
                case "DeviceBrand":
                    port = "5005"
                ; break;
                case "Device":
                    port = "5005"
                ; break;
                case "DeviceModel":
                    port = "5005"
                ; break;
                case "DeviceStatusIcon":
                    port = "5005"
                ; break;
                case "Tag":
                    port = "5005"
                ; break;
                case "DeviceType":
                    port = "5005"
                ; break;
                case "TreeNode":
                    port = "5005"
                ; break;
                //*** port = "5006"
                case "StatusHistoryStat":
                    port = "5006"
                ; break;
                case "StatValue":
                    port = "5006"
                ; break;
                //*** port = "5007"
                case "ProcedureLog":
                    port = "5007"
                ; break;
                case "Procedure":
                    port = "5007"
                ; break;
                case "ProcedureStep":
                    port = "5007"
                ; break;
                case "ProcedureStepLog":
                    port = "5007"
                ; break;
                case "Ticket":
                    port = "5007"
                ; break;
                case "TicketPriority":
                    port = "5007"
                ; break;
                case "TicketStatus":
                    port = "5007"
                ; break;
                case "TicketUpdate":
                    port = "5007"
                ; break;
                //*** port = "5008"
                case "AlarmCommands":
                    port = "5008"
                ; break;
                case "Notifier":
                    port = "5008"
                ; break;
                case "NotifyAction":
                    port = "5008"
                ; break;
                case "NotifyGroup":
                    port = "5008"
                ; break;
                case "NotifyLevelAllow":
                    port = "5008"
                ; break;
                case "NotifyLevel":
                    port = "5008"
                ; break;
                case "NotifylevelGroup":
                    port = "5008"
                ; break;
                case "NotifyLevelSet":
                    port = "5008"
                ; break;
                case "NotifyTime":
                    port = "5008"
                ; break;
                case "NotifyUserGroup":
                    port = "5008"
                ; break;
                case "NotifyUserGroupTime":
                    port = "5008"
                ; break;
                case "AlertAction":
                    port = "5009"
                ; break;
                case "Alert":
                    port = "5009"
                ; break;
                case "StatusAlert":
                    port = "5009"
                ; break;
                case "Status":
                    port = "5009"
                ; break;
                case "Tenant":
                    port = "5010"
                ; break;
                case "City":
                    port = "5010"
                ; break;
                case "Site":
                    port = "5010"
                    ; break;
                case "Location":
                    port = "5010"
                ; break;
                case "Plan":
                    port = "5010"
                ; break;
                //*** port = "5011"
                case "Streaming":
                    port = "5011"
                ; break;
                case "Patrol":
                    port = "5011"
                ; break;
                case "PatrolView":
                    port = "5011"
                ; break;
                case "Stream":
                    port = "5011"
                ; break;
                case "View":
                    port = "5011"
                ; break;
                case "ViewCam":
                    port = "5011"
                ; break;
                case "ViewLayout":
                    port = "5011"
                ; break;
                case "ViewLayoutRect":
                    port = "5011"
                ; break;
                //*** port = "5012"
                case "Dashboard":
                    port = "5012"
                ; break;
                case "LookupService":
                    port = "5012"
                ; break;
                case "AlarmState":
                    port = "5012"
                ; break;
                case "Area":
                    port = "5012"
                ; break;
                case "AreaDevice":
                    port = "5012"
                ; break;
                case "CamRec":
                    port = "5012"
                ; break;
                case "Config":
                    port = "5012"
                ; break;
                case "File":
                    port = "5012"
                ; break;
                case "Icon":
                    port = "5012"
                ; break;
                case "LogOperator":
                    port = "5012"
                ; break;
                case "Playback":
                    port = "5012"
                ; break;
                case "PML":
                    port = "5009"
                ; break;
                 case "UserCfg":
                    port = "5012"
                ; break;
                case "Role":
                    port = "5012"
                ; break;
                case "StatePriorityColor":
                    port = "5012"
                ; break;
                case "Theme":
                    port = "5012"
                ; break;
                case "User":
                    port = "5012"
                ; break;
                case "AuditTrail":
                    port = "5012"
                ; break;

            }
            string Url = $"http://localhost:{port}/{apiUrl}";
            return Url;
        }
    }
}
