using System;
using System.Linq;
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
    public partial class Stats : System.Web.UI.Page
    {
        LangFile lbl;

        List<StatusHistoryStat> GetData(StatusHistoryStatParam StatusParams, String ClientID, ref int TotalCount, ref String LineChart, ref String PieChart)
        {
            try
            {
                StatusParams.PageNumber = 1;
                StatusParams.PageSize = 99999999;

                StatusHistoryStatResult result = Glb.Api(ClientID).
                                                    GetObj("StatusHistoryStat", "StatusHistoryStatGet", StatusParams).
                                                    Result.ToObject<StatusHistoryStatResult>();

                List<StatusHistoryStat> list = result.Data;

                TotalCount = list.Count > 0 ? list.Where(c => c.AlarmDescr == "").ToList<StatusHistoryStat>()[0].Count : 0;
                list = list.Where(c => c.AlarmDescr != "").ToList<StatusHistoryStat>();
                LineChart = result.LineChart;
                PieChart = result.PieChart;
                return list;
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
            public String MultiAttribStateName { get; set; }
            public String AttribName { get; set; }
        }

        String GetDetails(StatusHistoryStatParam Params, SelectedNames Names, int Count)
        {
            String Details = String.Format("\n{0}", lbl.Text("PDF", "PARAMS"));

            if (Params.DateFrom != null)
                Details += String.Format("\n{0}: ", lbl.Text("FILTER", "DATE_START")) + ((DateTime)Params.DateFrom).ToString(consts.DateFormat);
            if (Params.DateTo != null)
                Details += String.Format("\n{0}: ", lbl.Text("FILTER", "DATE_END")) + ((DateTime)Params.DateTo).ToString(consts.DateFormat);

            Details +=  String.Format("\n{0}: ", lbl.Text("FILTER", "GROUP")) + GetGroupName(Params.GroupMode) +
                        String.Format("\n{0}: ", lbl.Text("FILTER", "TIME")) + GetTimeName(Params.TimeMode) +
                        String.Format("\n{0}: ", lbl.Text("FILTER", "SITE")) + (Params.SiteID != "" ? Names.SiteName : consts.SelectAllText) +
                        String.Format("\n{0}: ", lbl.Text("FILTER", "LOCATION")) + (Params.LocationID != "" ? Names.LocationName : consts.SelectAllText) +
                        String.Format("\n{0}: ", lbl.Text("FILTER", "DEV_TYPE")) + (Params.DeviceTypeID != "" ? Names.DeviceTypeName : consts.SelectAllText) +
                        String.Format("\n{0}: ", lbl.Text("FILTER", "DEV_MODEL")) + (Params.DeviceModelID != "" ? Names.DeviceModelName : consts.SelectAllText) +
                        String.Format("\n{0}: ", lbl.Text("FILTER", "DEVICE")) + (Params.DeviceID != "" ? Names.DeviceName : consts.SelectAllText) +
                        String.Format("\n{0}: ", lbl.Text("FILTER", "ATTRIB")) + (Params.AttribID != "" ? Names.AttribName : consts.SelectAllText) +
                        String.Format("\n{0}: ", lbl.Text("FILTER", "ALARM")) + (Params.MultiAttribStateID != "" ? Names.MultiAttribStateName : consts.SelectAllText);

            return Details;
        }

        String GetGroupName(int GroupMode)
        {
            switch (GroupMode)
            {
                case 1: return lbl.Text("FILTER", "ALARM");
                case 2: return lbl.Text("FILTER", "DEVICE");
                case 3: return lbl.Text("FILTER", "DEV_TYPE");
                case 4: return lbl.Text("FILTER", "DEV_MODEL");
                case 5: return lbl.Text("FILTER", "LOCATION");
                case 6: return lbl.Text("FILTER", "SITE");
                default: return "";
            }
        }

        String GetTimeName(int TimeMode)
        {
            switch (TimeMode)
            {
                case 1: return lbl.Text("TBL", "DAY");
                case 2: return lbl.Text("TBL", "MONTH");
                case 3: return lbl.Text("TBL", "YEAR");
                default: return "";
            }
        }

        static string MigraDocFilenameFromByteArray(byte[] image)
        {
            return "base64:" +
                   Convert.ToBase64String(image);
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
            Section section;
            int TotalCount = 0;
            Table table = new Table();
            List<StatusHistoryStat> Items;
            StatusHistoryStatParam Params;
            String LineChart = "", PieChart = "";
            SessionVariables Vars = (SessionVariables)Session["VARS"];
            SelectedNames Names = new SelectedNames();
            MigraDoc.DocumentObjectModel.Shapes.Image img;

            Dictionary<String, LangFile> langFiles = (Dictionary<String, LangFile>)Application["LangFiles"];
            lbl = langFiles[Page.AppRelativeVirtualPath.Replace("~/", "")];

            Params = new JavaScriptSerializer().Deserialize<StatusHistoryStatParam>(Request.QueryString["par"]);
            Names = new JavaScriptSerializer().Deserialize<SelectedNames>(Request.QueryString["nms"]);
            var format = Request.QueryString["format"];

            Items = GetData(Params, Vars.ClientID, ref TotalCount, ref LineChart, ref PieChart);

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

                    for (int i = 0; i < (Params.GroupMode == 1 ? 3 : 4); i++)
                        Table.AddColumn().Format.Alignment = ParagraphAlignment.Center;

                    Table.Columns[0].Width = 200;
                    Table.Columns[1].Width = 200;
                    Table.Columns[2].Width = 200;

                    if (Params.GroupMode != 1)
                        Table.Columns[3].Width = 200;

                    Row = Table.AddRow();
                    Row.HeadingFormat = true;
                    Row.Shading.Color = consts.OneMigraColor;
                    Row.Format.Font.Color = HeaderTextColor;

                    if (Params.GroupMode == 1)
                    {
                        Row.Cells[0].AddParagraph(GetTimeName(Params.TimeMode));
                        Row.Cells[1].AddParagraph(GetGroupName(Params.GroupMode));
                        Row.Cells[2].AddParagraph(Params.CountMode == 1 ? lbl.Text("TBL", "EVENT_COUNT") : lbl.Text("TBL", "DURATION"));
                    }
                    else
                    {
                        Row.Cells[0].AddParagraph(GetTimeName(Params.TimeMode));
                        Row.Cells[1].AddParagraph(GetGroupName(Params.GroupMode));
                        Row.Cells[2].AddParagraph(lbl.Text("FILTER", "ALARM"));
                        Row.Cells[3].AddParagraph(Params.CountMode == 1 ? lbl.Text("TBL", "EVENT_COUNT") : lbl.Text("TBL", "DURATION"));
                    }

                    foreach (StatusHistoryStat item in Items)
                    {
                        Row = Table.AddRow();

                        if (Params.TimeMode == 1)
                            Row.Cells[0].AddParagraph(((DateTime)item.Day).ToString(consts.DateFormat));
                        else if (Params.TimeMode == 2)
                            Row.Cells[0].AddParagraph(String.Format("{0} {1}",
                                CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(item.Month),
                                item.Year));
                        else if (Params.TimeMode == 3)
                            Row.Cells[0].AddParagraph(item.Year.ToString());

                        if (Params.GroupMode == 1)
                        {
                            Row.Cells[1].AddParagraph(item.AlarmDescr);
                            Row.Cells[2].AddParagraph(item.Count.ToString());
                            continue;
                        }

                        else if (Params.GroupMode == 2) Row.Cells[1].AddParagraph(item.DeviceName);
                        else if (Params.GroupMode == 3) Row.Cells[1].AddParagraph(item.DeviceTypeName);
                        else if (Params.GroupMode == 4) Row.Cells[1].AddParagraph(item.DeviceModelName);
                        else if (Params.GroupMode == 5) Row.Cells[1].AddParagraph(item.LocationName);
                        else if (Params.GroupMode == 6) Row.Cells[1].AddParagraph(item.SiteName);

                        Row.Cells[2].AddParagraph(item.AlarmDescr);
                        Row.Cells[3].AddParagraph(item.Count.ToString());
                    }


                    Row = Table.AddRow();
                    Row.Shading.Color = Pdf.HexColorToMigraColor("#d7e9ff");
                    Row.Format.Font.Bold = true;
                    Row.Cells[(Params.GroupMode == 1 ? 1 : 2)].AddParagraph(lbl.Text("PDF", "COUNT"));
                    Row.Cells[(Params.GroupMode == 1 ? 2 : 3)].AddParagraph(TotalCount.ToString());

                    Doc.LastSection.Add(Table);

                    ///////////////////

                    section = Doc.AddSection();

                    table = new Table();
                    table.Borders.Width = 0;
                    table.TopPadding = 70;
                    table.Rows.Alignment = RowAlignment.Center;

                    table.AddColumn().Format.Alignment = ParagraphAlignment.Center;
                    table.Columns[0].Width = 200;
                    table.Columns[0].Format.Font.Size = 15;

                    Row = table.AddRow();
                    img = Row.Cells[0].AddParagraph().AddImage(Pdf.base64Image(LineChart));
                    img.Width = 850;

                    section.Add(table);

                    ////////

                    section = Doc.AddSection();

                    table = new Table();
                    table.Borders.Width = 0;
                    table.TopPadding = 70;
                    table.Rows.Alignment = RowAlignment.Center;

                    table.AddColumn().Format.Alignment = ParagraphAlignment.Center;
                    table.Columns[0].Width = 200;
                    table.Columns[0].Format.Font.Size = 15;

                    Row = table.AddRow();
                    img = Row.Cells[0].AddParagraph().AddImage(Pdf.base64Image(PieChart));
                    img.Width = 850;

                    section.Add(table);


                    Pdf.Download(this, Doc, "Stats");
                    break;
                case "csv":
                    StringBuilder builder = new StringBuilder();
                    List<string> columnNames = new List<string>();
                    List<string> rows = new List<string>();

                    //columnNames.Add(lbl.Text("PDF", "DATE"));
                    //columnNames.Add(lbl.Text("PDF", "DEVICE"));
                    //columnNames.Add(lbl.Text("PDF", "ALARM"));
                    //columnNames.Add(lbl.Text("PDF", "STATE"));
                    //columnNames.Add(lbl.Text("PDF", "DEVICE_TYPE"));
                    //columnNames.Add(lbl.Text("PDF", "SITE"));
                    //columnNames.Add(lbl.Text("PDF", "LOCATION"));
                    if (Params.GroupMode == 1)
                    {
                        columnNames.Add(GetTimeName(Params.TimeMode));
                        columnNames.Add(GetGroupName(Params.GroupMode));
                        columnNames.Add(Params.CountMode == 1 ? lbl.Text("TBL", "EVENT_COUNT") : lbl.Text("TBL", "DURATION"));
                    }
                    else
                    {
                        columnNames.Add(GetTimeName(Params.TimeMode));
                        columnNames.Add(GetGroupName(Params.GroupMode));
                        columnNames.Add(lbl.Text("FILTER", "ALARM"));
                        columnNames.Add(Params.CountMode == 1 ? lbl.Text("TBL", "EVENT_COUNT") : lbl.Text("TBL", "DURATION"));
                    }



                    builder.Append(string.Join(";", columnNames.ToArray())).Append("\n");
                    foreach (StatusHistoryStat item in Items)
                    {
                        List<string> currentRow = new List<string>();
                        if (Params.TimeMode == 1)
                            currentRow.Add(((DateTime)item.Day).ToString(consts.DateFormat));
                        else if (Params.TimeMode == 2)
                            currentRow.Add((String.Format("{0} {1}",
                                CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(item.Month),
                                item.Year)));
                        else if (Params.TimeMode == 3)
                            currentRow.Add((item.Year.ToString()));

                        if (Params.GroupMode == 1)
                        {
                            currentRow.Add(item.AlarmDescr);
                            currentRow.Add(item.Count.ToString());
                            continue;
                        }
                        else if (Params.GroupMode == 2) currentRow.Add(item.DeviceName);
                        else if (Params.GroupMode == 3) currentRow.Add(item.DeviceTypeName);
                        else if (Params.GroupMode == 4) currentRow.Add(item.DeviceModelName);
                        else if (Params.GroupMode == 5) currentRow.Add(item.LocationName);
                        else if (Params.GroupMode == 6) currentRow.Add(item.SiteName);

                        currentRow.Add(item.AlarmDescr);
                        currentRow.Add(item.Count.ToString());

                        rows.Add(string.Join(";", currentRow.ToArray()));
                    }

                    builder.Append(string.Join("\n", rows.ToArray()));

                    Response.Clear();
                    Response.ContentType = "text/csv";
                    Response.AddHeader("Content-Disposition", "attachment;filename=Stats_" + DateTime.Now.ToString("dd/MM/yyyy_hh:mm:ss") + ".csv");
                    Response.Write(builder.ToString());
                    Response.End();
                    break;
                case "xls":
                    var wb = new HSSFWorkbook();
                    var sheet = wb.CreateSheet("Stats");

                    var rowIndex = 0;
                    var row = sheet.CreateRow(rowIndex);
                    if (Params.GroupMode == 1)
                    {
                        row.CreateCell(0).SetCellValue(GetTimeName(Params.TimeMode));
                        row.CreateCell(1).SetCellValue(GetGroupName(Params.GroupMode));
                        row.CreateCell(2).SetCellValue(Params.CountMode == 1 ? lbl.Text("TBL", "EVENT_COUNT") : lbl.Text("TBL", "DURATION"));
                    }
                    else
                    {
                        row.CreateCell(0).SetCellValue(GetTimeName(Params.TimeMode));
                        row.CreateCell(1).SetCellValue(GetGroupName(Params.GroupMode));
                        row.CreateCell(2).SetCellValue(lbl.Text("FILTER", "ALARM"));
                        row.CreateCell(3).SetCellValue(Params.CountMode == 1 ? lbl.Text("TBL", "EVENT_COUNT") : lbl.Text("TBL", "DURATION"));
                    }

                    foreach (StatusHistoryStat item in Items)
                    {
                        rowIndex++;
                        var dataRow = sheet.CreateRow(rowIndex);

                        if (Params.TimeMode == 1)
                            dataRow.CreateCell(0).SetCellValue(((DateTime)item.Day).ToString(consts.DateFormat));
                        else if (Params.TimeMode == 2)
                            dataRow.CreateCell(0).SetCellValue((String.Format("{0} {1}",
                                CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(item.Month),
                                item.Year)));
                        else if (Params.TimeMode == 3)
                            dataRow.CreateCell(0).SetCellValue((item.Year.ToString()));

                        if (Params.GroupMode == 1)
                        {
                            dataRow.CreateCell(1).SetCellValue(item.AlarmDescr);
                            dataRow.CreateCell(2).SetCellValue(item.Count.ToString());
                            continue;
                        }
                        else if (Params.GroupMode == 2) dataRow.CreateCell(1).SetCellValue(item.DeviceName);
                        else if (Params.GroupMode == 3) dataRow.CreateCell(1).SetCellValue(item.DeviceTypeName);
                        else if (Params.GroupMode == 4) dataRow.CreateCell(1).SetCellValue(item.DeviceModelName);
                        else if (Params.GroupMode == 5) dataRow.CreateCell(1).SetCellValue(item.LocationName);
                        else if (Params.GroupMode == 6) dataRow.CreateCell(1).SetCellValue(item.SiteName);

                        dataRow.CreateCell(2).SetCellValue(item.AlarmDescr);
                        dataRow.CreateCell(3).SetCellValue(item.Count.ToString());
                    }

                    MemoryStream ms = new MemoryStream();
                    wb.Write(ms);
                    byte[] contenuto = ms.ToArray();

                    Response.Clear();
                    Response.ContentType = "application/vnd.ms-excel";
                    Response.AddHeader("Content-Disposition", "attachment;filename=Stats_" + DateTime.Now.ToString("dd/MM/yyyy_hh:mm:ss") + ".xls");
                    Response.BinaryWrite(contenuto);
                    Response.End();


                    break;
            }
        }
    }
}