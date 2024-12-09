using System;
using System.Linq;
using System.Text;
using System.Timers;
using System.Net.Http;
using Landscape.Client;
using System.Threading;
using Newtonsoft.Json.Linq;
using System.Globalization;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.Management;

using Landscape.DB.BLL;
using Landscape.DB.DML;
using Landscape.DB.DAL;
using IdentityModel.Client;


namespace Landscape.PML
{
    public class PML_BASE
    {
        public Landscape_Client                         LandscapeClient;
        public String                                   StatusFormat        = "{0,-13}D{1,-7}A{2,-5}M{3,-5}{4,-25}{5,-35}=> {6,-20}";

        String                                          RegKeyPath;
        bool                                            LogIgnored          = true;
        bool                                            Initialized         = false;
        bool                                            IsConnected         = false;
        bool                                            GetAllDevices      = false;
        DateTime                                        LastReceivedCmdDate = DateTime.UtcNow;
        HttpClient                                      Client              = new HttpClient();
        EdgeNotifierClient                              NotifierClient      = null;
        
        ThreadTimer                                     TimerConnection     = new ThreadTimer();
        ThreadTimer                                     TimerKeepAlive      = new ThreadTimer();
        ThreadTimer                                     TimerCheckSignalR   = new ThreadTimer();

        StoredData<Dictionary<int, Device>>             Devices;
        StoredData<Dictionary<int?, Attrib>>            Attribs;
        StoredData<Dictionary<int?, MultiAttribState>>  MultiAttribs;
        StoredData<ConcurrentDictionary<DualKey, StatusUpdParams>> DeviceStatus;

        public void     Set(String Key, Object Value)   { PML_Config.Set(Key, Value);              }
        public Int32    GetInt(String ParamKey)         { return PML_Config.GetInt(ParamKey);      }
        public String   GetString(String ParamKey)      { return PML_Config.GetString(ParamKey);   }
        public Double   GetDouble(String ParamKey)      { return PML_Config.GetDouble(ParamKey);   }

        public event EventHandler Connected;
        public event EventHandler Disconnected;
        public event EventHandler<Command> CommandReceived;
        public event EventHandler<DateTime> StreamChanged;

        const int UPD_ERR_DATATYPE = -2;
        const int UPD_ERR_CHECKTYPE = -3;
        const int UPD_ERR_MULTIATTR = -4;
        const int UPD_ERR_USER = -10;
        const int MAX_LAST_RECEIVED_COMMAND_SECONDS = 90; // 90 perché al Federico II, in assenza di NTP l'ora cambia sempre di un minuto 
                                                          // e fa scattare subito il restart del servizio

        public void HideIgnored()
        {
            LogIgnored = false;
        }

        public ConcurrentDictionary<DualKey, StatusUpdParams> GetDeviceStatus()
        {
            return DeviceStatus.Data;
        }

        public List<Device> GetDeviceList()
        {
            return Devices.Data.Values.ToList<Device>();
        }

        public Dictionary<int, Device> GetDevices()
        {
            return Devices.Data;
        }

        public Dictionary<int?, Attrib> GetAttribs()
        {
            return Attribs.Data;
        }

        public Dictionary<int?, MultiAttribState> GetMultiAttribs()
        {
            return MultiAttribs.Data;
        }

        public bool ServerOnline
        {
            get
            {
                return IsConnected;
            }
            set
            {
                bool NewValue = value;

                if (!IsConnected && NewValue)
                {
                    IsConnected = NewValue;
                    LastReceivedCmdDate = DateTime.UtcNow;

                    // elimino eventuali stati inviati a EdgeNotifier ma non al server
                    // ottenendo la situazione reale degli attributi dal server
                    // durante la disconnessione con Landcape
                    GetConfig();

                    LogWriteActionInfo("LANDSCAPE", "ONLINE");

                    if (Connected != null)
                        Connected(this, null);
                }
                else if (IsConnected && !NewValue)
                {
                    IsConnected = NewValue;
                    LogWriteActionInfo("LANDSCAPE", "OFFLINE");

                    if (Disconnected != null)
                        Disconnected(this, null);
                }
            }
        }

