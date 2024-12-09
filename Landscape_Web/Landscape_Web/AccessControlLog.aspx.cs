using System;
using System.Web;
using System.Web.UI;
using System.Collections.Generic;
using System.Web.Script.Serialization;

using MigraDoc.DocumentObjectModel;
using MigraDoc.DocumentObjectModel.Tables;
using MigraDoc.DocumentObjectModel.Shapes;

using Landscape.DB.DML;
using System.Text;
using NPOI.HSSF.UserModel;
using System.IO;

namespace Landscape.Web
{
    public partial class AccessControlLog : System.Web.UI.Page
    {
        LangFile lbl;

        List<AcsAccess> GetData(AcsAccessGetParam StatusParams, String ClientID)
        {
            try
            {
                StatusParams.PageNumber = 0;
                StatusParams.PageSize = 0;

                return  Glb.Api(ClientID).
                        GetList("AcsAccess", "AcsAccessGet", StatusParams).
                        Result.ToObject<List<AcsAccess>>();
 
            }
            catch (Exception e)
            {
                return null;
            }
        }

        class SelectedNames
        {
            public String SiteName { get; set; }
            public String LocationName { get; set; }
            public String DeviceName { get; set; }
            public String AcsBadgeSN { get; set; }
            public String AcsGateGroupName { get; set; }
            public String AcsCategoryName { get; set; }
            public String AcsEventName { get; set; }
            public String AcsUserFullName { get; set; }
        }

        String GetDetails(AcsAccessGetParam Params, SelectedNames Names, int Count)
        {
            String Details = String.Format("\n{0}", lbl.Text("PDF", "PARAMS"));

            if (Params.DateFrom != null)
                Details += String.Format("\n{0}: ", lbl.Text("FILTER", "DATE_START")) + ((DateTime)Params.DateFrom).ToString(consts.DateFormat);

            if (Params.DateTo != null)
                Details += String.Format("\n{0}: ", lbl.Text("FILTER", "DATE_END")) + ((DateTime)Params.DateTo).ToString(consts.DateFormat);

            Details +=  String.Format("\n{0}: ", lbl.Text("FILTER", "LOCATION")) + (Params.LocationID > 0 ? Names.LocationName : consts.SelectAllText) +
                        String.Format("\n{0}: ", lbl.Text("FILTER", "KEY")) + (Params.AcsBadgeID > 0 ? Names.AcsBadgeSN : consts.SelectAllText) +
                        String.Format("\n{0}: ", lbl.Text("FILTER", "CATEGORY")) + (Params.AcsCategoryID > 0 ? Names.AcsCategoryName : consts.SelectAllText) +
                        String.Format("\n{0}: ", lbl.Text("FILTER", "DEVICE")) + (Params.DeviceID > 0 ? Names.DeviceName : consts.SelectAllText) +
                        String.Format("\n{0}: ", lbl.Text("FILTER", "GROUP")) + (Params.AcsGateGroupID > 0 ? Names.AcsGateGroupName : consts.SelectAllText) +
                        String.Format("\n{0}: ", lbl.Text("FILTER", "USER")) + (Params.AcsUserID > 0 ? Names.AcsUserFullName : consts.SelectAllText) +
                        String.Format("\n{0}: ", lbl.Text("FILTER", "EVENT")) + (Params.AcsEventID > 0 ? Names.AcsEventName : consts.SelectAllText) +
                        String.Format("\n\n{0}: ", lbl.Text("PDF", "COUNT")) + Count;

            return Details;
        }

        string FormatEvent(string AcsEventName, string AcsAccessNotes)
        {
            return AcsAccessNotes != "" ? (AcsEventName + " (" + AcsAccessNotes + ")") : AcsEventName;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Request.QueryString["par"] == null ||
                Request.QueryString["nms"] == null ||
                Request.QueryString["format"] == null ||
                Session["VARS"] == null)
                return;

