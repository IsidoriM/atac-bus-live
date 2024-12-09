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
    public partial class AccessControlZone : System.Web.UI.Page
    {
        LangFile lbl;
        void GetData(Dictionary<string, List<string>> NameValue, string[] Param)
        {
            try
            {
                if (Session != null && Session["VARS"] != null)
                {
                    SessionVariables vars = (SessionVariables)Session["VARS"];


                    var result = Glb.Api(vars.ClientID).
                         GetList("AcsGateGroup", "AcsGateGroupGet", Param[0] + "/" + Param[1] + "/0/" + Param[2]  + "/0/0").
                         Result.ToObject<List<AcsGateGroup>>();
                    foreach (var item in result)
                    {
                        NameValue[lbl.Text("TBL", "ID")].Add(item.AcsGateGroupID.ToString());
                        NameValue[lbl.Text("TBL", "NAME")].Add(item.AcsGateGroupName);
                        NameValue[lbl.Text("TBL", "LOCATION")].Add(item.AcsGateGroupLocationName);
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
            if (
                Request.QueryString["format"] == null ||
                Session["VARS"] == null)
                return;
            var format = Request.QueryString["format"];

            Dictionary<String, LangFile> langFiles = (Dictionary<String, LangFile>)Application["LangFiles"];
            lbl = langFiles[Page.AppRelativeVirtualPath.Replace("~/", "")];
            var paramers = new JavaScriptSerializer().Deserialize<Dictionary<string, string>>(Request.QueryString["par"]);
            Dictionary<string, List<string>> nameValues = new Dictionary<string, List<string>>();
            nameValues.Add(lbl.Text("TBL", "ID"), new List<string>());
            nameValues.Add(lbl.Text("TBL", "NAME"), new List<string>());


            nameValues.Add(lbl.Text("TBL", "LOCATION"), new List<string>());

            //  var Items = GetData();
            List<string> paramvalue = ExportClass.GetParamList(paramers);
            GetData(nameValues, paramvalue.ToArray());

            switch (format)
            {
                case "pdf":
                    var doc = ExportClass.ExportPDF(lbl.Text("TBL", "TITLE"), paramers, lbl, nameValues, Page.Server.MapPath("img/landscapeLogoFull.png"));
                    Pdf.Download(this, doc, lbl.Text("TBL", "TITLE"));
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