        void RestartService()
        {
            try
            {
                if (Environment.UserInteractive)
                    return; // questa PML non sta girando in un servizio

                LogWriteActionInfo("SERVICE", "*** RESTART ***");

                Process process;
                string serviceName;
                ProcessStartInfo startInfo;
                ManagementObjectCollection collection;

                collection = new ManagementObjectSearcher($"SELECT * FROM Win32_Service where ProcessId = {Process.GetCurrentProcess().Id}").Get();
                serviceName = (string)collection.Cast<ManagementBaseObject>().First()["Name"];

                process = new Process();
                startInfo = new ProcessStartInfo();

                startInfo.FileName = "cmd.exe";
                startInfo.Arguments = $"/c net stop \"{serviceName}\" & net start \"{serviceName}\" ";
                process.StartInfo = startInfo;
                process.Start();
            }
            catch (Exception e)
            {
                Log.WriteError("PML_BASE.RestartService: " + e.Message);
            }
        }

        public PML_BASE(String RegKeyPath, List<PML_Param> AdditionalParameters, bool IsEdgeNotifier = false)
        {
            try
            {
                System.Threading.ThreadPool.SetMinThreads(100, 100);

                this.GetAllDevices = IsEdgeNotifier;
                this.RegKeyPath = RegKeyPath;
                PML_Config.Init(RegKeyPath, AdditionalParameters);
                PML_Config.LoadSettings();

                DeviceStatus = new StoredData<ConcurrentDictionary<DualKey, StatusUpdParams>>("_DeviceStatus.txt");

                Devices = new StoredData<Dictionary<int, Device>>("_Devices.txt");
                Attribs = new StoredData<Dictionary<int?, Attrib>>("_Attribs.txt");
                MultiAttribs = new StoredData<Dictionary<int?, MultiAttribState>>("_MultiAttribs.txt");

                if (PML_Config.GetInt("EdgeNotifierEnabled") == 1)
                    NotifierClient = new EdgeNotifierClient(PML_Config.GetString("EdgeNotifierHost"), PML_Config.GetInt("EdgeNotifierPort"));

                TimerConnection = new ThreadTimer(PML_Config.GetInt("CheckConnectionMs"));
                TimerConnection.Elapsed += TimerConnection_Elapsed;

                TimerKeepAlive = new ThreadTimer(PML_Config.GetInt("KeepAliveMs"));
                TimerKeepAlive.Elapsed += TimerKeepAlive_Elapsed;

                TimerCheckSignalR = new ThreadTimer(PML_Config.GetInt("CheckConnectionMs"));
                TimerCheckSignalR.Elapsed += TimerCheckSignalR_Elapsed;
            }
            catch (Exception e)
            {
                Log.WriteError("PML_BASE.Init: " + e.Message);
            }
        }

        private void TimerCheckSignalR_Elapsed(object sender, EventArgs e)
        {
            if (ServerOnline && DateTime.UtcNow.Subtract(LastReceivedCmdDate).TotalSeconds > MAX_LAST_RECEIVED_COMMAND_SECONDS)
                RestartService();
        }

        void TimerKeepAlive_Elapsed(object sender, EventArgs e)
        {
            if (!ServerOnline || !Initialized)
                return;

            try
            {
                int ret = LandscapeClient.GetInt("PML", "Alive", PML_Config.GetInt("PmlDeviceID").ToString()).Result;

                ServerOnline = ret > 0;
            }
            catch (Exception ex)
            {
                ServerOnline = false;
            }
        }

        void ProcessUnsents()
        {
            StatusUpdParams Params;

            if (!ServerOnline || !Initialized)
                return;

            PML_Unsent.LoadFiles();

            if(PML_Unsent.Count()==0)
                return;

            LogWriteActionInfo("UNSENTS", PML_Unsent.Count().ToString());

            for (int i = PML_Unsent.Count()-1; i >=0; i--)
            {
                Params = PML_Unsent.GetAt(i);

                if (SendDeviceStatus(Params, false))
                    PML_Unsent.RemoveAt(i);
            }

            LogWriteActionInfo("UNSENTS", PML_Unsent.Count().ToString());
        }

        public bool CloseCommand(Command Item)
        {
            try
            {
                int ret = LandscapeClient.GetInt("Command", "CommandClose", Item).Result;
                return ret > 0;
            }
            catch (Exception e)
            {
                Log.WriteError("PML_BASE.CloseCommand: " + e.Message);
                return false;
            }
        }

        // lasciato per retrocompatibilità
        public void ResetCommand()
        {

        }

        void TimerConnection_Elapsed(object sender, EventArgs e)
        {
            ConnectToServer();
        }

