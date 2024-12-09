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
    public partial class AccessControlArea : System.Web.UI.Page
    {
        LangFile lbl;
        List<Location> locations;
        void GetData(Dictionary<string, List<string>> NameValue, string[] Param)
        {
            try
            {
                if (Session != null && Session["VARS"] != null)
                {
                    SessionVariables vars = (SessionVariables)Session["VARS"];

                    locations = Glb.Api(vars.ClientID).
                         GetList("Location", "LocationGet", $"0/0/0/0/0/0/NULL").Result.ToObject<List<Location>>();
                    var result = Glb.Api(vars.ClientID).
                         GetList("AcsArea", "AcsAreaGet", Param[0] + "/" + Param[1] + "/" + Param[2] + "/" + Param[3] + "/0/0").
                         Result.ToObject<List<AcsArea>>();
                    foreach (var item in result)
                    {
                        NameValue[lbl.Text("TBL", "ID")].Add(item.AcsAreaID.ToString());
                        NameValue[lbl.Text("TBL", "NAME")].Add(item.AcsAreaName);
                        NameValue[lbl.Text("TBL", "LOCATION")].Add(locations.FirstOrDefault(x => x.LocationID == item.AcsLocationID).LocationName);
                        NameValue[lbl.Text("TBL", "OUTSIDE")].Add(item.AcsAreaIsOutside ? lbl.Text("BOOL", "TRUE") : lbl.Text("BOOL", "FALSE"));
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
            nameValues.Add(lbl.Text("TBL", "OUTSIDE"), new List<string>());
            //  var Items = GetData();
            List<string> paramvalue = ExportClass.GetParamList(paramers);
            GetData(nameValues, paramvalue.ToArray());
            int locationid = int.Parse(paramers["TBL/LOCATION"]);
            paramers["TBL/LOCATION"] = locationid > 0 ? locations.FirstOrDefault(x => x.LocationID == locationid).LocationName : consts.SelectAllText;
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