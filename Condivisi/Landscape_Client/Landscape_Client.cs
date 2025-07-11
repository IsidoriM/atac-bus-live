using System;
using System.IO;
using System.Net.Http;
using System.Collections;
using Newtonsoft.Json.Linq;
using System.Threading.Tasks;
using System.Net.Http.Headers;
using Microsoft.AspNet.Identity;
using System.Xml.Serialization;
using System.Collections.Generic;
using System.Net.Http.Formatting;
using Microsoft.AspNet.SignalR.Client;
using Microsoft.AspNet.SignalR.Client.Hubs;

using System.Net;
using System.Threading;

using Landscape.DB.BLL;
using Landscape.DB.DML;
using Landscape.DB.DAL;
using Newtonsoft.Json;
using IdentityModel.Client;

namespace Landscape.Client
{
    class Login
    {
        public string UserName { get; set; }
        public string Password { get; set; }
    }

    public class RegisterBindingModel
    {
        public string UserName { get; set; }
        public string GivenName { get; set; }
        public string FiscalCode { get; set; }
        public string Surname { get; set; }
        public string RoleName { get; set; }
        public int RoleID { get; set; }
        public string UserEmail { get; set; }
        public string UserEmail2 { get; set; }
        public string UserCompany { get; set; }
        public string UserPhone { get; set; }
        public string UserPhone2 { get; set; }
        public string UserNotes { get; set; }
        public string Password { get; set; }
        public bool UserMaskPrivacy { get; set; }
        public bool UserPwdChangeRequired { get; set; }
        public int TenantID { get; set; }
        public int[] TenantsUpd { get; set; }
        public int[] AcsBadgeClassificationUpd { get; set; }
        public DateTime? UserExpireDate { get; set; }
        public string UserIdentCode { get; set; }
        public String UserNotifyEmail { get; set; }
        public String UserNotifySms { get; set; }
        public String UserNotifyTelegram { get; set; }
        public bool UserNotifyEmailOn { get; set; }
        public bool UserNotifySmsOn { get; set; }
        public bool UserNotifyTelegramOn { get; set; }
        public bool UserVirtualReception { get; set; }
    }

    public class ChangePasswordBindingModel
    {
        public string UserId { get; set; }
        public string OldPassword { get; set; }
        public string NewPassword { get; set; }
        public string ConfirmPassword { get; set; }
    }

    public class ChangeRoleBindingModel
    {
        public string UserName { get; set; }
        public string RoleNow { get; set; }
        public string RoleNew { get; set; }
    }

    [Serializable]
    public class RegisterResultModel
    {
        public string ErrorMessage { get; set; }
        public string UserId { get; set; }
    }

    public class UserInfoViewModel
    {
        public int UserID { get; set; }
        public string UserName { get; set; }
        public String UserSurname { get; set; }
        public String UserGivenName { get; set; }
        public bool HasRegistered { get; set; }
        public string LoginProvider { get; set; }
        public int RoleID { get; set; }
        public string RoleName { get; set; }
        public bool CommandsEnabled { get; set; }
        public bool MaskPrivacy { get; set; }
        public bool PwdChangeRequired { get; set; }
        public int TenantID { get; set; }
        public string PrivateIP { get; set; }
        public List<AuthUserFunction> SecurityView { get; set; }

        public bool VrReception { get; set; }
        public List<Tenant> Tenants { get; set; }
    }

    public class ONE_Exception : Exception
    {
        public ONE_Exception(int code, String Message) : base(Message) { base.HResult = code; }
    }

    public class Landscape_Client
    {
        Uri OneUri;
        Cookie authCookie;
        HubConnection hubConnection = null;
        HubProxy hubProxy = null;
        //FG per bypassare il controllo certificati ssl se eseguito in .netcore va aggiunta in HttpClient ServerCertificateCustomValidationCallback = HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
        //se la stessa classe di landscape_client è usata in un eseguibile .NetFramework allora serve 
        //System.Net.ServicePointManager.ServerCertificateValidationCallback = ((sender, certificate, chain, sslPolicyErrors) => true);
        //già presente nel metodo init

        //public HttpClient Client = new HttpClient(new HttpClientHandler{UseProxy = false, Proxy = null});
        public HttpClient Client = new HttpClient(new HttpClientHandler{UseProxy = false, Proxy = null, ServerCertificateCustomValidationCallback = HttpClientHandler.DangerousAcceptAnyServerCertificateValidator});
       