            Row Row;
            Table Table;
            Document Doc;
            List<AcsAccess> Items;
            AcsAccessGetParam Params;
            SessionVariables Vars = (SessionVariables)Session["VARS"];
            SelectedNames Names = new SelectedNames();
            var format = Request.QueryString["format"];

            Dictionary<String, LangFile> langFiles = (Dictionary<String, LangFile>)Application["LangFiles"];
            lbl = langFiles[Page.AppRelativeVirtualPath.Replace("~/", "")];

            Params = new JavaScriptSerializer().Deserialize<AcsAccessGetParam>(Request.QueryString["par"]);
            Names = new JavaScriptSerializer().Deserialize<SelectedNames>(Request.QueryString["nms"]);
            Items = GetData(Params, Vars.ClientID);
            switch (format)
            {
                case "pdf":
                    Doc = Pdf.ReportTemplate(this, lbl.Text("PDF", "TITLE"), GetDetails(Params, Names, Items.Count));

                    Table = new Table();
                    Table.Borders.Width = 0;
                    Table.LeftPadding = 2;
                    Table.RightPadding = 2;
                    Table.TopPadding = 2;
                    Table.BottomPadding = 2;

                    MigraDoc.DocumentObjectModel.Color HeaderTextColor = new MigraDoc.DocumentObjectModel.Color(255, 255, 255);

                    for (int i = 0; i < 6; i++)
                        Table.AddColumn().Format.Alignment = ParagraphAlignment.Center;

                    Table.Columns[0].Width = 100;
                    Table.Columns[1].Width = 250;
                    Table.Columns[2].Width = 100;
                    Table.Columns[3].Width = 100;
                    Table.Columns[4].Width = 150;
                    Table.Columns[5].Width = 100;

                    Row = Table.AddRow();
                    Row.HeadingFormat = true;
                    Row.Shading.Color = consts.OneMigraColor;
                    Row.Format.Font.Color = HeaderTextColor;

                    Row.Cells[0].AddParagraph(lbl.Text("TBL", "DATE"));
                    Row.Cells[1].AddParagraph(lbl.Text("TBL", "EVENT"));
                    Row.Cells[2].AddParagraph(lbl.Text("TBL", "LOCATION"));
                    Row.Cells[3].AddParagraph(lbl.Text("TBL", "DEVICE"));
                    Row.Cells[4].AddParagraph(lbl.Text("TBL", "USER"));
                    Row.Cells[5].AddParagraph(lbl.Text("TBL", "KEY"));

                    foreach (AcsAccess item in Items)
                    {
                        Row = Table.AddRow();
                        //Row.Shading.Color = Pdf.HexColorToMigraColor(item.TextBgColor);
                        //Row.Format.Font.Color = Pdf.HexColorToMigraColor(item.TextColor);
                        Row.Cells[0].AddParagraph(((DateTime)item.AcsAccessDate).ToString(consts.DateTimeFormat));
                        Row.Cells[1].AddParagraph(FormatEvent(item.AcsEventName, item.AcsAccessNotes));
                        Row.Cells[2].AddParagraph(item.LocationName);
                        Row.Cells[3].AddParagraph(item.DeviceName);
                        Row.Cells[4].AddParagraph(item.AcsUser);
                        Row.Cells[5].AddParagraph(item.AcsBadgeSN.Length > 0 ? (item.AcsBadgeTypeName + ' ' + item.AcsBadgeSN + " (" + item.AcsBadgeCode + ")") : ("(" + item.AcsBadgeCode + ")"));
                    }

                    Doc.LastSection.Add(Table);

                    Pdf.Download(this, Doc, "AcsEvents");
                    break;
                case "csv":
                    StringBuilder builder = new StringBuilder();
                    List<string> columnNames = new List<string>();
                    List<string> rows = new List<string>();

                    columnNames.Add(lbl.Text("TBL", "DATE"));
                    columnNames.Add(lbl.Text("TBL", "EVENT"));
                    columnNames.Add(lbl.Text("TBL", "LOCATION"));
                    columnNames.Add(lbl.Text("TBL", "DEVICE"));
                    columnNames.Add(lbl.Text("TBL", "USER"));
                    columnNames.Add(lbl.Text("TBL", "KEY"));

                    builder.Append(string.Join(";", columnNames.ToArray())).Append("\n");
                    foreach (AcsAccess item in Items)
                    {
                        List<string> currentRow = new List<string>();
                        currentRow.Add(((DateTime)item.AcsAccessDate).ToString(consts.DateTimeFormat));
                        currentRow.Add(FormatEvent(item.AcsEventName, item.AcsAccessNotes));

                        //AcsAccessNotes ? (AcsEventName + ' <span style=\'color:lightgray\'>(' + AcsAccessNotes + ')</span>' ) 

                        currentRow.Add(item.LocationName);
                        currentRow.Add(item.DeviceName);
                        currentRow.Add(item.AcsUser);
                        currentRow.Add(item.AcsBadgeSN.Length > 0 ? (item.AcsBadgeTypeName + ' ' + item.AcsBadgeSN + " (" + item.AcsBadgeCode + ")") : ("(" + item.AcsBadgeCode + ")"));

                        rows.Add(string.Join(";", currentRow.ToArray()));
                    }

                    builder.Append(string.Join("\n", rows.ToArray()));

                    Response.Clear();
                    Response.ContentType = "text/csv";
                    Response.AddHeader("Content-Disposition", "attachment;filename=AccessControlLog_" + DateTime.Now.ToString("dd/MM/yyyy_hh:mm:ss") + ".csv");
                    Response.Write(builder.ToString());
                    Response.End();

                    break;
                case "xls":
                    var wb = new HSSFWorkbook();
                    var sheet = wb.CreateSheet("AccessControlLog");

                    var rowIndex = 0;
                    var row = sheet.CreateRow(rowIndex);
                    row.CreateCell(0).SetCellValue(lbl.Text("TBL", "DATE"));
                    row.CreateCell(1).SetCellValue(lbl.Text("TBL", "EVENT"));
                    row.CreateCell(2).SetCellValue(lbl.Text("TBL", "LOCATION"));
                    row.CreateCell(3).SetCellValue(lbl.Text("TBL", "DEVICE"));
                    row.CreateCell(4).SetCellValue(lbl.Text("TBL", "USER"));
                    row.CreateCell(5).SetCellValue(lbl.Text("TBL", "KEY"));

                    foreach (AcsAccess item in Items)
                    {
                        rowIndex++;
                        var dataRow = sheet.CreateRow(rowIndex);

                        dataRow.CreateCell(0).SetCellValue(((DateTime)item.AcsAccessDate).ToString(consts.DateTimeFormat));
                        dataRow.CreateCell(1).SetCellValue(FormatEvent(item.AcsEventName, item.AcsAccessNotes));
                        dataRow.CreateCell(2).SetCellValue(item.LocationName);
                        dataRow.CreateCell(3).SetCellValue(item.DeviceName);
                        dataRow.CreateCell(4).SetCellValue(item.AcsUser);
                        dataRow.CreateCell(5).SetCellValue(item.AcsBadgeSN.Length > 0 ? (item.AcsBadgeTypeName + ' ' + item.AcsBadgeSN + " (" + item.AcsBadgeCode + ")") : ("(" + item.AcsBadgeCode + ")"));
                    }

                    MemoryStream ms = new MemoryStream();
                    wb.Write(ms);
                    byte[] contenuto = ms.ToArray();

                    Response.Clear();
                    Response.ContentType = "application/vnd.ms-excel";
                    Response.AddHeader("Content-Disposition", "attachment;filename=AccessControlLog_" + DateTime.Now.ToString("dd/MM/yyyy_hh:mm:ss") + ".xls");
                    Response.BinaryWrite(contenuto);
                    Response.End();

                    break;
            }
        }
    }
}