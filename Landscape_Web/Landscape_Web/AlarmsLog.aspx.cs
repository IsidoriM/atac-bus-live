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
using PdfSharp.Drawing;
using MigraDoc.DocumentObjectModel.Shapes;
using System.Drawing;
using Image = MigraDoc.DocumentObjectModel.Shapes.Image;

namespace Landscape.Web
{
    public partial class AlarmsLog : System.Web.UI.Page
    {

        LangFile lbl;

        List<StatusHistory> GetData(StatusHistoryParam StatusParams, String ClientID)
        {
            try
            {
                StatusParams.PageNumber = 0;
                StatusParams.PageSize = 0;

                return Glb.Api(ClientID).
                        GetList("Status", "StatusHistoryGet", StatusParams).
                        Result.ToObject<List<StatusHistory>>();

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
            public String MultiAttribStateClassDescr { get; set; }
        }

        String GetDetails(StatusHistoryParam Params, SelectedNames Names, int Count)
        {
            String Details = String.Format("\n{0}", lbl.Text("PDF", "PARAMS"));

            if (Params.DateMin != null)
                Details += String.Format("\n{0}: ", lbl.Text("FILTER", "DATE_START")) + ((DateTime)Params.DateMin).ToString(consts.DateFormat);
            if (Params.DateMax != null)
                Details += String.Format("\n{0}: ", lbl.Text("FILTER", "DATE_END")) + ((DateTime)Params.DateMax).ToString(consts.DateFormat);

            Details += String.Format("\n{0}: ", lbl.Text("FILTER", "SITE")) + (Params.SiteID > 0 ? Names.SiteName : consts.SelectAllText) +
                        String.Format("\n{0}: ", lbl.Text("FILTER", "LOCATION")) + (Params.LocationID > 0 ? Names.LocationName : consts.SelectAllText) +
                        String.Format("\n{0}: ", lbl.Text("FILTER", "DEV_TYPE")) + (Params.DeviceTypeID > 0 ? Names.DeviceTypeName : consts.SelectAllText) +
                        String.Format("\n{0}: ", lbl.Text("FILTER", "DEV_MODEL")) + (Params.DeviceModelID > 0 ? Names.DeviceModelName : consts.SelectAllText) +
                        String.Format("\n{0}: ", lbl.Text("FILTER", "DEVICE")) + (Params.DeviceID > 0 ? Names.DeviceName : consts.SelectAllText) +
                        String.Format("\n{0}: ", lbl.Text("FILTER", "ATTRIB")) + (Params.AttribID > 0 ? Names.AttribName : consts.SelectAllText) +
                        String.Format("\n{0}: ", lbl.Text("FILTER", "PRIORITY")) + (Params.MaxPriorityID > 0 ? Names.StatePriorityName : consts.SelectAllText) +
                        String.Format("\n{0}: ", lbl.Text("FILTER", "ALARM")) + (Params.MultiAttribStateID > 0 ? Names.MultiAttribStateName : consts.SelectAllText) +
                        String.Format("\n{0}: ", lbl.Text("FILTER", "CLASS")) + (Params.MultiAttribStateClassID > 0 ? Names.MultiAttribStateClassDescr : Params.MultiAttribStateClassID == -1 ? lbl.Text("PDF", "ALL_CLASS") : consts.SelectAllText) +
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
            List<StatusHistory> Items;
            StatusHistoryParam Params;
            SessionVariables Vars = (SessionVariables)Session["VARS"];
            SelectedNames Names = new SelectedNames();
            var format = Request.QueryString["format"];
            Dictionary<String, LangFile> langFiles = (Dictionary<String, LangFile>)Application["LangFiles"];
            lbl = langFiles[Page.AppRelativeVirtualPath.Replace("~/", "")];

            Params = new JavaScriptSerializer().Deserialize<StatusHistoryParam>(Request.QueryString["par"]);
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

                    for (int i = 0; i < 11; i++)
                        Table.AddColumn().Format.Alignment = ParagraphAlignment.Center;

                    Table.Columns[0].Width = 90;
                    Table.Columns[1].Width = 10;
                    Table.Columns[2].Width = 100;
                    Table.Columns[3].Width = 50;
                    Table.Columns[4].Width = 100;
                    Table.Columns[5].Width = 20;
                    Table.Columns[6].Width = 90;
                    Table.Columns[7].Width = 80;
                    Table.Columns[8].Width = 80;
                    Table.Columns[9].Width = 100;
                    Table.Columns[10].Width = 80;

                    Row = Table.AddRow();
                    Row.HeadingFormat = true;
                    Row.Shading.Color = consts.OneMigraColor;
                    Row.Format.Font.Color = HeaderTextColor;

                    Row.Cells[0].AddParagraph(lbl.Text("PDF", "DATE"));
                    Row.Cells[2].AddParagraph(lbl.Text("PDF", "DEVICE"));
                    Row.Cells[3].AddParagraph(lbl.Text("PDF", "USER"));
                    Row.Cells[4].AddParagraph(lbl.Text("PDF", "ALARM"));
                    Row.Cells[5].AddParagraph(lbl.Text("PDF", "STATE"));
                    Row.Cells[6].AddParagraph(lbl.Text("PDF", "DEVICE_TYPE"));
                    Row.Cells[7].AddParagraph(lbl.Text("PDF", "SITE"));
                    Row.Cells[8].AddParagraph(lbl.Text("PDF", "LOCATION"));
                   
                    foreach (StatusHistory item in Items)
                    {
                        Row = Table.AddRow();
                        Row.Shading.Color = Pdf.HexColorToMigraColor(item.StatePriorityColorBg);
                        Row.Format.Font.Color = Pdf.HexColorToMigraColor(item.StatePriorityColorText);

                        Row.Cells[0].AddParagraph(((DateTime)item.StatusHistoryDate).ToString(consts.DateTimeFormat, CultureInfo.InvariantCulture));

                        //Row.Cells[1].Shading.Color = Pdf.HexColorToMigraColor(item.StatePriorityColorBg);
                        //Row.Cells[1].Borders.Style = BorderStyle.Single;
                        //Row.Cells[1].Borders.Color = Colors.Black;
                        //Row.Cells[1].Borders.Width = 1;

                        //var patch = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"img\circle\");
                        //if (!System.IO.File.Exists(patch + "Circle_" + item.StatePriorityColorBg + ".jpg"))
                        //{
                        //    using (Bitmap bmp = (Bitmap)Bitmap.FromFile(patch + "Circle_Base.jpg"))
                        //    {
                        //        System.Drawing.Color _color = System.Drawing.ColorTranslator.FromHtml(item.StatePriorityColorBg);
                        //        for (int x = 0; x < bmp.Width; x++)
                        //        {
                        //            for (int y = 0; y < bmp.Height; y++)
                        //            {
                        //                var pixel = bmp.GetPixel(x, y);
                        //                if (pixel.R <= 10 && pixel.G <= 10 && pixel.B >= 245)
                        //                {

                        //                    bmp.SetPixel(x, y, _color);
                        //                }
                        //            }
                        //        }
                        //        bmp.Save(patch + "Circle_" + item.StatePriorityColorBg + ".jpg");
                        //    }
                        //}
                        //Image image = Row.Cells[1].AddImage(patch + "Circle_" + item.StatePriorityColorBg + ".jpg");
                        //image.Width = "0.4cm";

                        //image.LockAspectRatio = true;
                        // Row.Cells[1].AddImage(@"C:\Users\gabriele.ferrari\Pictures\Circle_White.jpg");
                        Row.Cells[2].AddParagraph(item.DeviceName);
                        Row.Cells[3].AddParagraph(item.UserName);
                        Row.Cells[4].AddParagraph(item.MultiAttribName + ": " + item.MultiAttribStateName);
                        Row.Cells[5].AddParagraph(item.AlarmStateName);
                        Row.Cells[6].AddParagraph(item.DeviceTypeName);
                        Row.Cells[7].AddParagraph(item.SiteName);
                        Row.Cells[8].AddParagraph(item.LocationName);
                      
                    }

                    Doc.LastSection.Add(Table);
                    Pdf.Download(this, Doc, "AlarmsLog");
                    break;
                case "csv":
                    int TotalCount = 0;
                    StringBuilder builder = new StringBuilder();
                    List<string> columnNames = new List<string>();
                    List<string> rows = new List<string>();

                    columnNames.Add(lbl.Text("PDF", "DATE"));
                    columnNames.Add(lbl.Text("PDF", "DEVICE"));
                    columnNames.Add(lbl.Text("PDF", "USER"));
                    columnNames.Add(lbl.Text("PDF", "ALARM"));
                    columnNames.Add(lbl.Text("PDF", "STATE"));
                    columnNames.Add(lbl.Text("PDF", "DEVICE_TYPE"));
                    columnNames.Add(lbl.Text("PDF", "SITE"));
                    columnNames.Add(lbl.Text("PDF", "LOCATION"));
                  
                    builder.Append(string.Join(";", columnNames.ToArray())).Append("\n");
                    foreach (StatusHistory item in Items)
                    {
                        List<string> currentRow = new List<string>();
                        currentRow.Add(((DateTime)item.StatusHistoryDate).ToString(consts.DateTimeFormat, CultureInfo.InvariantCulture));
                        currentRow.Add(item.DeviceName);
                        currentRow.Add(item.UserName);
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
                    Response.AddHeader("Content-Disposition", "attachment;filename=AlarmsLog_" + DateTime.Now.ToString("dd/MM/yyyy_hh:mm:ss") + ".csv");
                    Response.Write(builder.ToString());
                    Response.End();
                    break;
                case "xls":
                    var wb = new HSSFWorkbook();
                    var sheet = wb.CreateSheet("AlarmsLog");

                    var rowIndex = 0;
                    var row = sheet.CreateRow(rowIndex);
                    row.CreateCell(0).SetCellValue(lbl.Text("PDF", "DATE"));
                    row.CreateCell(1).SetCellValue(lbl.Text("PDF", "DEVICE"));
                    row.CreateCell(2).SetCellValue(lbl.Text("PDF", "USER"));
                    row.CreateCell(2).SetCellValue(lbl.Text("PDF", "ALARM"));
                    row.CreateCell(3).SetCellValue(lbl.Text("PDF", "STATE"));
                    row.CreateCell(4).SetCellValue(lbl.Text("PDF", "DEVICE_TYPE"));
                    row.CreateCell(5).SetCellValue(lbl.Text("PDF", "SITE"));
                    row.CreateCell(6).SetCellValue(lbl.Text("PDF", "LOCATION"));
                   
                    foreach (StatusHistory item in Items)
                    {
                        rowIndex++;
                        var dataRow = sheet.CreateRow(rowIndex);

                        dataRow.CreateCell(0).SetCellValue(((DateTime)item.StatusHistoryDate).ToString(consts.DateTimeFormat, CultureInfo.InvariantCulture));
                        dataRow.CreateCell(1).SetCellValue(item.DeviceName);
                        dataRow.CreateCell(1).SetCellValue(item.UserName);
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
                        Response.AddHeader("Content-Disposition", "attachment;filename=AlarmsLog_" + DateTime.Now.ToString("dd/MM/yyyy_hh:mm:ss") + ".xls");
                        Response.BinaryWrite(contenuto);
                        Response.End();

                        break;
                    }
            }

        }
    }