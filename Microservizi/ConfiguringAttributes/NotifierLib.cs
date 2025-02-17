using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

using Landscape.DB.BLL;
using Landscape.DB.DML;
using Landscape.DB.DAL;
using Landscape.LogController;

namespace Landscape.ConfiguringAttributes
{
    public class NotifierLib
    {
        public static Dictionary<int, Config> Config = new Dictionary<int, Config>();

        static Dictionary<int, Config> GetConfig()
        {
            try
            {
                List<Config> list;
                Config_BLL Config_bll = new Config_BLL();
                list = Config_bll.ConfigGet(0, 0, 0, null);
                Config_bll.CloseConnection();
                return list.ToDictionary(x => x.ConfigID, x => x);
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR Notifier.GetConfig: " + e.Message, "GetConfig()", "NotifierLib", "Landscape.ConfiguringAttributes", e);
                return null;
            }
        }

        public static void UpdateConfig()
        {
            try
            {
                Config = GetConfig();
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR Notifier.UpdateConfig: " + e.Message, "UpdateConfig()", "NotifierLib", "Landscape.ConfiguringAttributes", e);
            }
        }

        public static List<User> GetSiteOperators(int SiteID)
        {
            try
            {
                List<User> Operators;
                User_BLL user_bll = new User_BLL();
                
                Operators = user_bll.UserGet(-1, 0, 2, SiteID, null, 0, 0, null, null, null);
                user_bll.CloseConnection();
                return Operators;
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR Notifier.GetOperators: " + e.Message, "GetSiteOperators", "NotifierLib", "Landscape.ConfiguringAttributes", e);
                return null;
            }
        }

        static String FormatRecipient(String Name, String Surname, String Email)
        {
            Surname = Name != "" && Surname != "" ? " " + Surname : Surname;
            return Name + Surname + " <" + Email + ">";
        }

        static void AddRecipient(String Name, String Surname, String Email, ref List<String> Recipients)
        {
            if (Email.IndexOf("@") == -1 || Recipients.Any(r => r.Contains(Email)))
                return;

            Recipients.Add(FormatRecipient(Name, Surname, Email));
        }

        static void AddPhoneNumber(String Number, ref List<String> Numbers)
        {
            try { int.Parse(Number); }
            catch { return; }

            Numbers.Add(Number);
        }

        static public void FormatTicket(Ticket Ticket, ref String Text)
        {
            Text =  Text.Replace("#NumeroTicket", Ticket.TicketID.ToString()).
                    Replace("#DataAperturaTicket", Ticket.TicketAddDate.ToString(Global.DateFormat)).
                    Replace("#DescrizioneTicket", Ticket.TicketDescr).
                    Replace("#PrioritàTicket", Ticket.TicketPriorityName).
                    Replace("#StatoTicket", Ticket.TicketStatusName).
                    Replace("#NomeDispositivo", Ticket.DeviceName).
                    Replace("#TipoDispositivo", Ticket.DeviceTypeName).
                    Replace("#ModelloDispositivo", Ticket.DeviceModelName).
                    Replace("#Sito", Ticket.SiteName).
                    Replace("#Ubicazione", Ticket.LocationName).
                    Replace("#Attributo", Ticket.AttribName).
                    Replace("#Allarme", Ticket.MultiAttribStateName).
                    Replace("#UsernameMittente", Ticket.OwnerUserName).
                    Replace("#NomeMittente", Ticket.OwnerGivenName + " " + Ticket.OwnerUserSurname).
                    Replace("#EmailMittente", Ticket.OwnerUserEmail).
                    Replace("#TelefonoMittente", Ticket.OwnerUserPhone).
                    Replace("#SocietàMittente", Ticket.OwnerUserCompany).
                    Replace("#UsernameDestinatario", Ticket.AssignedUserName).
                    Replace("#NomeDestinatario", Ticket.AssignedGivenName + " " + Ticket.AssignedUserSurname).
                    Replace("#EmailDestinatario", Ticket.AssignedUserEmail).
                    Replace("#TelefonoDestinatario", Ticket.AssignedUserPhone).
                    Replace("#SocietàDestinatario", Ticket.AssignedUserEmail);
        }