        public void GetConfig()
        {
            try
            {
                StatusAttribParam Params;
                List<StatusAttrib> StatusAttribs = new List<StatusAttrib>();

                Params = new StatusAttribParam()
                {
                    DeviceID = GetAllDevices ? 0 : PML_Config.GetInt("PmlDeviceID"),
                    GetChildren = true
                    //,FromPmlOnly = true
                };

                StatusAttribs = LandscapeClient.GetList("Status", "StatusAttribGet", Params).Result.ToObject<List<StatusAttrib>>();

                DeviceStatus.Data    =       new ConcurrentDictionary<DualKey, StatusUpdParams>
                                        (
                                            StatusAttribs.ToDictionary
                                            (
                                                x => new DualKey(x.DeviceID, x.AttribID),
                                                x => new StatusUpdParams()
                                                {
                                                    DeviceID = x.DeviceID,
                                                    AttribID = x.AttribID,
                                                    MultiAttribStateID = x.MultiAttribStateID,
                                                    ValueInteger = x.StatusValueInteger,
                                                    ValueVarchar = x.StatusValueVarchar,
                                                    ValueDateTime = x.StatusValueDateTime,
                                                    ValueDecimal = x.StatusValueDecimal
                                                }
                                            )
                                        );

                Devices.Data         =       new Dictionary<int, Device>
                                        (
                                            StatusAttribs.GroupBy(x => x.DeviceID).
                                            Select(g => g.First()).ToDictionary
                                            (
                                                x => x.DeviceID,
                                                x => new Device()
                                                {
                                                    DeviceID = x.DeviceID,
                                                    DeviceName = x.DeviceName,
                                                    DeviceParentID = x.DeviceParentID,
                                                    DeviceModelDeviceTypeID = x.DeviceTypeID,
                                                    DeviceDeviceModelID = x.DeviceModelID,
                                                    DeviceTagID = x.TagID
                                                }
                                            )
                                        );

                Attribs.Data =          LandscapeClient.GetList("Attrib", "AttribGet", "0/0/0/0/NULL").
                                        Result.ToObject<List<Attrib>>().
                                        ToDictionary(x => x.AttribID, x => x);

                MultiAttribs.Data =     LandscapeClient.GetList("MultiAttribState", "MultiAttribStateGet", "0/0/0/0/0/NULL/NULL").
                                        Result.ToObject<List<MultiAttribState>>().
                                        ToDictionary(x => x.MultiAttribStateID, x => x);

                DeviceStatus.Save();

                if (!Initialized)
                {
                    LogWriteActionInfo("INIT", "DONE");
                    Initialized = true;
                }

             }
            catch (Exception e)
            {
                Log.WriteError("PML_BASE.GetConfig: " + e.Message +"\n"+ e.StackTrace);
            }
        }

        bool ConnectToServer()
        {
            try
            {
                bool Online = false;

                if (ServerOnline)
                    return true; // già connesso
                //FB
                // Autenticazione tramite Identity Server come client 
                if (PML_Config.GetInt("EnableIdentityServer") !=0)
                {
                    Online = SetAcessToken().Result;
                }
                else
                {
                    Online = LandscapeClient.Login(  PML_Config.GetString("UserName"),
                                               PML_Config.GetString("UserPwd")).Result;
                }


                //if (Online && MultiAttribs.Count == 0)
                //    GetConfig();

                ServerOnline = Online;

                if (ServerOnline)
                    ProcessUnsents();

            }
            catch (Exception e)
            {
                ServerOnline = false;
                Log.WriteError("PML_BASE.ConnectToServer: " + e.Message);
            }

            return ServerOnline;
        }

        //FB nuovo metodo per chiamare Identity 
        public async Task<bool> SetAcessToken()
        {
            try
            {
                //FB to delete when debug is over 
                HttpClientHandler clientHandler = new HttpClientHandler();
                clientHandler.ServerCertificateCustomValidationCallback = (sender, cert, chain, sslPolicyErrors) => { return true; };

                // Pass the handler to httpclient(from you are calling api)
                HttpClient client = new HttpClient(clientHandler);

               
                var document = await client.GetDiscoveryDocumentAsync(PML_Config.GetString("IdentityServerURL"));
                var tokenResponse = await client.RequestClientCredentialsTokenAsync(new ClientCredentialsTokenRequest
                {
                    Address = document.TokenEndpoint,
                    ClientId = PML_Config.GetString("UserName"),
                    ClientSecret = PML_Config.GetString("UserPwd"),
                    Scope = "ApiLandscape ApiPML"
                });
                if (tokenResponse.IsError)
                {
                    Log.WriteError("PML_BASE.ConnectToServer: " + tokenResponse.Error + " \nurl error: " + document.Error);
                    return false;
                }
                else
                {
                    LandscapeClient.SetBearerToken(tokenResponse.AccessToken);
                    Log.WriteInfo($"Token by Identity Server sucessfully achieved ");
                    return true;
                }

            }
            catch (Exception e)
            {
                Log.WriteError("PML_BASE.ConnectToServer: " + e.Message);
                return false;
            }
        }

