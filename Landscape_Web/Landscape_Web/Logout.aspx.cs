using Landscape.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Landscape.Web
{   // aggiunta pagina logout per fare logout indipendente da main master
    // DA INSERIRE SE L'APPLICATIVO FUNZIONA  ANCHE SOTTO IDENTITY INSTALLATO SU MACCHINA CON IP DIVERSO
    // AL MOMENTO FUNZIONA SOLO CON 2 CLIENT MASSIMO PER VARI BLOCCHI INTRODOTTI DA I BROWSER MODERNI
    public partial class Logout : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Response.SuppressFormsAuthenticationRedirect = true;

            if (Session != null && Session["VARS"] != null)
            {
                SessionVariables vars = (SessionVariables)Session["VARS"];
                Glb.RemoveClient(vars.ClientID);
                Log.WriteInfo("Login.Page_Load CLIENT " + vars.ClientID + " REMOVED BY REQUEST");
            }



            var authTypeNames = new List<string>();
            authTypeNames.Add("Cookies");
            authTypeNames.Add("Application");
            authTypeNames.Add("Bearer");
            authTypeNames.Add("OpenIdConnect");

            // Send a sign-out request. 
            var owin = Context.GetOwinContext();



            String RefUrl = null;
            String queryString = Request.Url.ToString();
            

            if (queryString.Contains("ref="))
                RefUrl = queryString.Split(new string[] { "ref=" }, StringSplitOptions.None)[1];
            if (RefUrl != null)
            {
                //se esiste nella quesry un url da puntare e sei authenticato lo mette come redirect uri 
                
                if (Request.IsAuthenticated)
                {
                    owin.Authentication.SignOut(new Microsoft.Owin.Security.AuthenticationProperties { RedirectUri = RefUrl }, authTypeNames.ToArray());
                    Request.Cookies.Clear();
                }
                else
                {
                //se non sei autheticato va direttamente sul url da cercare
                    Response.Redirect(RefUrl);
                    Response.End();
                }
            }
            else
            {
                
                owin.Authentication.SignOut(authTypeNames.ToArray());
                Request.Cookies.Clear();
            }
        }
    }
}