        static public void FormatAlarm( String MultiAttribName,
                                        String MultiAttribStateName,
                                        DateTime Date,
                                        String DeviceName,
                                        String DeviceTypeName,
                                        String DeviceModelName,
                                        String LocationName,
                                        String SiteName,
                                        ref String Text)
        {
            Text =  Text.Replace("#DataAllarme", Date.ToString(Global.DateFormat)).
                    Replace("#Attributo", MultiAttribName).
                    Replace("#Allarme", MultiAttribStateName).
                    Replace("#NomeDispositivo", DeviceName).
                    Replace("#TipoDispositivo", DeviceTypeName).
                    Replace("#ModelloDispositivo", DeviceModelName).
                    Replace("#Sito", SiteName).
                    Replace("#Ubicazione", LocationName);
        }

        //RDD aggiunta gestione password temporanea
        static public void FormatChangePassword(User user, string password,
                                                ref String Text)
        {
            Text = Text.Replace("#UserName", user.UserName).
                        Replace("#Nome", user.UserGivenName).
                        Replace("#Cognome", user.UserSurname).
                        Replace("#Email", user.UserEmail).
                        Replace("#Password", password);
        }

        static public void FormatProcedure(ProcedureLog Procedure, ref String Text)
        {
            Text =  Text.Replace("#NumeroTicket", Procedure.ProcedureLogTicketID.ToString()).
                    Replace("#NomeProcedura", Procedure.ProcedureName).
                    Replace("#DescrizioneProcedura", Procedure.ProcedureDescr).
                    Replace("#StatoProcedura", Procedure.ProcedureStatusName).
                    Replace("#NomeDispositivo", Procedure.DeviceName).
                    Replace("#TipoDispositivo", Procedure.DeviceTypeName).
                    Replace("#ModelloDispositivo", Procedure.DeviceModelName).
                    Replace("#Sito", Procedure.SiteName).
                    Replace("#Ubicazione", Procedure.LocationName).
                    Replace("#Attributo", Procedure.AttribName).
                    Replace("#Allarme", Procedure.MultiAttribStateName).
                    Replace("#UsernameUtente", Procedure.UserName).
                    Replace("#NomeUtente", Procedure.UserGivenName + " " + Procedure.UserSurname).
                    Replace("#EmailUtente", Procedure.UserEmail).
                    Replace("#TelefonoUtente", Procedure.UserPhone).
                    Replace("#SocietàUtente", Procedure.UserCompany);
        }
        static public void FormatUrlBadge(AcsUserBadgeDelivery Item,
                                     ref String Text)
        {
            Text = Text.Replace("#Email", Item.AcsUserEmail)
            .Replace("#Token", Item.AcsDeliveryToken)
            .Replace("#Nome", Item.AcsUserName)
            .Replace("#Cognome", Item.AcsUserLastName);
        }
        public static void GetProcedureData(    Ticket Ticket,
                                                ProcedureLog Procedure,
                                                List<User> Operators,
                                                ref List<String> EmailRecipients,
                                                ref String EmailMessage,
                                                ref String EmailSubject,
                                                ref List<String> WhatsAppRecipients,
                                                ref String WhatsAppMessage)
        {

            switch (Procedure.ProcedureLogProcedureStatusID)
            {
                case (int)Const.ProcedureStatus.procedureEditStatusID:

                    if (Config[(int)Const.NotifierAction.ownerProcEditConfigID].ConfigValue1 == "1")
                        AddRecipient(Ticket.OwnerGivenName, Ticket.OwnerUserSurname, Ticket.OwnerUserEmail, ref EmailRecipients);

                    if (Config[(int)Const.NotifierAction.assignProcEditConfigID].ConfigValue1 == "1")
                        AddRecipient(Ticket.AssignedGivenName, Ticket.AssignedUserSurname, Ticket.AssignedUserEmail, ref EmailRecipients);

                    if (Config[(int)Const.NotifierAction.operProcEditConfigID].ConfigValue1 == "1")
                        foreach (User Op in Operators)
                            AddRecipient(Op.UserGivenName, Op.UserSurname, Op.UserEmail, ref EmailRecipients);

                    if (Config[(int)Const.NotifierAction.ownerProcEditConfigID].ConfigValue2 == "1")
                        AddPhoneNumber(Ticket.OwnerUserPhone, ref WhatsAppRecipients);

                    if (Config[(int)Const.NotifierAction.assignProcEditConfigID].ConfigValue2 == "1")
                        AddPhoneNumber(Ticket.AssignedUserPhone, ref WhatsAppRecipients);

                    if (Config[(int)Const.NotifierAction.operProcEditConfigID].ConfigValue2 == "1")
                        foreach (User Op in Operators)
                            AddPhoneNumber(Op.UserPhone, ref WhatsAppRecipients);

                    EmailMessage = Config[(int)Const.NotifierTemplate.procEditTemplConfigID].ConfigValue1;
                    EmailSubject = Config[(int)Const.NotifierTemplate.procEditTemplConfigID].ConfigValue3;
                    WhatsAppMessage = Config[(int)Const.NotifierTemplate.procEditTemplConfigID].ConfigValue2;
                    break;

                case (int)Const.ProcedureStatus.procedureDoneStatusID:

                    if (Config[(int)Const.NotifierAction.ownerProcDoneConfigID].ConfigValue1 == "1")
                        AddRecipient(Ticket.OwnerGivenName, Ticket.OwnerUserSurname, Ticket.OwnerUserEmail, ref EmailRecipients);

                    if (Config[(int)Const.NotifierAction.assignProcDoneConfigID].ConfigValue1 == "1")
                        AddRecipient(Ticket.AssignedGivenName, Ticket.AssignedUserSurname, Ticket.AssignedUserEmail, ref EmailRecipients);

                    if (Config[(int)Const.NotifierAction.operProcDoneConfigID].ConfigValue1 == "1")
                        foreach (User Op in Operators)
                            AddRecipient(Op.UserGivenName, Op.UserSurname, Op.UserEmail, ref EmailRecipients);

                    if (Config[(int)Const.NotifierAction.ownerProcDoneConfigID].ConfigValue2 == "1")
                        AddPhoneNumber(Ticket.OwnerUserPhone, ref WhatsAppRecipients);

                    if (Config[(int)Const.NotifierAction.assignProcDoneConfigID].ConfigValue2 == "1")
                        AddPhoneNumber(Ticket.AssignedUserPhone, ref WhatsAppRecipients);

                    if (Config[(int)Const.NotifierAction.operProcDoneConfigID].ConfigValue2 == "1")
                        foreach (User Op in Operators)
                            AddPhoneNumber(Op.UserPhone, ref WhatsAppRecipients);

                    EmailMessage = Config[(int)Const.NotifierTemplate.procDoneTemplConfigID].ConfigValue1;
                    EmailSubject = Config[(int)Const.NotifierTemplate.procDoneTemplConfigID].ConfigValue3;
                    WhatsAppMessage = Config[(int)Const.NotifierTemplate.procDoneTemplConfigID].ConfigValue2;
                    break;
            }

        }

