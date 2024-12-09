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
using NPOI.SS.UserModel;
using System.IO;

namespace Landscape.Web
{
    public partial class Alarms : System.Web.UI.Page
    {
        LangFile lbl;

        List<StatusAlarm> GetData(StatusAlarmParam StatusParams, String ClientID)
        {
            try
            {
                return  Glb.Api(ClientID).
                        GetList("Status", "StatusAlarmGet", StatusParams).
                        Result.ToObject<List<StatusAlarm>>();
 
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
            public String DeviceTypeName { get; set; }
            public String DeviceModelName { get; set; }
            public String DeviceName { get; set; }
            public String AttribName { get; set; }
            public String StatePriorityName { get; set; }
            public String MultiAttribStateName { get; set; }
            public String AlarmStateName { get; set; }
        }

        String GetDetails(StatusAlarmParam Params, SelectedNames Names, int Count)
        {
            String Details = String.Format("\n{0}", lbl.Text("PDF", "PARAMS"));

            Details +=  String.Format("\n{0}: ", lbl.Text("FILTER", "SITE")) + (Params.SiteID > 0 ? Names.SiteName : consts.SelectAllText) +
                        String.Format("\n{0}: ", lbl.Text("FILTER", "LOCATION")) + (Params.LocationID > 0 ? Names.LocationName : consts.SelectAllText) +
                        String.Format("\n{0}: ", lbl.Text("FILTER", "DEV_TYPE")) + (Params.DeviceTypeID > 0 ? Names.DeviceTypeName : consts.SelectAllText) +
                        String.Format("\n{0}: ", lbl.Text("FILTER", "DEV_MODEL")) + (Params.DeviceModelID > 0 ? Names.DeviceModelName : consts.SelectAllText) +
                        String.Format("\n{0}: ", lbl.Text("FILTER", "DEVICE")) + (Params.DeviceID > 0 ? Names.DeviceName : consts.SelectAllText) +
                        String.Format("\n{0}: ", lbl.Text("FILTER", "ATTRIB")) + (Params.AttribID > 0 ? Names.AttribName : consts.SelectAllText) +
                        String.Format("\n{0}: ", lbl.Text("FILTER", "PRIORITY")) + (Params.MaxPriorityID > 0 ? Names.StatePriorityName : consts.SelectAllText) +
                        String.Format("\n{0}: ", lbl.Text("FILTER", "ALARM")) + (Params.MultiAttribStateID > 0 ? Names.MultiAttribStateName : consts.SelectAllText) +
                        String.Format("\n\n{0}: ", lbl.Text("PDF", "COUNT")) + Count;

            return Details;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Request.QueryString["par"] == null ||
                Request.QueryString["nms"] == null ||
                Request.QueryString["format"] == null ||
                Session["VARS"] == null)
                return;

            Row Row;
            MigraDoc.DocumentObjectModel.Tables.Table Table;
            Document Doc;
            List<StatusAlarm> Items;
            StatusAlarmParam Params;
            SessionVariables Vars = (SessionVariables)Session["VARS"];
            SelectedNames Names = new SelectedNames();

            Dictionary<String, LangFile> langFiles = (Dictionary<String, LangFile>)Application["LangFiles"];
            lbl = langFiles[Page.AppRelativeVirtualPath.Replace("~/", "")];

            Params = new JavaScriptSerializer().Deserialize<StatusAlarmParam>(Request.QueryString["par"]);
            Names = new JavaScriptSerializer().Deserialize<SelectedNames>(Request.QueryString["nms"]);
            var format = Request.QueryString["format"];

            Items = GetData(Params, Vars.ClientID);
            switch (format) {
                case "pdf":
                    Doc = Pdf.ReportTemplate(this, lbl.Text("PDF", "TITLE"), GetDetails(Params, Names, Items.Count));
             
                    Table = new MigraDoc.DocumentObjectModel.Tables.Table();
                    Table.Borders.Width = 0;
                    Table.LeftPadding = 2;
                    Table.RightPadding = 2;
                    Table.TopPadding = 2;
                    Table.BottomPadding = 2;

                    MigraDoc.DocumentObjectModel.Color HeaderTextColor = new MigraDoc.DocumentObjectModel.Color(255, 255, 255);
            
                    for (int i = 0; i < 7; i++)
                        Table.AddColumn().Format.Alignment = ParagraphAlignment.Center;

                    Table.Columns[0].Width = 100;
                    Table.Columns[1].Width = 150;
                    Table.Columns[2].Width = 100;
                    Table.Columns[3].Width = 100;
                    Table.Columns[4].Width = 150;
                    Table.Columns[5].Width = 100;
                    Table.Columns[6].Width = 100;

                    Row = Table.AddRow();
                    Row.HeadingFormat = true;
                    Row.Shading.Color = consts.OneMigraColor;
                    Row.Format.Font.Color = HeaderTextColor;

                    Row.Cells[0].AddParagraph(lbl.Text("PDF", "DATE"));
                    Row.Cells[1].AddParagraph(lbl.Text("PDF", "DEVICE"));
                    Row.Cells[2].AddParagraph(lbl.Text("PDF", "ALARM"));
                    Row.Cells[3].AddParagraph(lbl.Text("PDF", "STATE"));
                    Row.Cells[4].AddParagraph(lbl.Text("PDF", "DEVICE_TYPE"));
                    Row.Cells[5].AddParagraph(lbl.Text("PDF", "SITE"));
                    Row.Cells[6].AddParagraph(lbl.Text("PDF", "LOCATION"));
            
                    foreach (StatusAlarm item in Items)
                    {
                        Row = Table.AddRow();
                        Row.Shading.Color = Pdf.HexColorToMigraColor(item.TextBgColor);
                        Row.Format.Font.Color = Pdf.HexColorToMigraColor(item.TextColor);
                        Row.Cells[0].AddParagraph(((DateTime)item.StatusUpdate).ToString(consts.DateTimeFormat));
                        Row.Cells[1].AddParagraph(item.DeviceName);
                        Row.Cells[2].AddParagraph(item.MultiAttribStateName);
                        Row.Cells[3].AddParagraph(item.AlarmStateName);
                        Row.Cells[4].AddParagraph(item.DeviceTypeName);
                        Row.Cells[5].AddParagraph(item.SiteName);
                        Row.Cells[6].AddParagraph(item.LocationName);
                    }

                    Doc.LastSection.Add(Table);

                    Pdf.Download(this, Doc, "Alarms");
                    break;
                case "csv":
                    int TotalCount = 0;
                    StringBuilder builder = new StringBuilder();
                    List<string> columnNames = new List<string>();
                    List<string> rows = new List<string>();

                    columnNames.Add(lbl.Text("PDF", "DATE"));
                    columnNames.Add(lbl.Text("PDF", "DEVICE"));
                    columnNames.Add(lbl.Text("PDF", "ALARM"));
                    columnNames.Add(lbl.Text("PDF", "STATE"));
                    columnNames.Add(lbl.Text("PDF", "DEVICE_TYPE"));
                    columnNames.Add(lbl.Text("PDF", "SITE"));
                    columnNames.Add(lbl.Text("PDF", "LOCATION"));


                    builder.Append(string.Join(";", columnNames.ToArray())).Append("\n");
                    foreach (StatusAlarm item in Items)
                    {
                        List<string> currentRow = new List<string>();
                        currentRow.Add(((DateTime)item.StatusUpdate).ToString(consts.DateTimeFormat));
                        currentRow.Add(item.DeviceName);
                        currentRow.Add(item.MultiAttribStateName);
                        currentRow.Add(item.AlarmStateName);
                        currentRow.Add(item.DeviceTypeName);
                        currentRow.Add(item.SiteName);
                        currentRow.Add(item.LocationName);

                        rows.Add(string.Join(";", currentRow.ToArray()));
                    }

                    builder.Append(string.Join("\n", rows.ToArray()));

                    Response.Clear();
                    Response.ContentType = "text/csv";
                    Response.AddHeader("Content-Disposition", "attachment;filename=Alarms_" + DateTime.Now.ToString("dd/MM/yyyy_hh:mm:ss") + ".csv");
                    Response.Write(builder.ToString());
                    Response.End();
                    break;
                case "xls":
                    var wb = new HSSFWorkbook();
                    var sheet = wb.CreateSheet("Alarms");

                    var rowIndex = 0;
                    var row = sheet.CreateRow(rowIndex);
                    row.CreateCell(0).SetCellValue(lbl.Text("PDF", "DATE"));
                    row.CreateCell(1).SetCellValue(lbl.Text("PDF", "DEVICE"));
                    row.CreateCell(2).SetCellValue(lbl.Text("PDF", "ALARM"));
                    row.CreateCell(3).SetCellValue(lbl.Text("PDF", "STATE"));
                    row.CreateCell(4).SetCellValue(lbl.Text("PDF", "DEVICE_TYPE"));
                    row.CreateCell(5).SetCellValue(lbl.Text("PDF", "SITE"));
                    row.CreateCell(6).SetCellValue(lbl.Text("PDF", "LOCATION"));

                    foreach (StatusAlarm item in Items)
                    {
                        rowIndex++;
                        var dataRow = sheet.CreateRow(rowIndex);

                        dataRow.CreateCell(0).SetCellValue(((DateTime)item.StatusUpdate).ToString(consts.DateTimeFormat));
                        dataRow.CreateCell(1).SetCellValue(item.DeviceName);
                        dataRow.CreateCell(2).SetCellValue(item.MultiAttribStateName);
                        dataRow.CreateCell(3).SetCellValue(item.AlarmStateName);
                        dataRow.CreateCell(4).SetCellValue(item.DeviceTypeName);
                        dataRow.CreateCell(5).SetCellValue(item.SiteName);
                        dataRow.CreateCell(6).SetCellValue(item.LocationName);
                    }

                    MemoryStream ms = new MemoryStream();
                    wb.Write(ms);
                    byte[] contenuto = ms.ToArray();

                    Response.Clear();
                    Response.ContentType = "application/vnd.ms-excel";
                    Response.AddHeader("Content-Disposition", "attachment;filename=Alarms_" + DateTime.Now.ToString("dd/MM/yyyy_hh:mm:ss") + ".xls");
                    Response.BinaryWrite(contenuto);
                    Response.End();

                    break;
            }
        }
    }
}