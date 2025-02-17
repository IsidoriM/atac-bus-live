using System;
using System.Web;
using System.Linq;
using System.Net.Mail;
using System.Collections.Generic;
using System.Collections.Concurrent;

//using WhatsAppApi;

using Landscape.DB.BLL;
using Landscape.DB.DML;
using Landscape.DB.DAL;
using Landscape.LogController;

namespace Landscape.ConfiguringAttributes
{
    public static class Notifier
    {
        static int MinProcedureEditMs = 600000;
        static ConcurrentDictionary<DualKey, DateTime> ProcLastEdit = new ConcurrentDictionary<DualKey, DateTime>();

        public static bool SendEmail(String SmtpHost, int SmtpPort, bool UseSSL,
                                        String UserName, String Password,
                                        String From, List<String> To, String Body, String Subject)
        {
            try
            {
                MailMessage Message = new MailMessage();
                SmtpClient SmtpServer = new SmtpClient(SmtpHost);

                Message.From = new MailAddress(From);

                foreach (String Rec in To)
                    Message.To.Add(Rec);

                Message.Subject = Subject;
                Message.Body = Body;
                Message.IsBodyHtml = true;

                SmtpServer.Port = SmtpPort;

                if (UserName.Length > 0)
                    SmtpServer.Credentials = new System.Net.NetworkCredential(UserName, Password);

                SmtpServer.EnableSsl = UseSSL;

                SmtpServer.Send(Message);
                return true;
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR Notifier.SendEmail: " + e.Message, "SendEmail", "Notifier", "Landscape.ConfiguringAttributes", e);
                return false;
            }
        }

        //RDD aggiunta gestione password temporanea
        public static void NotifyUserPwdChangeRequired(int UserID, string password)
        {
            try
            {
                List<String> EmailRecipients = new List<String>();
                String EmailMessage = "", EmailSubject = "";

                User_BLL user_bll = new User_BLL();
                User user = user_bll.UserGet(-1, UserID, 0, 0, null, 0, 0, null, null, null)[0];
                user_bll.CloseConnection();

                EmailMessage = NotifierLib.Config[(int)Const.NotifierTemplate.userPwdChangeRequired].ConfigValue1;
                EmailSubject = NotifierLib.Config[(int)Const.NotifierTemplate.userPwdChangeRequired].ConfigValue3;

                if (user.UserEmail != "")
                {
                    EmailRecipients.Add(user.UserEmail);
                    NotifierLib.FormatChangePassword(user, password, ref EmailMessage);

                    SendEmail(NotifierLib.Config[(int)Const.NotifierServer.SMTPServerConfigID].ConfigValue1,
                              int.Parse(NotifierLib.Config[(int)Const.NotifierServer.SMTPPortConfigID].ConfigValue1),
                              NotifierLib.Config[(int)Const.NotifierServer.SMTPSSLConfigID].ConfigValue1 == "1",
                              NotifierLib.Config[(int)Const.NotifierServer.SMTPUsernameConfigID].ConfigValue1,
                              NotifierLib.Config[(int)Const.NotifierServer.SMTPPasswordConfigID].ConfigValue1,
                              NotifierLib.Config[(int)Const.NotifierServer.SMTPAddressConfigID].ConfigValue1,
                              EmailRecipients,
                              EmailMessage,
                              EmailSubject);
                }

            }
            catch (Exception e)
            {
                Log.WriteError("ERROR Notifier.NotifyChangePassword: " + e.Message, "NotifyUserPwdChangeRequired", "Notifier", "Landscape.ConfiguringAttributes", e);
            }
        }

        public static void NotifyTicket(int TicketID)
        {
            try
            {
                Ticket ticket;
                List<User> Operators;
                Ticket_BLL Ticket_bll = new Ticket_BLL();
                List<String> EmailRecipients = new List<String>();
                List<String> WhatsAppRecipients = new List<String>();
                String EmailMessage = "", EmailSubject = "", WhatsAppMessage = "";

                ticket = Ticket_bll.TicketGet(-1,
                                                TicketID,
                                                0, 0, 0, 0, 0,
                                                0, 0, 0, 0, 0,
                                                null)[0];
                Ticket_bll.CloseConnection();

                Operators = NotifierLib.GetSiteOperators(ticket.SiteID);

                NotifierLib.GetTicketData(ticket, Operators, ref EmailRecipients,
                                            ref EmailMessage, ref EmailSubject,
                                            ref WhatsAppRecipients, ref WhatsAppMessage);

                if (EmailRecipients.Count > 0)
                {
                    NotifierLib.FormatTicket(ticket, ref EmailMessage);
                    NotifierLib.FormatTicket(ticket, ref EmailSubject);

                    SendEmail(NotifierLib.Config[(int)Const.NotifierServer.SMTPServerConfigID].ConfigValue1,
                              int.Parse(NotifierLib.Config[(int)Const.NotifierServer.SMTPPortConfigID].ConfigValue1),
                              NotifierLib.Config[(int)Const.NotifierServer.SMTPSSLConfigID].ConfigValue1 == "1",
                              NotifierLib.Config[(int)Const.NotifierServer.SMTPUsernameConfigID].ConfigValue1,
                              NotifierLib.Config[(int)Const.NotifierServer.SMTPPasswordConfigID].ConfigValue1,
                              NotifierLib.Config[(int)Const.NotifierServer.SMTPAddressConfigID].ConfigValue1,
                              EmailRecipients,
                              EmailMessage,
                              EmailSubject);
                }

                if (WhatsAppRecipients.Count > 0)
                {

                }

            }
            catch (Exception e)
            {
                Log.WriteError("ERROR Notifier.NotifyTicket: " + e.Message, "NotifyTicket", "Notifier", "Landscape.ConfiguringAttributes", e);
            }
        }