        public static void GetTicketData(Ticket Ticket,
                                        List<User> Operators,
                                        ref List<String> EmailRecipients,
                                        ref String EmailMessage,
                                        ref String EmailSubject,
                                        ref List<String> WhatsAppRecipients,
                                        ref String WhatsAppMessage)
        {

            switch (Ticket.TicketTicketStatusID)
            {
                case (int)Const.TicketStatus.ticketOpenStatusID:

                    if (Config[(int)Const.NotifierAction.ownerTicketOpenConfigID].ConfigValue1 == "1")
                        AddRecipient(Ticket.OwnerGivenName, Ticket.OwnerUserSurname, Ticket.OwnerUserEmail, ref EmailRecipients);

                    if (Config[(int)Const.NotifierAction.assignTicketOpenConfigID].ConfigValue1 == "1")
                        AddRecipient(Ticket.AssignedGivenName, Ticket.AssignedUserSurname, Ticket.AssignedUserEmail, ref EmailRecipients);

                    if (Config[(int)Const.NotifierAction.operTicketOpenConfigID].ConfigValue1 == "1")
                        foreach (User Op in Operators)
                            AddRecipient(Op.UserGivenName, Op.UserSurname, Op.UserEmail, ref EmailRecipients);

                    if (Config[(int)Const.NotifierAction.ownerTicketOpenConfigID].ConfigValue2 == "1")
                        AddPhoneNumber(Ticket.OwnerUserPhone, ref WhatsAppRecipients);

                    if (Config[(int)Const.NotifierAction.assignTicketOpenConfigID].ConfigValue2 == "1")
                        AddPhoneNumber(Ticket.AssignedUserPhone, ref WhatsAppRecipients);

                    if (Config[(int)Const.NotifierAction.operTicketOpenConfigID].ConfigValue2 == "1")
                        foreach (User Op in Operators)
                            AddPhoneNumber(Op.UserPhone, ref WhatsAppRecipients);

                    EmailMessage = Config[(int)Const.NotifierTemplate.ticketOpenTemplConfigID].ConfigValue1;
                    EmailSubject = Config[(int)Const.NotifierTemplate.ticketOpenTemplConfigID].ConfigValue3;
                    WhatsAppMessage = Config[(int)Const.NotifierTemplate.ticketOpenTemplConfigID].ConfigValue2;
                    break;

                case (int)Const.TicketStatus.ticketAssignedStatusID:

                    if (Config[(int)Const.NotifierAction.ownerTicketAssignConfigID].ConfigValue1 == "1")
                        AddRecipient(Ticket.OwnerGivenName, Ticket.OwnerUserSurname, Ticket.OwnerUserEmail, ref EmailRecipients);

                    if (Config[(int)Const.NotifierAction.assignTicketAssignConfigID].ConfigValue1 == "1")
                        AddRecipient(Ticket.AssignedGivenName, Ticket.AssignedUserSurname, Ticket.AssignedUserEmail, ref EmailRecipients);

                    if (Config[(int)Const.NotifierAction.operTicketAssignConfigID].ConfigValue1 == "1")
                        foreach (User Op in Operators)
                            AddRecipient(Op.UserGivenName, Op.UserSurname, Op.UserEmail, ref EmailRecipients);

                    if (Config[(int)Const.NotifierAction.ownerTicketAssignConfigID].ConfigValue2 == "1")
                        AddPhoneNumber(Ticket.OwnerUserPhone, ref WhatsAppRecipients);

                    if (Config[(int)Const.NotifierAction.assignTicketAssignConfigID].ConfigValue2 == "1")
                        AddPhoneNumber(Ticket.AssignedUserPhone, ref WhatsAppRecipients);

                    if (Config[(int)Const.NotifierAction.operTicketAssignConfigID].ConfigValue2 == "1")
                        foreach (User Op in Operators)
                            AddPhoneNumber(Op.UserPhone, ref WhatsAppRecipients);

                    EmailMessage = Config[(int)Const.NotifierTemplate.ticketAssignTemplConfigID].ConfigValue1;
                    EmailSubject = Config[(int)Const.NotifierTemplate.ticketAssignTemplConfigID].ConfigValue3;
                    WhatsAppMessage = Config[(int)Const.NotifierTemplate.ticketAssignTemplConfigID].ConfigValue2;
                    break;

                case (int)Const.TicketStatus.ticketWorkingStatusID:

                    if (Config[(int)Const.NotifierAction.ownerTicketWorkConfigID].ConfigValue1 == "1")
                        AddRecipient(Ticket.OwnerGivenName, Ticket.OwnerUserSurname, Ticket.OwnerUserEmail, ref EmailRecipients);

                    if (Config[(int)Const.NotifierAction.assignTicketWorkConfigID].ConfigValue1 == "1")
                        AddRecipient(Ticket.AssignedGivenName, Ticket.AssignedUserSurname, Ticket.AssignedUserEmail, ref EmailRecipients);

                    if (Config[(int)Const.NotifierAction.operTicketWorkConfigID].ConfigValue1 == "1")
                        foreach (User Op in Operators)
                            AddRecipient(Op.UserGivenName, Op.UserSurname, Op.UserEmail, ref EmailRecipients);

                    if (Config[(int)Const.NotifierAction.ownerTicketWorkConfigID].ConfigValue2 == "1")
                        AddPhoneNumber(Ticket.OwnerUserPhone, ref WhatsAppRecipients);

                    if (Config[(int)Const.NotifierAction.assignTicketWorkConfigID].ConfigValue2 == "1")
                        AddPhoneNumber(Ticket.AssignedUserPhone, ref WhatsAppRecipients);

                    if (Config[(int)Const.NotifierAction.operTicketWorkConfigID].ConfigValue2 == "1")
                        foreach (User Op in Operators)
                            AddPhoneNumber(Op.UserPhone, ref WhatsAppRecipients);

                    EmailMessage = Config[(int)Const.NotifierTemplate.ticketWorkTemplConfigID].ConfigValue1;
                    EmailSubject = Config[(int)Const.NotifierTemplate.ticketWorkTemplConfigID].ConfigValue3;
                    WhatsAppMessage = Config[(int)Const.NotifierTemplate.ticketWorkTemplConfigID].ConfigValue2;
                    break;

                case (int)Const.TicketStatus.ticketRejectedStatusID:

                    if (Config[(int)Const.NotifierAction.ownerTicketRejectConfigID].ConfigValue1 == "1")
                        AddRecipient(Ticket.OwnerGivenName, Ticket.OwnerUserSurname, Ticket.OwnerUserEmail, ref EmailRecipients);

                    if (Config[(int)Const.NotifierAction.assignTicketRejectConfigID].ConfigValue1 == "1")
                        AddRecipient(Ticket.AssignedGivenName, Ticket.AssignedUserSurname, Ticket.AssignedUserEmail, ref EmailRecipients);

                    if (Config[(int)Const.NotifierAction.operTicketRejectConfigID].ConfigValue1 == "1")
                        foreach (User Op in Operators)
                            AddRecipient(Op.UserGivenName, Op.UserSurname, Op.UserEmail, ref EmailRecipients);

                    if (Config[(int)Const.NotifierAction.ownerTicketRejectConfigID].ConfigValue2 == "1")
                        AddPhoneNumber(Ticket.OwnerUserPhone, ref WhatsAppRecipients);

                    if (Config[(int)Const.NotifierAction.assignTicketRejectConfigID].ConfigValue2 == "1")
                        AddPhoneNumber(Ticket.AssignedUserPhone, ref WhatsAppRecipients);

                    if (Config[(int)Const.NotifierAction.operTicketRejectConfigID].ConfigValue2 == "1")
                        foreach (User Op in Operators)
                            AddPhoneNumber(Op.UserPhone, ref WhatsAppRecipients);

                    EmailMessage = Config[(int)Const.NotifierTemplate.ticketRejectTemplConfigID].ConfigValue1;
                    EmailSubject = Config[(int)Const.NotifierTemplate.ticketRejectTemplConfigID].ConfigValue3;
                    WhatsAppMessage = Config[(int)Const.NotifierTemplate.ticketRejectTemplConfigID].ConfigValue2;
                    break;

                case (int)Const.TicketStatus.ticketClosedStatusID:

                    if (Config[(int)Const.NotifierAction.ownerTicketCloseConfigID].ConfigValue1 == "1")
                        AddRecipient(Ticket.OwnerGivenName, Ticket.OwnerUserSurname, Ticket.OwnerUserEmail, ref EmailRecipients);

                    if (Config[(int)Const.NotifierAction.assignTicketCloseConfigID].ConfigValue1 == "1")
                        AddRecipient(Ticket.AssignedGivenName, Ticket.AssignedUserSurname, Ticket.AssignedUserEmail, ref EmailRecipients);

                    if (Config[(int)Const.NotifierAction.operTicketCloseConfigID].ConfigValue1 == "1")
                        foreach (User Op in Operators)
                            AddRecipient(Op.UserGivenName, Op.UserSurname, Op.UserEmail, ref EmailRecipients);

                    if (Config[(int)Const.NotifierAction.ownerTicketCloseConfigID].ConfigValue2 == "1")
                        AddPhoneNumber(Ticket.OwnerUserPhone, ref WhatsAppRecipients);

                    if (Config[(int)Const.NotifierAction.assignTicketCloseConfigID].ConfigValue2 == "1")
                        AddPhoneNumber(Ticket.AssignedUserPhone, ref WhatsAppRecipients);

                    if (Config[(int)Const.NotifierAction.operTicketCloseConfigID].ConfigValue2 == "1")
                        foreach (User Op in Operators)
                            AddPhoneNumber(Op.UserPhone, ref WhatsAppRecipients);

                    EmailMessage = Config[(int)Const.NotifierTemplate.ticketCloseTemplConfigID].ConfigValue1;
                    EmailSubject = Config[(int)Const.NotifierTemplate.ticketCloseTemplConfigID].ConfigValue3;
                    WhatsAppMessage = Config[(int)Const.NotifierTemplate.ticketCloseTemplConfigID].ConfigValue2;
                    break;
            }

        }
    }
}