        public event EventHandler<Command> CommandReceived;
        public event EventHandler<Command> CommandClosed;
        public event EventHandler<DateTime> StreamChanged;
        public event EventHandler<String> SignalRStatusChanged;
        public event EventHandler<StatusAttrib> AttribChange;
        IDisposable evtCmdReceive = null;
        IDisposable evtCmdClose = null;
        IDisposable evtStream = null;
        IDisposable evtAttribChange = null;

        public Landscape_Client(Uri OneServerUri)
        {
            Init(OneServerUri);
        }

        public void ParseErr(String Message, out int ErrCode, out String ErrMessage)
        {
            ErrCode = -1;
            ErrMessage = Message;

            try
            {
                Message = Message.Substring(12, Message.Length - 12).Replace("\"}", "");
                String[] Split = Message.Split('$');
                ErrCode = int.Parse(Split[0]);
                ErrMessage = Split[1];
            }
            catch
            {

            }
        }

        private void Init(Uri OneServerUri)
        {
            String Uri = OneServerUri.ToString();

            if (Uri.Substring(Uri.Length - 1) != "/")
                Uri += "/";

            OneUri = new Uri(Uri);

            Client.DefaultRequestHeaders.Accept.Clear();
            Client.BaseAddress = OneUri;
            Client.DefaultRequestHeaders.Accept.Clear();
            Client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            // max api execution time (cannot be changed at runtime)
            Client.Timeout = new TimeSpan(0, 0, 0, 0, 180000);

            // ignore certificate signing validation
            System.Net.ServicePointManager.ServerCertificateValidationCallback = ((sender, certificate, chain, sslPolicyErrors) => true);
        }

        public void StopHub()
        {
            if (hubConnection != null)
            {
                //hubConnection.Stop();
                hubConnection.Dispose();
            }

            if (evtCmdReceive != null)
                evtCmdReceive.Dispose();

            if (evtCmdClose != null)
                evtCmdClose.Dispose();

            if (evtStream != null)
                evtStream.Dispose();

            if (evtAttribChange != null)
                evtAttribChange.Dispose();
        }

        void StartHub()
        {
            try
            {
                StopHub();
                
                hubConnection = new HubConnection(OneUri.ToString());
                hubConnection.CookieContainer = new System.Net.CookieContainer();

                hubConnection.CookieContainer.Add(authCookie);
                hubProxy = (HubProxy)hubConnection.CreateHubProxy("eventsHub");

                hubConnection.StateChanged += hubConnection_StateChanged;
                hubConnection.Closed += hubConnection_Closed;

                hubConnection.Start().ContinueWith(task =>
                {
                    //if (task.IsFaulted)
                    //    Console.WriteLine("StartHub: {0}", task.Exception.GetBaseException());

                    if (task.IsCompleted)
                    {
                        evtCmdReceive = hubProxy.On<Command>("onCommandReceive", param =>
                        {
                            if (CommandReceived != null)
                                CommandReceived(this, param);
                        });

                        evtCmdClose = hubProxy.On<Command>("onCommandClose", param =>
                        {
                            if (CommandClosed != null)
                                CommandClosed(this, param);
                        });

                        evtStream = hubProxy.On<DateTime>("onStreamChange", param =>
                        {
                            if (StreamChanged != null)
                                StreamChanged(this, param);
                        });

                        evtAttribChange = hubProxy.On<StatusAttrib>("onAttribChange", param =>
                        {
                            if (AttribChange != null)
                                AttribChange(this, param);
                        });
                    }

                }).Wait(10000);
                

                if (StreamChanged != null)
                    StreamChanged(this, DateTime.Now);
                
            }
            catch (Exception)
            {
            
            }
        }

        void hubConnection_StateChanged(StateChange obj)
        {
            if (SignalRStatusChanged != null)
                SignalRStatusChanged(null, obj.NewState.ToString());
        }

        void hubConnection_Closed()
        {
            StartHub();
        }

        //FG Identity Server implementation
        public void SetBearerToken(string token)
        {
            var cookie = new Cookie("access_token", token);
            cookie.Domain = OneUri.Host;
            authCookie = cookie;
            authCookie.Value = token;
            Client.SetBearerToken(authCookie.Value);
            new Thread(() =>
            {
                if (hubConnection == null)
                    StartHub();

            }).Start();
        }

