using System;
using System.Web;
using System.Linq;
using System.Web.UI;
using System.Globalization;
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
    public partial class StatsValue : System.Web.UI.Page
    {
        LangFile lbl;

        List<StatValue> GetData(StatValueParam StatusParams, String ClientID, ref int TotalCount, ref String LineChart, ref String PieChart)
        {
            try
            {
                StatusParams.ChartMode = 0;
                StatusParams.PageNumber = 0;
                StatusParams.PageSize = 0;

                StatValueResult result = Glb.Api(ClientID).
                                                GetObj("StatValue", "StatValueGet", StatusParams).
                                                Result.ToObject<StatValueResult>();

                List<StatValue> list = result.Data;

                TotalCount = list.Count;


                StatusParams.ChartMode = 1;

                result = Glb.Api(ClientID).
                        GetObj("StatValue", "StatValueGet", StatusParams).
                        Result.ToObject<StatValueResult>();

                LineChart = result.LineChart;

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

        String GetDetails(StatValueParam Params, SelectedNames Names, int Count)
        {
            String Details = String.Format("\n{0}", lbl.Text("PDF", "PARAMS"));

            if (Params.DateStart != null)
                Details += String.Format("\n{0}: ", lbl.Text("FILTER", "DATE_START")) + ((DateTime)Params.DateStart).ToString(consts.DateFormat);
            if (Params.DateEnd != null)
                Details += String.Format("\n{0}: ", lbl.Text("FILTER", "DATE_END")) + ((DateTime)Params.DateEnd).ToString(consts.DateFormat);

            Details +=  String.Format("\n{0}: ", lbl.Text("FILTER", "GROUP")) + GetGroupName(Params.GroupMode) +
                        String.Format("\n{0}: ", lbl.Text("FILTER", "FUNCTION")) + GetFunctName(Params.FunctMode, Params.GroupMode) +
                        String.Format("\n{0}: ", lbl.Text("FILTER", "SITE")) + (Params.SiteID != 0 ? Names.SiteName : consts.SelectAllText) +
                        String.Format("\n{0}: ", lbl.Text("FILTER", "LOCATION")) + (Params.LocationID != 0 ? Names.LocationName : consts.SelectAllText) +
                        String.Format("\n{0}: ", lbl.Text("FILTER", "DEV_TYPE")) + (Params.DeviceTypeID != 0 ? Names.DeviceTypeName : consts.SelectAllText) +
                        String.Format("\n{0}: ", lbl.Text("FILTER", "DEV_MODEL")) + (Params.DeviceModelID != 0 ? Names.DeviceModelName : consts.SelectAllText) +
                        String.Format("\n{0}: ", lbl.Text("FILTER", "DEVICE")) + (Params.DeviceID != 0 || Params.DeviceParentID != 0 ? Names.DeviceName : consts.SelectAllText) +
                        String.Format("\n{0}: ", lbl.Text("FILTER", "ADD_CHILD")) + (Params.DeviceParentID != 0 ? consts.YesText : consts.NoText) +
                        String.Format("\n{0}: ", lbl.Text("FILTER", "ATTRIB")) + (Params.AttribID != 0 ? Names.AttribName : consts.SelectAllText) +
                        String.Format("\n{0}: ", lbl.Text("FILTER", "VAL_MIN")) + (Params.ValueMin != 99999999 ? Params.ValueMin.ToString() : consts.NotSetText) +
                        String.Format("\n{0}: ", lbl.Text("FILTER", "VAL_MAX")) + (Params.ValueMax != 99999999 ? Params.ValueMax.ToString() : consts.NotSetText);

            return Details;
        }

        String GetGroupName(int GroupMode)
        {
            switch (GroupMode)
            {
                case 1: return lbl.Text("TIME", "DAY");
                case 2: return lbl.Text("TIME", "WEEK");
                case 3: return lbl.Text("TIME", "MONTH");
                case 4: return lbl.Text("TIME", "HOUR");
                case 5: return lbl.Text("TIME", "YEAR");
                case 6: return lbl.Text("TIME", "MINUTE");
                default: return "";
            }
        }

        //String GetGroupTitle(int GroupMode)
        //{
        //    switch (GroupMode)
        //    {
        //        case 1: return "Giorno";
        //        case 2: return "Settimana";
        //        case 3: return "Mese";
        //        case 4: return "Ore";
        //        case 5: return "Anno";
        //        case 6: return "Ore";
        //        default: return "";
        //    }
        //}

        String GetFunctName(int TimeMode, int GroupMode)
        {
            if (GroupMode == 6)
                return lbl.Text("PDF", "FUNC_VAL");

            switch (TimeMode)
            {
                case 1: return lbl.Text("PDF", "FUNC_AVG");
                case 2: return lbl.Text("PDF", "FUNC_MIN");
                case 3: return lbl.Text("PDF", "FUNC_MAX");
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
            List<StatValue> Items;
            StatValueParam Params;
            String LineChart = "", PieChart = "";
            SessionVariables Vars = (SessionVariables)Session["VARS"];
            SelectedNames Names = new SelectedNames();
            MigraDoc.DocumentObjectModel.Shapes.Image img;

            Dictionary<String, LangFile> langFiles = (Dictionary<String, LangFile>)Application["LangFiles"];
            lbl = langFiles[Page.AppRelativeVirtualPath.Replace("~/", "")];

            Params = new JavaScriptSerializer().Deserialize<StatValueParam>(Request.QueryString["par"]);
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

                    for (int i = 0; i < 6; i++)
                        Table.AddColumn().Format.Alignment = ParagraphAlignment.Center;

                    Table.Columns[0].Width = 120;
                    Table.Columns[1].Width = 140;
                    Table.Columns[2].Width = 140;
                    Table.Columns[3].Width = 140;
                    Table.Columns[4].Width = 120;
                    Table.Columns[5].Width = 130;

                    Row = Table.AddRow();
                    Row.HeadingFormat = true;
                    Row.Shading.Color = consts.OneMigraColor;
                    Row.Format.Font.Color = HeaderTextColor;

                    Row.Cells[0].AddParagraph(GetGroupName(Params.GroupMode));
                    Row.Cells[1].AddParagraph(lbl.Text("PDF", "DEVICE"));
                    Row.Cells[2].AddParagraph(lbl.Text("PDF", "MODEL"));
                    Row.Cells[3].AddParagraph(lbl.Text("PDF", "LOCATION"));
                    Row.Cells[4].AddParagraph(lbl.Text("PDF", "ATTRIB"));
                    Row.Cells[5].AddParagraph(lbl.Text("PDF", "VALUE"));

                    foreach (StatValue item in Items)
                    {
                        Row = Table.AddRow();

                        Row.Cells[0].AddParagraph(item.DisplayTime);
                        Row.Cells[1].AddParagraph(item.DeviceName);
                        Row.Cells[2].AddParagraph(item.DeviceModelName);
                        Row.Cells[3].AddParagraph(item.LocationName);
                        Row.Cells[4].AddParagraph(item.AttribName);
                        Row.Cells[5].AddParagraph(item.Value == null ? "N/A" : ((Decimal)item.Value).ToString("0.00"));
                    }

                    Row = Table.AddRow();
                    Row.Shading.Color = Pdf.HexColorToMigraColor("#d7e9ff");
                    Row.Format.Font.Bold = true;
                    Row.Cells[0].AddParagraph(lbl.Text("PDF", "COUNT"));
                    Row.Cells[1].AddParagraph(TotalCount.ToString());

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

                    Pdf.Download(this, Doc, "Stats");
                    break;
                case "csv":
                    StringBuilder builder = new StringBuilder();
                    List<string> columnNames = new List<string>();
                    List<string> rows = new List<string>();

                    columnNames.Add(GetGroupName(Params.GroupMode));
                    columnNames.Add(lbl.Text("PDF", "DEVICE"));
                    columnNames.Add(lbl.Text("PDF", "MODEL"));
                    columnNames.Add(lbl.Text("PDF", "LOCATION"));
                    columnNames.Add(lbl.Text("PDF", "ATTRIB"));
                    columnNames.Add(lbl.Text("PDF", "VALUE"));


                    builder.Append(string.Join(";", columnNames.ToArray())).Append("\n");
                    foreach (StatValue item in Items)
                    {
                        List<string> currentRow = new List<string>();

                        currentRow.Add(item.DisplayTime);
                        currentRow.Add(item.DeviceName);
                        currentRow.Add(item.DeviceModelName);
                        currentRow.Add(item.LocationName);
                        currentRow.Add(item.AttribName);
                        currentRow.Add(item.Value == null ? "N/A" : ((Decimal)item.Value).ToString("0.00"));

                        rows.Add(string.Join(";", currentRow.ToArray()));
                    }

                    builder.Append(string.Join("\n", rows.ToArray()));

                    Response.Clear();
                    Response.ContentType = "text/csv";
                    Response.AddHeader("Content-Disposition", "attachment;filename=StatsValue_" + DateTime.Now.ToString("dd/MM/yyyy_hh:mm:ss") + ".csv");
                    Response.Write(builder.ToString());
                    Response.End();
                    break;
                case "xls":
                    var wb = new HSSFWorkbook();
                    var sheet = wb.CreateSheet("StatsValues");

                    var rowIndex = 0;
                    var row = sheet.CreateRow(rowIndex);

                    row.CreateCell(0).SetCellValue(GetGroupName(Params.GroupMode));
                    row.CreateCell(1).SetCellValue(lbl.Text("PDF", "DEVICE"));
                    row.CreateCell(2).SetCellValue(lbl.Text("PDF", "MODEL"));
                    row.CreateCell(3).SetCellValue(lbl.Text("PDF", "LOCATION"));

                    row.CreateCell(4).SetCellValue(lbl.Text("PDF", "ATTRIB"));
                    row.CreateCell(5).SetCellValue(lbl.Text("PDF", "VALUE"));

                    foreach (StatValue item in Items)
                    {
                        rowIndex++;
                        var dataRow = sheet.CreateRow(rowIndex);

                        dataRow.CreateCell(0).SetCellValue(item.DisplayTime);
                        dataRow.CreateCell(1).SetCellValue((item.DeviceName));
                        dataRow.CreateCell(2).SetCellValue((item.DeviceModelName));
                        dataRow.CreateCell(3).SetCellValue((item.LocationName));
                        dataRow.CreateCell(4).SetCellValue((item.AttribName));
                        dataRow.CreateCell(5).SetCellValue(item.Value == null ? "N/A" : ((Decimal)item.Value).ToString("0.00"));
                    }

                    MemoryStream ms = new MemoryStream();
                    wb.Write(ms);
                    byte[] contenuto = ms.ToArray();

                    Response.Clear();
                    Response.ContentType = "application/vnd.ms-excel";
                    Response.AddHeader("Content-Disposition", "attachment;filename=StatsValues_" + DateTime.Now.ToString("dd/MM/yyyy_hh:mm:ss") + ".xls");
                    Response.BinaryWrite(contenuto);
                    Response.End();

                    break;
            }
        }
    }
}