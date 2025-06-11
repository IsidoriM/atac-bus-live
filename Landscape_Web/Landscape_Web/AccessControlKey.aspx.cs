using Landscape.DB.DML;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

using MigraDoc.DocumentObjectModel;
using MigraDoc.DocumentObjectModel.Tables;

using System.Text;
using NPOI.HSSF.UserModel;
using System.IO;
using System.Web.Script.Serialization;
using System.Globalization;
using MigraDoc.Rendering;
using Landscape.DB.DML.AcsBadgeFilter;

namespace Landscape.Web
{
    public partial class AccessControlKey : System.Web.UI.Page
    {
            LangFile lbl;
        public bool ImportEnable = false;

        void GetData( Dictionary<string,List<string>> NameValue,string[]Param)
        {
            try
            {
                
                if (Session != null && Session["VARS"] != null)
                {

                    SessionVariables vars = (SessionVariables)Session["VARS"];
                    int classid = 0;
                 
                    var result = Glb.Api(vars.ClientID).
                         GetList("AcsBadge", "AcsBadgeFilterGet", vars.TenantID + $"/{Param[0]}/{Param[1]}/{Param[2]}/{Param[3]}/0/{Param[4]}/{classid}/0/0").
                         Result.ToObject<List<AcsBadgeFilter>>();
                    foreach (var item in result)
                    {
                        NameValue[lbl.Text("TBL", "ID")].Add(item.AcsBadgeID.ToString());
                        NameValue[lbl.Text("TBL", "CODE")].Add(item.AcsBadgeCode);
                        NameValue[lbl.Text("TBL", "SN")].Add(item.AcsBadgeSN);
                        //   NameValue[lbl.Text("PDF", "TENANT")].Add(item.TenantIDs);
                        NameValue[lbl.Text("TBL", "ACTIVE")].Add(item.AcsUserBadgeActive.ToString());
                 //       NameValue[lbl.Text("PDF", "ASSIGNED")].Add(item.AcsBadgeClassificationID <= 0 ? "" : classifications.Where(x => x.AcsBadgeClassificationID == item.AcsBadgeClassificationID).
                  //                              FirstOrDefault().AcsBadgeClassificationName);
                    }
                    return;
                }
                else
                {
                    return;
                }

                /*
                 
                if (Session != null && Session["VARS"] != null)
                {
                    
                    SessionVariables vars = (SessionVariables)Session["VARS"];
                    int classid = 0;
                    var classifications = Glb.Api(vars.ClientID).
                         GetList("AcsBadgeClassification", "AcsBadgeClassificationGet", $"0/{Param[5]}/0/0").Result.ToObject<List<AcsBadgeClassification>>();
                    if (classifications.Count==1)
                    {
                        classid = classifications.First().AcsBadgeClassificationID;
                    }
                    var result = Glb.Api(vars.ClientID).
                         GetList("AcsBadge", "AcsBadgeGet", vars.TenantID + $"/{Param[0]}/{Param[1]}/{Param[2]}/{Param[3]}/0/{Param[4]}/{classid}/0/0").
                         Result.ToObject<List<AcsBadge>>();
                    foreach (var item in result)
                    {
                        NameValue[lbl.Text("PDF", "CODE")].Add(item.AcsBadgeCode);
                        NameValue[lbl.Text("PDF", "CODE2")].Add(item.AcsBadgeCode2);
                        NameValue[lbl.Text("PDF", "SN")].Add(item.AcsBadgeSN);
                        NameValue[lbl.Text("PDF", "TYPE")].Add(item.AcsBadgeTypeName);
                        NameValue[lbl.Text("PDF", "CLASS")].Add(item.AcsBadgeClassificationID<=0? "": classifications.Where(x=>x.AcsBadgeClassificationID==item.AcsBadgeClassificationID).
                                                FirstOrDefault().AcsBadgeClassificationName);
                    }
                    return;
                }
                else
                {
                    return ;
                }
                 */

            }
            catch (Exception e)
            {
                return ;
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

            Dictionary<String, LangFile> langFiles = (Dictionary<String, LangFile>)Application["LangFiles"];
            lbl = langFiles[Page.AppRelativeVirtualPath.Replace("~/", "")];
            var paramers = new JavaScriptSerializer().Deserialize<Dictionary<string,string>>(Request.QueryString["par"]);
            Dictionary<string, List<string>> nameValues = new Dictionary<string, List<string>>();
            nameValues.Add(lbl.Text("TBL", "CODE"), new List<string>());
            nameValues.Add(lbl.Text("TBL", "SN"), new List<string>());
            nameValues.Add(lbl.Text("TBL", "ACTIVE"), new List<string>());

            //  var Items = GetData();
            List<string> paramvalue = ExportClass.GetParamList(paramers);
            GetData(nameValues, paramvalue.ToArray());
            
            switch (format)
            {
                case "pdf":
                    var doc = ExportClass.ExportPDF(lbl.Text("PDF", "TITLE"), paramers, lbl, nameValues, Page.Server.MapPath("img/landscapeLogoFull.png"));
                    Pdf.Download(this, doc, "AccessControlKey");
                    break;
                case "csv":
                    ExportClass.ExportCSV(lbl.Text("PDF", "TITLE"),  nameValues,this );
                    break;
                case "xls":
                    ExportClass.ExportXLS(lbl.Text("PDF", "TITLE"), nameValues, this);
                    break;
            }
        }

    

    }
}