        //RDD TEST nuovo metodo per chiamare Identity 
        public async Task<bool> SetAcessTokenFromLandscapeClient(string IdentityServerURL, string UserName, string UserPwd)
        {
            try
            {
                //FB to delete when debug is over 
                HttpClientHandler clientHandler = new HttpClientHandler();
                clientHandler.ServerCertificateCustomValidationCallback = (sender, cert, chain, sslPolicyErrors) => { return true; };

                // Pass the handler to httpclient(from you are calling api)
                HttpClient client = new HttpClient(clientHandler);


                var document = await client.GetDiscoveryDocumentAsync(IdentityServerURL);
                var tokenResponse = await client.RequestClientCredentialsTokenAsync(new ClientCredentialsTokenRequest
                {
                    Address = document.TokenEndpoint,
                    ClientId = UserName,
                    ClientSecret = UserPwd,
                    Scope = "ApiLandscape ApiPML"
                });
                if (tokenResponse.IsError)
                {
                    //Log.WriteError("PML_BASE.ConnectToServer: " + tokenResponse.Error + " \nurl error: " + document.Error);
                    return false;
                }
                else
                {
                    SetBearerToken(tokenResponse.AccessToken);
                    //Log.WriteInfo($"Token by Identity Server sucessfully achieved ");
                    return true;
                }

            }
            catch (Exception)
            {
                //Log.WriteError("PML_BASE.ConnectToServer: " + e.Message);
                return false;
            }
        }

        public async Task SetConnectionCookie(Cookie cookie)
        {


            cookie.Domain = OneUri.Host;
            authCookie = cookie;


            //FG Identity Server implementation
            Client.SetBearerToken(authCookie.Value);
            //Client.DefaultRequestHeaders.Add("Authorization", "Bearer "+authCookie.Value);

            new Thread(() =>
            {
                if (hubConnection == null)
                    StartHub();

            }).Start();
        }

        private String FormatParameters(String Request)
        {
            String Param;
            String[] Parameters = Request.Split('/');
            String NewRequest = "";

            for (int i = 0; i < Parameters.Length; i++)
            {
                Param = Parameters[i] == "" ? "NULL" : Parameters[i];
                NewRequest += "/" + Param;
            }

            return NewRequest;
        }

        public String DateTimeToString(DateTime? Date)
        {
            if (Date == null)
                return "";

            return ((DateTime)Date).ToString("MMddyyyyHHmmss");
        }

        private String GetUri(String Model, String Method, String Parameters)
        {
            if (Parameters != "")
                Parameters = FormatParameters(Parameters);

            return Model + "/" + Method + Parameters;
        }

        //RDD creazione json per chiamare PostAsync e non direttamente PostAsJsonAsync 
        //    che crea problemi nel chiamae controller asp.net da asp.net core
        public HttpContent CreateContentFromObj(Object obj)
        {
            var dataAsString = JsonConvert.SerializeObject(obj);
            var content = new StringContent(dataAsString);
            content.Headers.ContentType = new MediaTypeHeaderValue("application/json");
            return content;
        }


        public async Task<bool> Login(String User, String Key)
        {
            int ErrCode = 0;
            String ErrMsg = "";
            HttpResponseMessage response = new HttpResponseMessage();
            Login Creds = new Login() { UserName = User, Password = Key };

            //RDD
            response = await Client.PostAsync("Account/Login", CreateContentFromObj(Creds)).ConfigureAwait(false);
            //response = await Client.PostAsJsonAsync("Account/Login", Creds).ConfigureAwait(false);

            if (response.IsSuccessStatusCode)
            {
                String responseStr = response.ToString();
                String cookie = responseStr.Split(new string[] {"Set-Cookie: .AspNet.Cookies="}, StringSplitOptions.None)[1].Split(';')[0].Trim();
                authCookie = new Cookie(".AspNet.Cookies", cookie) { Domain = OneUri.Host };

                new Thread(() =>
                {
                    if (hubConnection == null)
                        StartHub();

                }).Start();
                
                return true;
            }
            else if (response.StatusCode == System.Net.HttpStatusCode.InternalServerError)
            {
                ParseErr(response.Content.ReadAsStringAsync().Result, out ErrCode, out ErrMsg);
                throw new ONE_Exception(ErrCode, ErrMsg);
            }
            else
            {
                return false;
            }
        }

