using Landscape.DB.DML;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Landscape.Web
{
    public partial class AccessControlAssignment : System.Web.UI.Page
    {

        LangFile lbl;
        public bool ImportEnable = false;

        void GetData(Dictionary<string, List<string>> NameValue, string[] Param,List<Tenant> tenants)
        {
            try
            {

                if (Session != null && Session["VARS"] != null)
                {
                    SessionVariables vars = (SessionVariables)Session["VARS"];
                    var result = Glb.Api(vars.ClientID).
                         GetList("AcsUserBadge", "AcsUserBadgeAssignmentGet", "0/0/0/" + Param[0] + "/" + Param[1] + "/" + Param[2] + "/" + Param[3] + 
                         "/"+ Param[4] + "/NULL/"+Param[5] + "/" + Param[6]   + "/0/0 ")
                      .Result.ToObject<List<AcsUserBadgeAssignment>>();
                   
                    foreach (var item in result)
                    {
                       
                        NameValue[lbl.Text("TBL", "NAME")].Add(item.AcsUserName);
                        NameValue[lbl.Text("TBL", "LASTNAME")].Add(item.AcsUserLastName);
                        NameValue[lbl.Text("TBL", "FISCAL_CODE")].Add(item.AcsUserFiscalCode);
                        NameValue[lbl.Text("TBL", "TENANT_USER")].Add(tenants.First(x=>x.TenantID==item.AcsUserTenantID).TenantName);
                        NameValue[lbl.Text("TBL", "BADGE_CODE")].Add(item.AcsBadgeCode);
                        NameValue[lbl.Text("TBL", "BADGE_SN")].Add(item.AcsBadgeSN);
                        NameValue[lbl.Text("TBL", "TENANT_BADGE")].Add(tenants.First(x => x.TenantID == item.AcsBadgeTenantID).TenantName);

                    }
                    return;
                }
                else
                {
                    return;
                }

            }
            catch (Exception e)
            {
                return;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            ImportEnable = bool.Parse(Application["ImportEnable"].ToString());

            if (
                Request.QueryString["format"] == null ||
                Session["VARS"] == null)
                return;
            var format = Request.QueryString["format"];
            SessionVariables vars = (SessionVariables)Session["VARS"];
            Dictionary<String, LangFile> langFiles = (Dictionary<String, LangFile>)Application["LangFiles"];
            lbl = langFiles[Page.AppRelativeVirtualPath.Replace("~/", "")];
            var paramers = new JavaScriptSerializer().Deserialize<Dictionary<string, string>>(Request.QueryString["par"]);
            Dictionary<string, List<string>> nameValues = new Dictionary<string, List<string>>();
            nameValues.Add(lbl.Text("TBL", "LASTNAME"), new List<string>());
            nameValues.Add(lbl.Text("TBL", "NAME"), new List<string>());
            nameValues.Add(lbl.Text("TBL", "FISCAL_CODE"), new List<string>());
            nameValues.Add(lbl.Text("TBL", "TENANT_USER"), new List<string>());
            nameValues.Add(lbl.Text("TBL", "BADGE_SN"), new List<string>());
            nameValues.Add(lbl.Text("TBL", "BADGE_CODE"), new List<string>());
     
            nameValues.Add(lbl.Text("TBL", "TENANT_BADGE"), new List<string>());
            //  var Items = GetData();
            List<string> paramvalue = ExportClass.GetParamList(paramers);
            var tenants = Glb.Api(vars.ClientID).
                         GetList("Tenant", "TenantGet", "0/NULL/0/0")
                      .Result.ToObject<List<Tenant>>();
            GetData(nameValues, paramvalue.ToArray(),tenants);
            int idUserTenant = int.Parse(paramvalue[3]);
            paramers["TBL/TENANT_USER"] = idUserTenant != 0 ? tenants.First(x => x.TenantID == idUserTenant).TenantName : null;
            int idBadgeTenant = int.Parse(paramvalue[6]);
            paramers["TBL/TENANT_BADGE"] = idBadgeTenant != 0 ? tenants.First(x => x.TenantID == idBadgeTenant).TenantName : null;
            switch (format)
            {
                case "pdf":
                    var doc = ExportClass.ExportPDF(lbl.Text("TBL", "TITLE"), paramers, lbl, nameValues, Page.Server.MapPath("img/landscapeLogoFull.png"));
                    Pdf.Download(this, doc, "AccessControlKey");
                    break;
                case "csv":
                    ExportClass.ExportCSV(lbl.Text("TBL", "TITLE"), nameValues, this);
                    break;
                case "xls":
                    ExportClass.ExportXLS(lbl.Text("TBL", "TITLE"), nameValues, this);
                    break;
            }
        }



    }
}