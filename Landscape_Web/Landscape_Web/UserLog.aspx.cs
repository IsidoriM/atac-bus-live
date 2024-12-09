using System;
using System.Web.UI;
using System.Globalization;
using System.Collections.Generic;
using System.Web.Script.Serialization;

using MigraDoc.DocumentObjectModel;
using MigraDoc.DocumentObjectModel.Tables;

using Landscape.DB.DML;
using System.Text;
using NPOI.HSSF.UserModel;
using System.IO;

namespace Landscape.Web
{
    public partial class UserLogPage : System.Web.UI.Page
    {
        LangFile lbl;

        List<UserLog> GetData(UserLogGetParam Params, String ClientID)
        {
            try
            {
                return Glb.Api(ClientID).
                        GetList("UserLog", "UserLogGet", Params).
                        Result.ToObject<List<UserLog>>();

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
            public String AttribName { get; set; }
            public String UserName { get; set; }
        }

        String GetDetails(UserLogGetParam Params, SelectedNames Names, int Count)
        {
            String Details = String.Format("\n{0}", lbl.Text("PDF", "PARAMS"));

            if (Params.DateFrom != null)
                Details += String.Format("\n{0}: ", lbl.Text("FILTER", "DATE_START")) + ((DateTime)Params.DateFrom).ToString(consts.DateFormat);
            if (Params.DateTo != null)
                Details += String.Format("\n{0}: ", lbl.Text("FILTER", "DATE_END")) + ((DateTime)Params.DateTo).ToString(consts.DateFormat);

            Details +=  String.Format("\n{0}: ", lbl.Text("FILTER", "USER")) + (Params.LogUserID > 0 ? Names.UserName : consts.SelectAllText) +
                        String.Format("\n{0}: ", lbl.Text("FILTER", "SITE")) + (Params.SiteID > 0 ? Names.SiteName : consts.SelectAllText) +
                        String.Format("\n{0}: ", lbl.Text("FILTER", "LOCATION")) + (Params.LocationID > 0 ? Names.LocationName : consts.SelectAllText) +
                        String.Format("\n{0}: ", lbl.Text("FILTER", "DEVICE")) + (Params.DeviceID > 0 ? Names.DeviceName : consts.SelectAllText) +
                        String.Format("\n{0}: ", lbl.Text("FILTER", "ATTRIB")) + (Params.AttribID > 0 ? Names.AttribName : consts.SelectAllText) +
                        String.Format("\n{0}: ", lbl.Text("FILTER", "TICKET_ID")) + (Params.TicketID > 0 ? Params.TicketID.ToString() : consts.SelectAllText) +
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
            Table Table;
            Document Doc;
            List<UserLog> Items;
            UserLogGetParam Params;
            SessionVariables Vars = (SessionVariables)Session["VARS"];
            SelectedNames Names = new SelectedNames();

            Dictionary<String, LangFile> langFiles = (Dictionary<String, LangFile>)Application["LangFiles"];
            lbl = langFiles[Page.AppRelativeVirtualPath.Replace("~/", "")];

            Params = new JavaScriptSerializer().Deserialize<UserLogGetParam>(Request.QueryString["par"]);
            Params.PageNumber = 0;
            Params.PageSize = 0;
            Names = new JavaScriptSerializer().Deserialize<SelectedNames>(Request.QueryString["nms"]);
            var format = Request.QueryString["format"];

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
                    Table.Columns[1].Width = 100;
                    Table.Columns[2].Width = 100;
                    Table.Columns[3].Width = 100;
                    Table.Columns[4].Width = 100;
                    Table.Columns[5].Width = 300;

                    Row = Table.AddRow();
                    Row.HeadingFormat = true;
                    Row.Shading.Color = consts.OneMigraColor;
                    Row.Format.Font.Color = HeaderTextColor;

                    Row.Cells[0].AddParagraph(lbl.Text("PDF", "DATE")); 
                    Row.Cells[1].AddParagraph(lbl.Text("PDF", "DEVICE"));
                    Row.Cells[2].AddParagraph(lbl.Text("PDF", "USER"));
                    Row.Cells[3].AddParagraph(lbl.Text("PDF", "SITE"));
                    Row.Cells[4].AddParagraph(lbl.Text("PDF", "LOCATION"));
                    Row.Cells[5].AddParagraph(lbl.Text("PDF", "EVENT"));

                    foreach (UserLog item in Items)
                    {
                        Row = Table.AddRow();
                        Row.Cells[0].AddParagraph(item.UserLogDate.ToString(consts.DateTimeFormat, CultureInfo.InvariantCulture));
                        Row.Cells[1].AddParagraph(item.DeviceName);
                        Row.Cells[2].AddParagraph(item.UserName);
                        Row.Cells[3].AddParagraph(item.SiteName);
                        Row.Cells[4].AddParagraph(item.LocationName);
                        Row.Cells[5].AddParagraph(item.UserLogName);
                    }

                    Doc.LastSection.Add(Table);

                    Pdf.Download(this, Doc, "UserLog");
                    break;
                case "csv":
                    int TotalCount = 0;
                    StringBuilder builder = new StringBuilder();
                    List<string> columnNames = new List<string>();
                    List<string> rows = new List<string>();

                    columnNames.Add(lbl.Text("PDF", "DATE"));
                    columnNames.Add(lbl.Text("PDF", "DEVICE"));
                    columnNames.Add(lbl.Text("PDF", "USER"));
                    columnNames.Add(lbl.Text("PDF", "SITE"));
                    columnNames.Add(lbl.Text("PDF", "LOCATION"));
                    columnNames.Add(lbl.Text("PDF", "EVENT"));

                    builder.Append(string.Join(";", columnNames.ToArray())).Append("\n");
                    foreach (UserLog item in Items)
                    {
                        List<string> currentRow = new List<string>();
                        currentRow.Add(item.UserLogDate.ToString(consts.DateTimeFormat, CultureInfo.InvariantCulture));
                        currentRow.Add(item.DeviceName);
                        currentRow.Add(item.UserName);
                        currentRow.Add(item.SiteName);
                        currentRow.Add(item.LocationName);
                        currentRow.Add(item.UserLogName);

                        rows.Add(string.Join(";", currentRow.ToArray()));
                    }

                    builder.Append(string.Join("\n", rows.ToArray()));

                    Response.Clear();
                    Response.ContentType = "text/csv";
                    Response.AddHeader("Content-Disposition", "attachment;filename=UserLog_" + DateTime.Now.ToString("dd/MM/yyyy_hh:mm:ss") + ".csv");
                    Response.Write(builder.ToString());
                    Response.End();
                    break;
                case "xls":
                    var wb = new HSSFWorkbook();
                    var sheet = wb.CreateSheet("UserLog");

                    var rowIndex = 0;
                    var row = sheet.CreateRow(rowIndex);
                    row.CreateCell(0).SetCellValue(lbl.Text("PDF", "DATE"));
                    row.CreateCell(1).SetCellValue(lbl.Text("PDF", "DEVICE"));
                    row.CreateCell(2).SetCellValue(lbl.Text("PDF", "USER"));
                    row.CreateCell(3).SetCellValue(lbl.Text("PDF", "SITE"));
                    row.CreateCell(4).SetCellValue(lbl.Text("PDF", "LOCATION"));
                    row.CreateCell(5).SetCellValue(lbl.Text("PDF", "EVENT"));

                    foreach (UserLog item in Items)
                    {
                        rowIndex++;
                        var dataRow = sheet.CreateRow(rowIndex);

                        dataRow.CreateCell(0).SetCellValue(item.UserLogDate.ToString(consts.DateTimeFormat, CultureInfo.InvariantCulture));
                        dataRow.CreateCell(1).SetCellValue(item.DeviceName);
                        dataRow.CreateCell(2).SetCellValue(item.UserName);
                        dataRow.CreateCell(3).SetCellValue(item.SiteName);
                        dataRow.CreateCell(4).SetCellValue(item.LocationName);
                        dataRow.CreateCell(5).SetCellValue(item.UserLogName);
                    }

                    MemoryStream ms = new MemoryStream();
                    wb.Write(ms);
                    byte[] contenuto = ms.ToArray();

                    Response.Clear();
                    Response.ContentType = "application/vnd.ms-excel";
                    Response.AddHeader("Content-Disposition", "attachment;filename=UserLog_" + DateTime.Now.ToString("dd/MM/yyyy_hh:mm:ss") + ".xls");
                    Response.BinaryWrite(contenuto);
                    Response.End();

                    break;
            }
        }
    }
}