        public void  Start()
        {
            try
            {
                LogWriteActionInfo("PML","START");
                LandscapeClient = new Landscape_Client(new Uri(PML_Config.GetString("ServerURL")));
                LandscapeClient.CommandReceived += Client_CommandReceived;
                LandscapeClient.StreamChanged += Client_StreamChanged;
                LandscapeClient.SignalRStatusChanged += Client_SignalRStatusChanged;
                LogIgnored = PML_Config.GetInt("HideIgnored") == 0;
                ConnectToServer();
                TimerConnection.Start();
                TimerKeepAlive.Start();
                TimerCheckSignalR.Start();
            }
            catch (Exception e)
            {
                Log.WriteError("PML_BASE.Start: " + e.Message);
            }
        }

        void Client_SignalRStatusChanged(object sender, string e)
        {
            Log.WriteInfo("SIGNALR: " + e);
        }

        void Client_StreamChanged(object sender, DateTime e)
        {
            if (StreamChanged != null)
            {
          //      Log.WriteInfo("STREAMING STATUS CHANGED");
                StreamChanged(this, e);
            }
        }

        void Client_CommandReceived(object sender, Command e)
        {
            LastReceivedCmdDate = DateTime.UtcNow;

            if (e.CommandPmlDeviceID == PML_Config.GetInt("PmlDeviceID"))
            {
                Log.WriteInfo("RECEIVED COMMAND " + e.CommandTypeID);
                if(CommandReceived != null)
                    CommandReceived(this, e);
            }
        }

        bool StatusAssigned(StatusUpdParams Params)
        {
            StatusUpdParams Found;

            if (!DeviceStatus.Data.TryGetValue(new DualKey(Params.DeviceID, Params.AttribID), out Found))
                return false;

            //if (Found.MultiAttribStateID != null/* && Found.MultiAttribStateID > 0*/)
            if (Found.MultiAttribStateID >0)
                return Params.MultiAttribStateID == Found.MultiAttribStateID;

            return  Params.ValueInteger  == Found.ValueInteger &&
                    Params.ValueVarchar  == Found.ValueVarchar &&
                    Params.ValueDecimal  == Found.ValueDecimal &&
                    Params.ValueDateTime == Found.ValueDateTime;
        }

        public string TruncateString(string str, int maxLength)
        {
            return str.Length <= maxLength ? str : str.Remove(maxLength) + "(...)";
        }

        public void LogStatus(StatusUpdParams Params, String Result, string pmlName = "")
        {
            String Val = "?";
            String StatusStr = "?";
            String Action = "?";
            String DeviceName = "?";
            ConsoleColor TextColor = ConsoleColor.Gray;

            if (Devices.Data.ContainsKey(Params.DeviceID))
                DeviceName = TruncateString(Devices.Data[Params.DeviceID].DeviceName,19);

            if (Params.MultiAttribStateID != null)
            {
                if (Attribs.Data.ContainsKey(Params.AttribID) &&
                    MultiAttribs.Data.ContainsKey(Params.MultiAttribStateID))
                    StatusStr = Attribs.Data[Params.AttribID].AttribName + "=" +
                                MultiAttribs.Data[Params.MultiAttribStateID].
                                MultiAttribStateName;

                if (MultiAttribs.Data.ContainsKey(Params.MultiAttribStateID))
                {
                    Action = MultiAttribs.Data[Params.MultiAttribStateID].
                             StatePriorityName.ToUpper();

                    switch (MultiAttribs.Data[Params.MultiAttribStateID].
                            MultiAttribStatePriorityID)
                    {
                        //case 1: TextColor = ConsoleColor.Blue; break;
                        //case 2: TextColor = ConsoleColor.Yellow; break;
                        //case 3: TextColor = ConsoleColor.Red; break;
                        //case 4: TextColor = ConsoleColor.Green; break;
                        //case 5: TextColor = ConsoleColor.Gray; break;

                        case 1: TextColor = ConsoleColor.Blue; break;
                        case 2: TextColor = ConsoleColor.Red; break;
                        case 3: TextColor = ConsoleColor.Gray; break;
                        case 4: TextColor = ConsoleColor.Yellow; break;
                        case 5: TextColor = ConsoleColor.Magenta; break;
                        case 6: TextColor = ConsoleColor.Green; break;
                        case 7: TextColor = ConsoleColor.Cyan; break;
                    }
                }
            }
            else
            {
                Action = "SET";

                if (Params.ValueInteger != null)
                    Val = Params.ValueInteger.ToString();

                if (Params.ValueDecimal != null)
                    Val = ((Decimal)Params.ValueDecimal).ToString("F");

                if (Params.ValueVarchar != null)
                    Val = TruncateString(Params.ValueVarchar, 10);

                if (Params.ValueDateTime != null)
                    Val = ((DateTime)Params.ValueDateTime).ToString("dd/MM/yyyy HH:mm:ss");

                StatusStr = Attribs.Data[Params.AttribID].AttribName + "=" + Val;
            }

            StatusStr = TruncateString(StatusStr, 29);

            pmlName = pmlName != "" ? $"[{pmlName}]\t" : "";
            StatusStr = pmlName + String.Format(StatusFormat, Action, Params.DeviceID, Params.AttribID,
                                                Params.MultiAttribStateID, DeviceName, StatusStr, Result);

            Log.WriteInfo(StatusStr, TextColor);
        }