       public async Task<String> Register( String _UserName, String _GivenName, String _Surname, String _FiscalCode,
                                            String _Email, String _Email2, String _Phone, String _Phone2, String _Company, String _Notes,
                                            int _RoleID, String _RoleName, int _tenantID, int[] _userTenants, int[] _userBadgeClasses, bool _UserMaskPrivacy, bool _UserPwdChangeRequired, String _Key,
                                            DateTime? UserExpireDate, string UserNotifyEmail, string UserNotifySms, bool UserNotifyEmailOn, bool UserNotifySmsOn, string UserNotifyTelegram, bool UserNotifyTelegramOn, bool UserVirtualReception)
        {
            int ErrCode;
            String ErrMsg;
            HttpResponseMessage response = new HttpResponseMessage();
            RegisterBindingModel Creds = new RegisterBindingModel() {   GivenName = _GivenName,
                                                                        Surname = _Surname,
                                                                        UserName = _UserName,
                                                                        FiscalCode = _FiscalCode,
                                                                        Password = _Key,
                                                                        UserEmail =_Email,
                                                                        UserEmail2 = _Email2,
                                                                        UserPhone = _Phone,
                                                                        UserPhone2 = _Phone2,
                                                                        UserCompany = _Company,
                                                                        UserNotes = _Notes,
                                                                        RoleID = _RoleID,
                                                                        RoleName = _RoleName,
                                                                        TenantID = _tenantID,
                                                                        TenantsUpd = _userTenants,
                                                                        AcsBadgeClassificationUpd= _userBadgeClasses,
                                                                        UserMaskPrivacy = _UserMaskPrivacy,
                                                                        UserPwdChangeRequired = _UserPwdChangeRequired,
                                                                        UserExpireDate = UserExpireDate,
                                                                        UserNotifyEmail = UserNotifyEmail,
                                                                        UserNotifyEmailOn= UserNotifyEmailOn,
                                                                        UserNotifySms = UserNotifySms,
                                                                        UserNotifySmsOn= UserNotifySmsOn,
                                                                        UserNotifyTelegram= UserNotifyTelegram,
                                                                        UserNotifyTelegramOn= UserNotifyTelegramOn,
                                                                        UserVirtualReception = UserVirtualReception
            };

            //RDD
            response = await Client.PostAsync("Account/Register", CreateContentFromObj(Creds)).ConfigureAwait(false);
            //response = await Client.PostAsJsonAsync("Account/Register", Creds).ConfigureAwait(false);


            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadAsAsync<String>().ConfigureAwait(false);
            }
            else if (response.StatusCode == System.Net.HttpStatusCode.InternalServerError)
            {
                ParseErr(response.Content.ReadAsStringAsync().Result, out ErrCode, out ErrMsg);
                throw new ONE_Exception(ErrCode, ErrMsg);
            }

            return response.Content.ReadAsAsync<String>().Result;
        }

        public async Task<String> ChangePassword(String UsId, String Key)
        {
            int ErrCode;
            String ErrMsg;
            HttpResponseMessage response = new HttpResponseMessage();
            ChangePasswordBindingModel Creds = new ChangePasswordBindingModel() { UserId = UsId, NewPassword = Key };

            //RDD
            response = await Client.PostAsync("Account/ChangePassword", CreateContentFromObj(Creds)).ConfigureAwait(false);
            //response = await Client.PostAsJsonAsync("Account/ChangePassword", Creds).ConfigureAwait(false);

            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadAsAsync<String>().ConfigureAwait(false);
            }
            else if (response.StatusCode == System.Net.HttpStatusCode.InternalServerError)
            {
                ParseErr(response.Content.ReadAsStringAsync().Result, out ErrCode, out ErrMsg);
                throw new ONE_Exception(ErrCode, ErrMsg);
            }

