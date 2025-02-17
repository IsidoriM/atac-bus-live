using System;
using System.Net;
using System.Linq;
using System.Net.Http;
using System.Web.Http;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.BLL;
using Landscape.DB.DML;
using Landscape.DB.DAL;
using Landscape.LogController;

namespace Landscape.AlarmNotifications.Controllers
{
    [RoutePrefix("Notifier")]
    public class NotifierController : ApiController
    {
        //[AllowAnonymous] //[Authorize(Roles = "System")]
        [HttpGet, Route("FormatAlarmText/{MultiattribID}/{MultiAttribStateID}/{DeviceID}/{ConfigID}/{ConfigValue}")]
        public HttpResponseMessage FormatAlarmText(int MultiattribID, int MultiAttribStateID, int DeviceID, int ConfigID, int ConfigValue)
        {
            try
            {
                String text = "";
                Device_BLL Device_bll = new Device_BLL();
                Device device = Device_bll.DeviceGet(-1, -1, DeviceID, 0, 0, 0, 0, 0, 0, 0, 0, null, null, null)[0];
                MultiAttribState_BLL MultiAttribState_bll = new MultiAttribState_BLL();
                MultiAttribState attribState = MultiAttribState_bll.MultiAttribStateGet(MultiAttribStateID, 0, 0, 0, 0, null, null)[0];
                Config_BLL Config_bll = new Config_BLL();

                switch (ConfigValue)
                {
                    case 1:
                        text = Config_bll.ConfigGet(ConfigID, 0, 0, null)[0].ConfigValue1;
                        break;
                    case 2:
                        text = Config_bll.ConfigGet(ConfigID, 0, 0, null)[0].ConfigValue2;
                        break;
                    case 4:
                        text = Config_bll.ConfigGet(ConfigID, 0, 0, null)[0].ConfigValue4;
                        break;
                    default:
                        text = "";
                        break;

                }

                NotifierLib.FormatAlarm(attribState.MultiAttribName,
                                        attribState.MultiAttribStateName,
                                        DateTime.Now,
                                        device.DeviceName,
                                        device.DeviceTypeName,
                                        device.DeviceModelName,
                                        device.LocationName,
                                        device.SiteName,
                                        ref text);

                Device_bll.CloseConnection();
                MultiAttribState_bll.CloseConnection();
                Config_bll.CloseConnection();

                return Request.CreateResponse(HttpStatusCode.OK, text);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL Notifier.FormatAlarmText: " + e.Message, "FormatAlarmText", "Notifier", "Landscape.AlarmNotifications", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR Notifier.FormatAlarmText: " + e.Message, "FormatAlarmText", "Notifier", "Landscape.AlarmNotifications", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

        //[AllowAnonymous] //[Authorize(Roles = "System")]
        [HttpPost, Route("SendEmail")]
        public HttpResponseMessage SendEmail(Email email)
        {
            try
            {
                Config_BLL Config_bll = new Config_BLL();
                List<Config> config = Config_bll.ConfigGet(0, 1, 6, null);
                Config_bll.CloseConnection();

                String smtp = config.FirstOrDefault(x => x.ConfigID == 1).ConfigValue1;
                String user = config.FirstOrDefault(x => x.ConfigID == 2).ConfigValue1;
                String pwd = config.FirstOrDefault(x => x.ConfigID == 3).ConfigValue1;
                String from = config.FirstOrDefault(x => x.ConfigID == 4).ConfigValue1;
                int port = int.Parse(config.FirstOrDefault(x => x.ConfigID == 5).ConfigValue1);
                bool ssl = config.FirstOrDefault(x => x.ConfigID == 6).ConfigValue1 == "1";

                Notifier.SendEmail(smtp, port, ssl, user, pwd, from, email.To, email.Body, email.Subject);

                return Request.CreateResponse(HttpStatusCode.OK, 0);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL Notifier.SendEmail: " + e.Message, "SendEmail", "Notifier", "Landscape.AlarmNotifications", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR Notifier.SendEmail: " + e.Message, "SendEmail", "Notifier", "Landscape.AlarmNotifications", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

        [HttpGet, Route("UpdateConfig")]
        public HttpResponseMessage UpdateConfig()
        {
            try
            {
                NotifierLib.UpdateConfig();
                return Request.CreateResponse(HttpStatusCode.OK, 1);
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR Notifier.UpdateConfig: " + e.Message, "UpdateConfig", "Notifier", "Landscape.AlarmNotifications", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }
    }
}