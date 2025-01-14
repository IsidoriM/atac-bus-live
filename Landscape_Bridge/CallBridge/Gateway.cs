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
                case "Wiegand24":
                    port = "5002"
                ; break;
                case "AlarmCommands":
                    port = "5008"
                ; break;
                case  "Notifier":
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
                    port = "5011"
                ; break;
                case "Alert":
                    port = "5011"
                ; break;
                case "StatusAlert":
                    port = "5011"
                ; break;
                case "User":
                    port = "5001"
                ; break;
                case "RuleAction":
                    port = "5013"
                ; break;
                case "RuleCondition":
                    port = "5013"
                ; break;
                case "RuleConditionType":
                    port = "5013"
                ; break;
                case "Rule":
                    port = "5013"
                ; break;
                case "SkedAction":
                    port = "5010"
                ; break;
                case "Sked":
                    port = "5010"
                ; break;
                case "SkedJob":
                    port = "5010"
                ; break;
                case "CommandType":
                    port = "5003"
                ; break;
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
                case "Command":
                    port = "5015"
                ; break;
                case "Status":
                    port = "5015"
                ; break;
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
                case "Page":
                    port = "5009"
                ; break;
                case "PageItem":
                    port = "5009"
                ; break;
                case "StatusHistoryStat":
                    port = "5006"
                ; break;
                case "StatValue":
                    port = "5006"
                ; break;
                case "ProcedureLog":
                    port = "5012"
                ; break;
                case "Procedure":
                    port = "5012"
                ; break;
                case "ProcedureStep":
                    port = "5012"
                ; break;
                case "ProcedureStepLog":
                    port = "5012"
                ; break;
                case "Location":
                    port = "5019"
                ; break;
                case "Plan":
                    port = "5019"
                ; break;
                case "AlarmState":
                    port = "5020"
                ; break;
                case "Area":
                    port = "5020"
                ; break;
                case "AreaDevice":
                    port = "5020"
                ; break;
                case "CamRec":
                    port = "5020"
                ; break;
                case "Config":
                    port = "5020"
                ; break;
                case "File":
                    port = "5020"
                ; break;
                case "Icon":
                    port = "5020"
                ; break;
                case "LogOperator":
                    port = "5020"
                ; break;
                case "Playback":
                    port = "5020"
                ; break;
                case "PML":
                    port = "5020"
                ; break;
                case "Role":
                    port = "5020"
                ; break;
                case "StatePriorityColor":
                    port = "5020"
                ; break;
                case "Theme":
                    port = "5020"
                ; break;
                case "Streaming":
                    port = "5016"
                ; break;
                case "Patrol":
                    port = "5017"
                ; break;
                case "PatrolView":
                    port = "5017"
                ; break;
                case "Stream":
                    port = "5017"
                ; break;
                case "View":
                    port = "5017"
                ; break;
                case "ViewLayout":
                    port = "5017"
                ; break;
                case "ViewLayoutRect":
                    port = "5017"
                ; break;
                case "Tenant":
                    port = "5018"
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
                case "City":
                    port = "5014"
                ; break;
                case "Site":
                    port = "5014"
                    ; break;
            }
            string Url = $"http://localhost:{port}/{apiUrl}";
            return Url;
        }
    }
}
