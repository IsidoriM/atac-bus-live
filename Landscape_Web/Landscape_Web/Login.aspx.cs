using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Threading;
using System.Net.Http;
using System.Threading.Tasks;
using Newtonsoft.Json;
using System.Text.RegularExpressions;

using Landscape.Client;
using Landscape.DB.DML;

using System.IO;
using System.Data.SqlTypes;
using Org.BouncyCastle.Asn1.Ocsp;

namespace Landscape.Web
{
    public partial class Login : System.Web.UI.Page
    {
        public bool AppRecycled = false;
        LangFile lbl;

        protected void Page_Load(object sender, EventArgs e)
        {
          

           String logout = Request.QueryString["logout"];
            Dictionary<String, LangFile> langFiles = (Dictionary<String, LangFile>)Application["LangFiles"];
            lbl = langFiles[Page.AppRelativeVirtualPath.Replace("~/", "")];

            if (!(bool)Application["EnableIdentityServer"])
            {
                if (logout == "1" && Session != null && Session["VARS"] != null)
                {
                    SessionVariables vars = (SessionVariables)Session["VARS"];
                    Glb.RemoveClient(vars.ClientID);
                    Log.WriteInfo("Login.Page_Load CLIENT " + vars.ClientID + " REMOVED BY REQUEST");
                }
                else
                {
                    AppRecycled = DateTime.Now.Subtract((DateTime)Application["AppStartDate"]).TotalSeconds < 30;
                }
            }
            else {
                if (logout == "1")
                {
                    Response.SuppressFormsAuthenticationRedirect = true;
                    if (Request.IsAuthenticated)
                    {

                        if (Session != null && Session["VARS"] != null)
                        {
                            SessionVariables vars = (SessionVariables)Session["VARS"];
                            Glb.RemoveClient(vars.ClientID);
                            Log.WriteInfo("Login.Page_Load CLIENT " + vars.ClientID + " REMOVED BY REQUEST");
                        }


                    }
                    var authTypeNames = new List<string>();
                    authTypeNames.Add("Cookies");
                    authTypeNames.Add("Application");
                    authTypeNames.Add("Bearer");
                    authTypeNames.Add("OpenIdConnect");

                    // Send a sign-out request. 
                    var owin = HttpContext.Current.GetOwinContext();

                    owin.Authentication.SignOut(authTypeNames.ToArray());

                    Request.Cookies.Clear();
                }
                else
                {
                    AppRecycled = DateTime.Now.Subtract((DateTime)Application["AppStartDate"]).TotalSeconds < 30;
                }
                String RefUrl = null;
                String queryString = Request.Url.ToString();
                if (queryString.Contains("ref="))
                    RefUrl = queryString.Split(new string[] { "ref=" }, StringSplitOptions.None)[1];
                if (RefUrl != null)
                    Response.Redirect(RefUrl, false);
                else
                    Response.Redirect("./", false);
            }
            
            SetFocus(username);
            //FG
            //Response.Redirect("./", false);
        }

        void ShowInfo(String Text)
        {
            if (Text == "")
            {
                ImgAlert1.Visible = false;
                ImgAlert2.Visible = false;
                LblInfo.Text = "";
            }
            else
            {
                ImgAlert1.Visible = true;
                ImgAlert2.Visible = true;
                LblInfo.Text = Text;
            }
        }

        String GetIcons(String ClientID)
        {
            try
            {
                return  JsonConvert.SerializeObject(
                            Glb.Api(ClientID).
                            GetList("Icon", "IconGet", "0/1/0/0/NULL").Result.
                            ToObject<List<Icon>>().ToDictionary(s => s.IconID)
                        );
            }
            catch
            {
                return null;
            }
        }

        protected void BtnConfirm_Click(object sender, EventArgs e)
        {
            try
            {

                int SiteID = -1;
                String queryString = Request.Url.ToString();
                String RefUrl = null;

                if (queryString.Contains("ref="))
                    RefUrl = queryString.Split(new string[] { "ref=" }, StringSplitOptions.None)[1];

                String RefID = "";

                if(RefUrl!=null)
                    RefID = Regex.Match(Request.QueryString["ref"], @"id=(?<id>\d+)").Groups["id"].Value;

                ShowInfo("");

                if (username.Text == "")
                {
                    ShowInfo(lbl.Text("MSG", "ENTER_USERNAME"));
                    return;
                }

                if (password.Text == "")
                {
                    ShowInfo(lbl.Text("MSG", "ENTER_PASSWORD"));
                    return;
                }

                String ClientID = Glb.Login(new Uri(Properties.Settings.Default.ServerUrl),
                                            username.Text.Trim(),
                                            password.Text.Trim(),
                                            Session);



                if (ClientID!="")
                {
                    if (RefUrl!= null && RefUrl.Contains("ViewLocation.aspx"))
                        SiteID =    Glb.Api(ClientID).GetList("Location", "LocationGet", RefID + "/0/0/0/0/0/NULL").
                                    Result.ToObject<List<Location>>()[0].LocationSiteID;

                    var security = Glb.Api(ClientID).GetUserInfoSecurity().Result;

                    if(security == null || security.Count == 0)
                    {
                        ShowInfo("permessi mancanti");
                        return;    
                    }

                    var ipAddress = Request.UserHostAddress;
                    Client.UserInfoViewModel UserInfo = Glb.Api(ClientID).GetUserInfo().Result; 


                    SessionVariables Vars =
                        new SessionVariables(   UserInfo.UserID,
                                                username.Text.Trim(),
                                                UserInfo.UserGivenName,
                                                UserInfo.UserSurname,
                                                UserInfo.RoleID,
                                                UserInfo.RoleName,
                                                SiteID,
                                                new SiteInfo(),
                                                ClientID,
                                                UserInfo.CommandsEnabled,
                                                UserInfo.MaskPrivacy,
                                                UserInfo.PwdChangeRequired,
                                                -1,
                                                UserInfo.Tenants,
                                                UserInfo.VrReception,
                                                ipAddress,
                                                security);
                      

                    Session["VARS"] = Vars;
                    Session["LogonStartTime"] = DateTime.Now;
                    //Session["ICONS"] = GetIcons(ClientID);

                    if (RefUrl != null)
                        Response.Redirect(RefUrl, false);
                    else
                        Response.Redirect("./", false);
                }
                else
                {
                    ShowInfo(lbl.Text("MSG", "ACCESS_DENIED"));
                }
            }
            catch (Exception ex)
            {
                if (ex.InnerException != null && ex.InnerException.HResult == -2146233088)
                    ShowInfo(lbl.Text("MSG", "SERVER_OFFLINE"));
               // else
               //     ShowInfo(ex.InnerException.Message);
            }
        }
    }
}