        public bool SendDeviceStatus(StatusUpdParams Params, bool DisableIgnore = false)
        {
            int ret;
            
            if (DisableIgnore || !StatusAssigned(Params) || Params.StatusUpdate != null) // status unassigned
            {
                ret = ProcessStatus(Params);

                if (ret > 0) // attrib updated
                {
                    if (Params.StatusUpdate == null)//se dato storico non aggiorna stato corrente
                    {
                        DeviceStatus.Data.AddOrUpdate(new DualKey(Params.DeviceID, Params.AttribID), Params, (key, old) => Params);
                        DeviceStatus.Save();
                    }
                }
                else if (ret == UPD_ERR_CHECKTYPE || ret == UPD_ERR_DATATYPE || ret == UPD_ERR_MULTIATTR || ret == UPD_ERR_USER)
                {
                    return false;
                }
                else // not sent 
                {
                    //DeviceStatus.AddOrUpdate(new DualKey(Params.DeviceID, Params.AttribID), Params, (key, old) => Params);
                    //PML_Unsent.Add(Params);
                    //LogStatus(Params, "UNSENT");
                    return false;
                }
            }
            else // status alredy assigned
            {
                if (LogIgnored)
                    LogStatus(Params, "IGNORED");
            }

            return true;
        }

        public int ProcessStatus(StatusUpdParams Params, string PmlName = "")
        {
            try
            {
                int result = -1;

                if (NotifierClient != null)
                {
                    // se è inizializzato il client, devo inviare lo stato al notificatore edge locale
                    result = NotifierClient.SendStatus(new EdgeStatusUpd(RegKeyPath, Params));
                }
                else
                {
                    if (!ServerOnline)
                        return 0;

                    try
                    {
                        result = LandscapeClient.GetInt("Status", "StatusUpd", Params).Result;
                    }
                    catch (Exception se)
                    {
                        if (se.InnerException != null && se.InnerException.HResult == -1)
                        {
                            // se HResult = -1 allora è internal server error
                            result = -2;
                        }
                        else
                        {
                            ServerOnline = false;
                            result = 0;
                        }
                    }
                }

                LogStatus(Params, GetRetStr(result), PmlName);
                return result;
            }
            catch (Exception e)
            {
                Log.WriteError($"ProcessStatus ERROR: {e.Message}");
                return -1;
            }
        }

        String GetRetStr(int result)
        {
            if (result > 0)
                return "OK";

            switch (result)
            {
                case 0:     return "OFFLINE";
                case -2:    return "WRONG ATTRIB";
                case -3:    return "NULL VALUE";
                case -4:    return "WRONG STATE";
                case -10:   return "UNAUTORIZED";
                default:    return "ERROR";
            }
        }

        public List<StatusUpdParams> GetStatus()
        {
            return DeviceStatus.Data.Values.ToList<StatusUpdParams>();
        }

        public void LogWriteActionInfo(String Action, String Result)
        {
            Log.WriteInfo(String.Format("{0,-13}{1}", Action, Result), TextMode.INFO);
        }

        public void Stop()
        {
            LogWriteActionInfo("PML","STOP");
            TimerConnection.Stop();
            TimerKeepAlive.Stop();
            TimerCheckSignalR.Stop();
        }
    }
}
