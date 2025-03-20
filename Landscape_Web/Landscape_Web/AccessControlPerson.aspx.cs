using Landscape.DB.DML;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.WebControls;
using MigraDoc.DocumentObjectModel;
using MigraDoc.DocumentObjectModel.Tables;
namespace Landscape.Web
{
    public partial class AccessControlPerson : System.Web.UI.Page
    {
        public bool EnableTokenMobile = false;
        public bool ImportEnable = false;
        LangFile lbl;

        // TEST
        void GetDataPDF(Dictionary<string, List<string>> NameValue, string[] Param)
        {
            try
            {
                if (Session != null && Session["VARS"] != null)
                {
                    SessionVariables vars = (SessionVariables)Session["VARS"];
                    var companies = Glb.Api(vars.ClientID).
                        GetList("AcsCompany", "AcsCompanyGet", $"0/{Param[6]}/NULL/0/0").Result.ToObject<List<AcsCompany>>();
                   
                    var searchusercompanyId = 0;
                    if (companies.Count==1)
                    {
                        searchusercompanyId = companies[0].AcsCompanyID;
                    }
                    var roles = Glb.Api(vars.ClientID).
                        GetList("AcsRole", "AcsRoleGet", $"0/{Param[7]}/NULL/0/0").Result.ToObject<List<AcsRole>>();

                    var searchuserRoleId = 0;
                    if (companies.Count == 1)
                    {
                        searchuserRoleId = roles[0].AcsRoleID;
                    }

                    var result = Glb.Api(vars.ClientID).
                         GetList("AcsUser", "AcsUserGet", Param[0] + "/" + Param[1] + "/" + Param[2] + "/NULL/NULL/" + Param[3] + "/NULL/NULL/NULL/NULL/NULL/NULL/" + Param[4] + "/" + Param[5] + "/" + searchusercompanyId + "/" + searchuserRoleId + "/0/0").
                         Result.ToObject<List<AcsUser>>();
                    foreach (var item in result)
                    {
                        NameValue[lbl.Text("TBL", "ID")].Add(item.AcsUserID.ToString());
                        NameValue[lbl.Text("TBL", "NAME")].Add(item.AcsUserName);
                        NameValue[lbl.Text("TBL", "LASTNAME")].Add(item.AcsUserLastName);
                        NameValue[lbl.Text("TBL", "FISCAL_CODE")].Add(item.AcsUserFiscalCode);
                        
                        NameValue[lbl.Text("TBL", "ROLE")].Add(item.AcsUserRoleID <= 0 ? "" : roles.Where(x => x.AcsRoleID == item.AcsUserRoleID).
                                                FirstOrDefault().AcsRoleName);
                        NameValue[lbl.Text("TBL", "COMPANY")].Add(item.AcsUserCompanyID <= 0 ? "" : companies.Where(x => x.AcsCompanyID == item.AcsUserCompanyID).
                                                FirstOrDefault().AcsCompanyName);
                        NameValue[lbl.Text("TBL", "START_WORK_DATE")].Add(item.AcsUserStartWorkDate);
                        NameValue[lbl.Text("TBL", "END_WORK_DATE")].Add(item.AcsUserEndWorkDate);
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
        void GetData(Dictionary<string, List<string>> NameValue, string[] Param)
        {
            try
            {
                if (Session != null && Session["VARS"] != null)
                {
                    SessionVariables vars = (SessionVariables)Session["VARS"];
                    var companies = Glb.Api(vars.ClientID).
                        GetList("AcsCompany", "AcsCompanyGet", $"0/{Param[6]}/NULL/0/0").Result.ToObject<List<AcsCompany>>();

                    var searchusercompanyId = 0;
                    if (companies.Count == 1)
                    {
                        searchusercompanyId = companies[0].AcsCompanyID;
                    }
                    var roles = Glb.Api(vars.ClientID).
                        GetList("AcsRole", "AcsRoleGet", $"0/{Param[7]}/NULL/0/0").Result.ToObject<List<AcsRole>>();

                    var searchuserRoleId = 0;
                    if (companies.Count == 1)
                    {
                        searchuserRoleId = roles[0].AcsRoleID;
                    }

                    var result = Glb.Api(vars.ClientID).
                         GetList("AcsUser", "AcsUserGet", Param[0] + "/" + Param[1] + "/" + Param[2] + "/NULL/NULL/" + Param[3] + "/NULL/NULL/NULL/NULL/NULL/NULL/" + Param[4] + "/" + Param[5] + "/" + searchusercompanyId + "/" + searchuserRoleId + "/0/0").
                         Result.ToObject<List<AcsUser>>();
                    foreach (var item in result)
                    {
                        NameValue[lbl.Text("TBL", "ID")].Add(item.AcsUserID.ToString());
                        NameValue[lbl.Text("TBL", "NAME")].Add(item.AcsUserName);
                        NameValue[lbl.Text("TBL", "LASTNAME")].Add(item.AcsUserLastName);
                        NameValue[lbl.Text("TBL", "FISCAL_CODE")].Add(item.AcsUserFiscalCode);

                        NameValue[lbl.Text("TBL", "ROLE")].Add(item.AcsUserRoleID <= 0 ? "" : roles.Where(x => x.AcsRoleID == item.AcsUserRoleID).
                                                FirstOrDefault().AcsRoleName);
                        NameValue[lbl.Text("TBL", "COMPANY")].Add(item.AcsUserCompanyID <= 0 ? "" : companies.Where(x => x.AcsCompanyID == item.AcsUserCompanyID).
                                                FirstOrDefault().AcsCompanyName);
                        NameValue[lbl.Text("TBL", "START_WORK_DATE")].Add(item.AcsUserStartWorkDate);
                        NameValue[lbl.Text("TBL", "END_WORK_DATE")].Add(item.AcsUserEndWorkDate);
                        NameValue[lbl.Text("TBL", "BIRTH_DATE")].Add(item.AcsUserBirthDate);
                        NameValue[lbl.Text("TBL", "BIRTH_PLACE")].Add(item.AcsUserBirthPlace);
                        NameValue[lbl.Text("TBL", "PHONE")].Add(item.AcsUserPhone);
                        NameValue[lbl.Text("TBL", "EMAIL")].Add(item.AcsUserEmail);
                        NameValue[lbl.Text("TBL", "NOTE")].Add(item.AcsUserNote);
                        NameValue[lbl.Text("TBL", "USERCODE")].Add(item.AcsUserIdentCode);
                        NameValue[lbl.Text("TBL", "DOCUMENT_NUMBER")].Add(item.AcsUserDocumentNumber);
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
            EnableTokenMobile = bool.Parse(Application["EnableTokenMobile"].ToString());
            ImportEnable = bool.Parse(Application["ImportEnable"].ToString());
            if (
                Request.QueryString["format"] == null ||
                Request.QueryString["par"] == null ||
                Session["VARS"] == null)
                return;
            var format = Request.QueryString["format"];
            if (Request.QueryString["user"] == null)
            {
                Dictionary<String, LangFile> langFiles = (Dictionary<String, LangFile>)Application["LangFiles"];
                lbl = langFiles[Page.AppRelativeVirtualPath.Replace("~/", "")];
                var paramers = new JavaScriptSerializer().Deserialize<Dictionary<string, string>>(Request.QueryString["par"]);
                List<string> paramvalue = ExportClass.GetParamList(paramers);

                Dictionary<string, List<string>> nameValues = new Dictionary<string, List<string>>();
                nameValues.Add(lbl.Text("TBL", "ID"), new List<string>());
                nameValues.Add(lbl.Text("TBL", "LASTNAME"), new List<string>());
                nameValues.Add(lbl.Text("TBL", "NAME"), new List<string>());
                nameValues.Add(lbl.Text("TBL", "FISCAL_CODE"), new List<string>());
                nameValues.Add(lbl.Text("TBL", "COMPANY"), new List<string>());
                nameValues.Add(lbl.Text("TBL", "ROLE"), new List<string>());
                nameValues.Add(lbl.Text("TBL", "START_WORK_DATE"), new List<string>());
                nameValues.Add(lbl.Text("TBL", "END_WORK_DATE"), new List<string>());
                if(format != "pdf")
                {
                    nameValues.Add(lbl.Text("TBL", "BIRTH_DATE"), new List<string>());
                    nameValues.Add(lbl.Text("TBL", "BIRTH_PLACE"), new List<string>());
                    nameValues.Add(lbl.Text("TBL", "PHONE"), new List<string>());
                    nameValues.Add(lbl.Text("TBL", "EMAIL"), new List<string>());
                    nameValues.Add(lbl.Text("TBL", "NOTE"), new List<string>());
                    nameValues.Add(lbl.Text("TBL", "USERCODE"), new List<string>());
                    nameValues.Add(lbl.Text("TBL", "DOCUMENT_NUMBER"), new List<string>());
                    GetData(nameValues, paramvalue.ToArray());
                }
                else GetDataPDF(nameValues, paramvalue.ToArray());
                //  var Items = GetData();
              
                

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
            else
            {
                Dictionary<String, LangFile> langFiles = (Dictionary<String, LangFile>)Application["LangFiles"];
                lbl = langFiles[Page.AppRelativeVirtualPath.Replace("~/", "")];
                var userID = new JavaScriptSerializer().Deserialize<string>(Request.QueryString["user"]);
                var paramers = new JavaScriptSerializer().Deserialize<Dictionary<string, string>>(Request.QueryString["par"]);
                Dictionary<string, List<string>> nameValues = new Dictionary<string, List<string>>();
                nameValues.Add(lbl.Text("TBL", "BADGE_CODE"), new List<string>());
                nameValues.Add(lbl.Text("TBL", "BADGE_CODE_LF"), new List<string>());
                nameValues.Add(lbl.Text("TBL", "BADGE_SN"), new List<string>());
                nameValues.Add(lbl.Text("TBL", "BADGE_TYPE"), new List<string>());
                nameValues.Add(lbl.Text("TBL", "BADGE_DATE_START"), new List<string>());
                nameValues.Add(lbl.Text("TBL", "BADGE_DATE_END"), new List<string>());

                nameValues.Add(lbl.Text("TBL", "BADGE_ACTIVE"), new List<string>());

                //  var Items = GetData();
                List<string> paramvalue = ExportClass.GetParamList(paramers);
                
                GetDataUser(nameValues, userID);
                switch (format)
                {
                    case "pdf":
                        Row Row;
                        MigraDoc.DocumentObjectModel.Tables.Table Table;
                        Document Doc;

                        String Details = "\n";

                        foreach (var param in paramers)
                        {
                            string[] namelbl = param.Key.Split('/');
                            if (param.Value != null && param.Value.Contains("_INT_"))
                            {
                                string temp = param.Value.Trim("_INT_".ToCharArray());
                                Details += string.Format("\n{0}: {1} ", lbl.Text(namelbl[0], namelbl[1]), ((temp == "0") ? consts.SelectAllText : temp));
                            }
                            else if (!string.IsNullOrEmpty(param.Value) && param.Value.Contains("_DATE_"))
                            {
                                string temp = DateTime.ParseExact(param.Value.Trim("_DATE_".ToCharArray()), "MMddyyyyHHmmss", null).ToString("dd/MM/yyyy");
                                Details += string.Format("\n{0}: {1} ", lbl.Text(namelbl[0], namelbl[1]), (temp));
                            }

                            else
                                Details += string.Format("\n{0}: {1} ", lbl.Text(namelbl[0], namelbl[1]), ((string.IsNullOrEmpty(param.Value)) ? "" : param.Value));
                        }
                        Doc = Pdf.ReportTemplateStandard(Server.MapPath("img/landscapeLogoFull.png"), lbl.Text("TBL", "TITLE"), Details);
                        //return Doc;

                        Table = new MigraDoc.DocumentObjectModel.Tables.Table();
                        Table.Borders.Width = 0;
                        Table.LeftPadding = 2;
                        Table.RightPadding = 2;
                        Table.TopPadding = 2;
                        Table.BottomPadding = 2;

                        MigraDoc.DocumentObjectModel.Color HeaderTextColor = new MigraDoc.DocumentObjectModel.Color(255, 255, 255);

                        for (int i = 0; i < nameValues.Count; i++)
                        {
                            Table.AddColumn().Format.Alignment = ParagraphAlignment.Center;
                            //Table.Columns[i].Width = 800 / Items.Count;
                        }
                        for (int i = 0; i < nameValues.Count; i++)
                        {
                            Table.Columns[i].Width = (800 / nameValues.Count);
                        }
                        Row = Table.AddRow();
                        Row.HeadingFormat = true;
                        Row.Shading.Color = consts.OneMigraColor;
                        Row.Format.Font.Color = HeaderTextColor;
                        var names = nameValues.Keys.ToArray();

                        for (int i = 0; i < nameValues.Count; i++)
                        {
                            Row.Cells[i].AddParagraph(names[i]);
                        }
                        try
                        {
                            for (int i = 0; i < nameValues.First().Value.Count; i++)
                            {
                                Row = Table.AddRow();
                                int j = 0;
                                foreach (var item in nameValues)
                                {

                                    Row.Cells[j].AddParagraph(item.Value[i] == null ? "" : item.Value[i]);
                                    j++;
                                }
                            }
                        }
                        catch (Exception ex)
                        {

                        }
                        Doc.LastSection.Add(Table);
                        
                        Pdf.Download(this, Doc, lbl.Text("TBL", "TITLE"));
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
        private void GetDataUser(Dictionary<string, List<string>> NameValue, string Param)
        {
            try {
                if (Session != null && Session["VARS"] != null)
                {
                    SessionVariables vars = (SessionVariables)Session["VARS"];
                    var result = Glb.Api(vars.ClientID).
                            GetList("AcsUserBadge", "AcsUserBadgeGet", "0/" + Param + "/0/NULL/NULL/NULL/NULL/0/0").
                            Result.ToObject<List<AcsUserBadge>>();
                    foreach (var item in result)
                    {
                        var badge = Glb.Api(vars.ClientID).
                           GetList("AcsBadge", "AcsBadgeGet", $"0/{item.AcsBadgeID}/NULL/NULL/NULL/0/NULL/0/0/0").
                           Result.ToObject<List<AcsBadge>>();
                        if (badge != null && badge.Count >= 1)
                        {
                            NameValue[lbl.Text("TBL", "BADGE_CODE")].Add(badge[0].AcsBadgeCode);
                            NameValue[lbl.Text("TBL", "BADGE_CODE_LF")].Add(badge[0].AcsBadgeCode2);
                            NameValue[lbl.Text("TBL", "BADGE_SN")].Add(badge[0].AcsBadgeSN);
                            NameValue[lbl.Text("TBL", "BADGE_TYPE")].Add(badge[0].AcsBadgeTypeName);
                            NameValue[lbl.Text("TBL", "BADGE_DATE_START")].Add(item.AcsUserBadgeDateStart);
                            NameValue[lbl.Text("TBL", "BADGE_DATE_END")].Add(item.AcsUserBadgeDateEnd);
                            NameValue[lbl.Text("TBL", "BADGE_ACTIVE")].Add(item.AcsUserBadgeActive ? "SI" : "NO");
                        }
                    }

                }

            }
            catch
            {

            }

        }
    }
}