            return response.Content.ReadAsAsync<String>().Result;
        }

        public async Task<String> ChangeMyPassword(String OldKey, String Key)
        {
            int ErrCode;
            String ErrMsg;
            HttpResponseMessage response = new HttpResponseMessage();
            ChangePasswordBindingModel Creds = new ChangePasswordBindingModel() { UserId = "", NewPassword = Key, OldPassword = OldKey };
            //RDD
            response = await Client.PostAsync("Account/ChangeMyPassword", CreateContentFromObj(Creds)).ConfigureAwait(false);
            //response = await Client.PostAsJsonAsync("Account/ChangeMyPassword", Creds).ConfigureAwait(false);

            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadAsAsync<String>().ConfigureAwait(false);
            }
            else if (response.StatusCode == System.Net.HttpStatusCode.InternalServerError)
            {
                ParseErr(response.Content.ReadAsStringAsync().Result, out ErrCode, out ErrMsg);
                throw new ONE_Exception(ErrCode, ErrMsg);
            }

            return response.Content.ReadAsAsync<String>().Result;
        }

        public async Task<String> ChangeRole(String Username, string RoleNow, string RoleNew)
        {
            int ErrCode;
            String ErrMsg;
            HttpResponseMessage response = new HttpResponseMessage();
            ChangeRoleBindingModel Creds = new ChangeRoleBindingModel() { UserName = Username, RoleNow = RoleNow, RoleNew = RoleNew };

            //RDD
            response = await Client.PostAsync("Account/ChangeRole", CreateContentFromObj(Creds)).ConfigureAwait(false);
            //response = await Client.PostAsJsonAsync("Account/ChangeRole", Creds).ConfigureAwait(false);

            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadAsAsync<String>().ConfigureAwait(false);
            }
            else if (response.StatusCode == System.Net.HttpStatusCode.InternalServerError)
            {
                ParseErr(response.Content.ReadAsStringAsync().Result, out ErrCode, out ErrMsg);
                throw new ONE_Exception(ErrCode, ErrMsg);
            }

            return response.Content.ReadAsAsync<String>().Result;

        }
        public async Task<Boolean> DeleteRole(String Username, string RoleNow)
        {
            HttpResponseMessage response = new HttpResponseMessage();
            ChangeRoleBindingModel Creds = new ChangeRoleBindingModel() { UserName = Username, RoleNow = RoleNow, RoleNew = "" };

            //RDD
            response = await Client.PostAsync("Account/DeleteRole", CreateContentFromObj(Creds)).ConfigureAwait(false);
            //response = await Client.PostAsJsonAsync("Account/DeleteRole", Creds).ConfigureAwait(false);

            IdentityResult x = response.Content.ReadAsAsync<IdentityResult>().Result;
            return true;
        }

        public async Task<Boolean> AddRole(String Username, string RoleNow)
        {
            HttpResponseMessage response = new HttpResponseMessage();
            ChangeRoleBindingModel Creds = new ChangeRoleBindingModel() { UserName = Username, RoleNow = RoleNow, RoleNew = "" };

            //RDD
            response = await Client.PostAsync("Account/AddRole", CreateContentFromObj(Creds)).ConfigureAwait(false);
            //response = await Client.PostAsJsonAsync("Account/AddRole", Creds).ConfigureAwait(false);

            IdentityResult x = response.Content.ReadAsAsync<IdentityResult>().Result;
            return true;
        }

        public async Task<UserInfoViewModel> GetUserInfo()
        {
          
            int ErrCode = 0;
            String ErrMsg = "";
            HttpResponseMessage response = new HttpResponseMessage();

            response = await Client.GetAsync(GetUri("Account", "UserInfo", "")).ConfigureAwait(false);

            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadAsAsync<UserInfoViewModel>().ConfigureAwait(false);
            }
            else if (response.StatusCode == System.Net.HttpStatusCode.InternalServerError)
            {
                ParseErr(response.Content.ReadAsStringAsync().Result, out ErrCode, out ErrMsg);
                throw new ONE_Exception(ErrCode, ErrMsg);
            }
            else
            {
                return null;
            }
        }

        public async Task<List<AuthUserFunction>> GetUserInfoSecurity()
        {

            int ErrCode = 0;
            String ErrMsg = "";
            HttpResponseMessage response = new HttpResponseMessage();

            response = await Client.GetAsync(GetUri("Role", "AuthUserFunctionsGet", "2")).ConfigureAwait(false);

            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadAsAsync<List<AuthUserFunction>>().ConfigureAwait(false);
            }
            else if (response.StatusCode == System.Net.HttpStatusCode.InternalServerError)
            {
                ParseErr(response.Content.ReadAsStringAsync().Result, out ErrCode, out ErrMsg);
                throw new ONE_Exception(ErrCode, ErrMsg);
            }
            else
            {
                return null;
            }
        }

        public async Task<DateTime> GetDateTime(String Model, String Method, String Parameters)
        {
            int ErrCode = 0;
            String ErrMsg = "";
            HttpResponseMessage response = new HttpResponseMessage();

            response = await Client.GetAsync(GetUri(Model, Method, Parameters)).ConfigureAwait(false);

            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadAsAsync<DateTime>().ConfigureAwait(false); 
            }
            else if (response.StatusCode == System.Net.HttpStatusCode.InternalServerError)
            {
                ParseErr(response.Content.ReadAsStringAsync().Result, out ErrCode, out ErrMsg);
                throw new ONE_Exception(ErrCode, ErrMsg);
            }
            else
            {
                throw new ONE_Exception(-1, "Server Error");
            }
        }

        public async Task<DateTime> GetServerTime(String Model, String Method, String Parameters)
        {
            int ErrCode = 0;
            String ErrMsg = "";
            HttpResponseMessage response = new HttpResponseMessage();

            response = await Client.GetAsync(GetUri(Model, Method, Parameters)).ConfigureAwait(false);

            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadAsAsync<DateTime>().ConfigureAwait(false);
            }
            else if (response.StatusCode == System.Net.HttpStatusCode.InternalServerError)
            {
                ParseErr(response.Content.ReadAsStringAsync().Result, out ErrCode, out ErrMsg);
                throw new ONE_Exception(ErrCode, ErrMsg);
            }
            else
            {
                throw new ONE_Exception(-1, "Server Error");
            }
        }

        public async Task<JArray> GetList(String Model, String Method, String Parameters)
        {
            int ErrCode = 0;
            String ErrMsg = "";
            HttpResponseMessage response = new HttpResponseMessage();

            response = await Client.GetAsync(GetUri(Model, Method, Parameters)).ConfigureAwait(false);

            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadAsAsync<JArray>().ConfigureAwait(false);
            }
            else if (response.StatusCode == System.Net.HttpStatusCode.InternalServerError)
            {
                ParseErr(response.Content.ReadAsStringAsync().Result, out ErrCode, out ErrMsg);
                throw new ONE_Exception(ErrCode, ErrMsg);
            }
            else
            {
                Log.WriteError($"{Method} * {response.StatusCode} {GetUri(Model, Method, Parameters)}");
                return new JArray();
            }

        }

        public async Task<JObject> GetObj(String Model, String Method, String Parameters)
        {
            int ErrCode = 0;
            String ErrMsg = "";
            HttpResponseMessage response = new HttpResponseMessage();

            response = await Client.GetAsync(GetUri(Model, Method, Parameters)).ConfigureAwait(false);

            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadAsAsync<JObject>().ConfigureAwait(false);
            }
            else if (response.StatusCode == System.Net.HttpStatusCode.InternalServerError)
            {
                ParseErr(response.Content.ReadAsStringAsync().Result, out ErrCode, out ErrMsg);
                throw new ONE_Exception(ErrCode, ErrMsg);
            }
            else
            {
                return null;
            }
        }

        public async Task<JObject> GetObj(String Model, String Method, Object Item)
        {
            int ErrCode = 0; String ErrMsg = "";
            HttpResponseMessage response = new HttpResponseMessage();
            //RDD
            //MediaTypeFormatter jsonFormatter = new JsonMediaTypeFormatter();
            //HttpContent content = new ObjectContent<Object>(Item, jsonFormatter);

            //response = await Client.PostAsync(GetUri(Model, Method, ""), content).ConfigureAwait(false);
            response = await Client.PostAsync(GetUri(Model, Method, ""), CreateContentFromObj(Item)).ConfigureAwait(false);

            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadAsAsync<JObject>().ConfigureAwait(false);
            }
            else if (response.StatusCode == System.Net.HttpStatusCode.InternalServerError)
            {
                ParseErr(response.Content.ReadAsStringAsync().Result, out ErrCode, out ErrMsg);
                throw new ONE_Exception(ErrCode, ErrMsg);
            }
            else
            {
                return null;
            }
        }

        public async Task<JArray> GetList(String Model, String Method, Object Item)
        {
            int ErrCode = 0; String ErrMsg = "";
            HttpResponseMessage response = new HttpResponseMessage();
            //RDD
            //MediaTypeFormatter jsonFormatter = new JsonMediaTypeFormatter();
            //HttpContent content = new ObjectContent<Object>(Item, jsonFormatter);

            //response = await Client.PostAsync(GetUri(Model, Method, ""), content).ConfigureAwait(false);
            response = await Client.PostAsync(GetUri(Model, Method, ""), CreateContentFromObj(Item)).ConfigureAwait(false);

            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadAsAsync<JArray>().ConfigureAwait(false);
            }
            else if (response.StatusCode == System.Net.HttpStatusCode.InternalServerError)
            {
                ParseErr(response.Content.ReadAsStringAsync().Result, out ErrCode, out ErrMsg);
                throw new ONE_Exception(ErrCode, ErrMsg);
            }
            else
            {
                return new JArray();
            }
        }

        public async Task<String> GetString(String Model, String Method, String Parameters)
        {
            int ErrCode = 0;
            String ErrMsg = "";
            HttpResponseMessage response = new HttpResponseMessage();

            response = await Client.GetAsync(GetUri(Model, Method, Parameters)).ConfigureAwait(false);

            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadAsAsync<String>().ConfigureAwait(false);
            }
            else if (response.StatusCode == System.Net.HttpStatusCode.InternalServerError)
            {
                ParseErr(response.Content.ReadAsStringAsync().Result, out ErrCode, out ErrMsg);
                throw new ONE_Exception(ErrCode, ErrMsg);
            }
            else
            {
                return null;
            }
        }

        public async Task<String> GetString(String Model, String Method, Object Parameters)
        {
            int ErrCode = 0;
            String ErrMsg = "";
            HttpResponseMessage response = new HttpResponseMessage();
            //RDD
            //MediaTypeFormatter jsonFormatter = new JsonMediaTypeFormatter();
            //HttpContent content = new ObjectContent<Object>(Parameters, jsonFormatter);

            //response = await Client.PostAsync(GetUri(Model, Method, ""), content).ConfigureAwait(false);
            response = await Client.PostAsync(GetUri(Model, Method, ""), CreateContentFromObj(Parameters)).ConfigureAwait(false);

            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadAsAsync<String>().ConfigureAwait(false);
            }
            else if (response.StatusCode == System.Net.HttpStatusCode.InternalServerError)
            {
                ParseErr(response.Content.ReadAsStringAsync().Result, out ErrCode, out ErrMsg);
                throw new ONE_Exception(ErrCode, ErrMsg);
            }
            else
            {
                return null;
            }
        }

        public async Task<Int32> GetInt(String Model, String Method, String Parameters)
        {
            int ErrCode = 0;
            String ErrMsg = "";
            HttpResponseMessage response = new HttpResponseMessage();

            response = await Client.GetAsync(GetUri(Model, Method, Parameters)).ConfigureAwait(false);

            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadAsAsync<Int32>().ConfigureAwait(false);
            }
            else if (response.StatusCode == System.Net.HttpStatusCode.InternalServerError)
            {
                ParseErr(response.Content.ReadAsStringAsync().Result, out ErrCode, out ErrMsg);
                throw new ONE_Exception(ErrCode, ErrMsg);
            }
            else
            {
                return -1;
            }

        }

        public async Task<Int32> GetInt(String Model, String Method, Object Item)
        {
            int ErrCode = 0; String ErrMsg = "";
            HttpResponseMessage response = new HttpResponseMessage();
            //RDD
            //MediaTypeFormatter jsonFormatter = new JsonMediaTypeFormatter();
            //HttpContent content = new ObjectContent<Object>(Item, jsonFormatter);

            //response = await Client.PostAsync(GetUri(Model, Method, ""), content).ConfigureAwait(false);
            response = await Client.PostAsync(GetUri(Model, Method, ""), CreateContentFromObj(Item)).ConfigureAwait(false);

            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadAsAsync<Int32>().ConfigureAwait(false);
            }
            else if (response.StatusCode == System.Net.HttpStatusCode.InternalServerError)
            {
                ParseErr(response.Content.ReadAsStringAsync().Result, out ErrCode, out ErrMsg);
                throw new ONE_Exception(ErrCode, ErrMsg);
            }
            else
            {
                return -1;
            }
        }

        
    }
}
