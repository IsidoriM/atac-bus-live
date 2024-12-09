
using System.Drawing;

namespace Landscape.HistoricalDevicesData
{
    public class Const
    {
        public static Color OneColor = ColorTranslator.FromHtml("#092f56");
        public static Color LighGray = ColorTranslator.FromHtml("#999999");

        public enum UserRoles
        {
            Admin = 1,
            Operator = 2,
            ReadOnly = 3,
            SystemRole = 4,
            Technician = 5,
            AcsOperator = 6
        }

        public enum TicketStatus
        {
            ticketOpenStatusID = 1,
            ticketAssignedStatusID = 2,
            ticketWorkingStatusID = 3,
            ticketRejectedStatusID = 4,
            ticketClosedStatusID = 5
        }

        public enum ProcedureStatus
        {
            procedureEditStatusID = 1,
            procedureDoneStatusID = 2
        }

        public enum NotifierServer
        {
            SMTPServerConfigID = 1,
            SMTPUsernameConfigID = 2,
            SMTPPasswordConfigID = 3,
            SMTPAddressConfigID = 4,
            SMTPPortConfigID = 5,
            SMTPSSLConfigID = 6,
            whatsAppNumberConfigID = 7,
            whatsAppPwdConfigID = 8
        }

        public enum NotifierAction
        {
            ownerTicketOpenConfigID = 11,
            ownerTicketAssignConfigID = 12,
            ownerTicketWorkConfigID = 13,
            ownerTicketRejectConfigID = 14,
            ownerTicketCloseConfigID = 15,
            ownerProcEditConfigID = 16,
            ownerProcDoneConfigID = 17,

            assignTicketOpenConfigID = 18,
            assignTicketAssignConfigID = 19,
            assignTicketWorkConfigID = 20,
            assignTicketRejectConfigID = 21,
            assignTicketCloseConfigID = 22,
            assignProcEditConfigID = 23,
            assignProcDoneConfigID = 24,

            operTicketOpenConfigID = 25,
            operTicketAssignConfigID = 26,
            operTicketWorkConfigID = 27,
            operTicketRejectConfigID = 28,
            operTicketCloseConfigID = 29,
            operProcEditConfigID = 30,
            operProcDoneConfigID = 31,
        }

        public enum NotifierTemplate
        {
            ticketOpenTemplConfigID = 32,
            ticketAssignTemplConfigID = 33,
            ticketWorkTemplConfigID = 34,
            ticketRejectTemplConfigID = 35,
            ticketCloseTemplConfigID = 36,
            procEditTemplConfigID = 37,
            procDoneTemplConfigID = 38,
            userPwdChangeRequired = 66,
            userBadgeDeliveryToken = 1078
        }

    }
    
}