        public static void NotifyProcedure(int UserID, int ProcedureStepLogID)
        {
            try
            {
                List<User> Operators;
                ProcedureLog ProcedureLog;
                Ticket Ticket = null;
                DateTime LastEdit = DateTime.MinValue;
                Ticket_BLL Ticket_bll = new Ticket_BLL();
                List<String> EmailRecipients = new List<String>();
                List<String> WhatsAppRecipients = new List<String>();
                ProcedureLog_BLL ProcedureLog_bll = new ProcedureLog_BLL();
                String EmailMessage = "", EmailSubject = "", WhatsAppMessage = "";

                ProcedureLog = ProcedureLog_bll.ProcedureLogGet(0, ProcedureStepLogID)[0];
                ProcedureLog_bll.CloseConnection();

                if (ProcedureLog.ProcedureLogProcedureStatusID == (int)Const.ProcedureStatus.procedureEditStatusID)
                {
                    ProcLastEdit.TryGetValue(new DualKey(UserID, ProcedureLog.ProcedureLogID), out LastEdit);

                    if (LastEdit != DateTime.MinValue && (DateTime.Now - LastEdit).TotalMilliseconds < MinProcedureEditMs)
                        return;

                    ProcLastEdit.AddOrUpdate(new DualKey(UserID, ProcedureLog.ProcedureLogID), DateTime.Now, (k, v) => DateTime.Now);
                }

                Operators = NotifierLib.GetSiteOperators(ProcedureLog.SiteID);

                if (ProcedureLog.ProcedureLogTicketID > 0)
                    Ticket = Ticket_bll.TicketGet(-1,
                                                    ProcedureLog.ProcedureLogTicketID,
                                                    0, 0, 0, 0, 0,
                                                    0, 0, 0, 0, 0,
                                                    null)[0];
                else
                    return;

                NotifierLib.GetProcedureData(Ticket, ProcedureLog, Operators, ref EmailRecipients,
                                            ref EmailMessage, ref EmailSubject,
                                            ref WhatsAppRecipients, ref WhatsAppMessage);

                if (EmailRecipients.Count > 0)
                {
                    NotifierLib.FormatProcedure(ProcedureLog, ref EmailMessage);
                    NotifierLib.FormatProcedure(ProcedureLog, ref EmailSubject);

                    SendEmail(NotifierLib.Config[(int)Const.NotifierServer.SMTPServerConfigID].ConfigValue1,
                              int.Parse(NotifierLib.Config[(int)Const.NotifierServer.SMTPPortConfigID].ConfigValue1),
                              NotifierLib.Config[(int)Const.NotifierServer.SMTPSSLConfigID].ConfigValue1 == "1",
                              NotifierLib.Config[(int)Const.NotifierServer.SMTPUsernameConfigID].ConfigValue1,
                              NotifierLib.Config[(int)Const.NotifierServer.SMTPPasswordConfigID].ConfigValue1,
                              NotifierLib.Config[(int)Const.NotifierServer.SMTPAddressConfigID].ConfigValue1,
                              EmailRecipients,
                              EmailMessage,
                              EmailSubject);
                }

                if (WhatsAppRecipients.Count > 0)
                {

                }

            }
            catch (Exception e)
            {
                Log.WriteError("ERROR Notifier.NotifyProcedure: " + e.Message, "NotifyProcedure", "Notifier", "Landscape.ConfiguringAttributes", e);
            }
        }
        public static bool NotifyUserBadgeMobileUrl(AcsUserBadgeDelivery Item)
        {
            var ret = false;
            try
            {
                List<String> EmailRecipients = new List<String>();
                String EmailMessage = "", EmailSubject = "";



                EmailMessage = NotifierLib.Config[(int)Const.NotifierTemplate.userBadgeDeliveryToken].ConfigValue1;
                EmailSubject = NotifierLib.Config[(int)Const.NotifierTemplate.userBadgeDeliveryToken].ConfigValue3;

                if (!String.IsNullOrEmpty(Item.AcsUserEmail))
                {
                    EmailRecipients.Add(Item.AcsUserEmail);
                    NotifierLib.FormatUrlBadge(Item, ref EmailMessage);

                    var send = SendEmail(NotifierLib.Config[(int)Const.NotifierServer.SMTPServerConfigID].ConfigValue1,
                               int.Parse(NotifierLib.Config[(int)Const.NotifierServer.SMTPPortConfigID].ConfigValue1),
                               NotifierLib.Config[(int)Const.NotifierServer.SMTPSSLConfigID].ConfigValue1 == "1",
                               NotifierLib.Config[(int)Const.NotifierServer.SMTPUsernameConfigID].ConfigValue1,
                               NotifierLib.Config[(int)Const.NotifierServer.SMTPPasswordConfigID].ConfigValue1,
                               NotifierLib.Config[(int)Const.NotifierServer.SMTPAddressConfigID].ConfigValue1,
                               EmailRecipients,
                               EmailMessage,
                               EmailSubject);
                    ret = send;
                    return ret;
                }
                else
                    return ret;
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR Notifier.NotifyUserBadgeMobileUrl: " + e.Message, "NotifyUserBadgeMobileUrl", "Notifier", "Landscape.ConfiguringAttributes", e);
                return ret;
            }
        }

    }
}