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
    public partial class Asset : System.Web.UI.Page
    {
        LangFile lbl;

        List<Device> GetData(DeviceParams Params, String ClientID)
        {
            try
            {
                String ParamsStr =  "0/0/" +
                                    Params.SiteID + "/" +
                                    Params.LocationID + "/" +
                                    Params.DeviceBrandID + "/" +
                                    Params.DeviceTypeID + "/" +
                                    Params.DeviceModelID + "/" +
                                    Params.DeviceName + "/" +
                                    "NULL/" +
                                    Params.DeviceSerialNumb +
                                    "/0/0";

                return  Glb.Api(ClientID).
                        GetList("Device", "DeviceGet", ParamsStr).
                        Result.ToObject<List<Device>>();

            }
            catch (Exception e)
            {
                return null;
            }
        }

        class DeviceParams
        {
            public int SiteID { get; set; }
            public int LocationID { get; set; }
            public int DeviceBrandID { get; set; }
            public int DeviceTypeID { get; set; }
            public int DeviceModelID { get; set; }
            public String DeviceName { get; set; }
            public String DeviceSerialNumb { get; set; }
        }

        class SelectedNames
        {
            public String SiteName { get; set; }
            public String LocationName { get; set; }
            public String DeviceTypeName { get; set; }
            public String BrandName { get; set; }
            public String ModelName { get; set; }
            public String SerialNumb { get; set; }
            public String DeviceName { get; set; }
        }

        String GetDetails(DeviceParams Params, SelectedNames Names, int Count)
        {
            String Details = String.Format("\n{0}", lbl.Text("PDF", "PARAMS"));

            Details +=  String.Format("\n{0}: ", lbl.Text("FILTER", "SITE")) + (Params.SiteID > 0 ? Names.SiteName : consts.SelectAllText) +
                        String.Format("\n{0}: ", lbl.Text("FILTER", "LOCATION")) + (Params.LocationID > 0 ? Names.LocationName : consts.SelectAllText) +
                        String.Format("\n{0}: ", lbl.Text("FILTER", "BRAND")) + (Params.DeviceBrandID > 0 ? Names.BrandName : consts.SelectAllText) +
                        String.Format("\n{0}: ", lbl.Text("FILTER", "DEVICE_MODEL")) + (Params.DeviceModelID > 0 ? Names.ModelName : consts.SelectAllText) +
                        String.Format("\n{0}: ", lbl.Text("FILTER", "DEVICE_NAME")) + (Params.DeviceName != "NULL" ? Names.DeviceName : consts.SelectAllText) +
                        String.Format("\n{0}: ", lbl.Text("FILTER", "SERIAL_NUMBER")) + (Params.DeviceSerialNumb != "NULL" ? Names.SerialNumb : consts.SelectAllText) +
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
            List<Device> Items;
            DeviceParams Params;
            SessionVariables Vars = (SessionVariables)Session["VARS"];
            SelectedNames Names = new SelectedNames();

            Dictionary<String, LangFile> langFiles = (Dictionary<String, LangFile>)Application["LangFiles"];
            lbl = langFiles[Page.AppRelativeVirtualPath.Replace("~/", "")];

            Params = new JavaScriptSerializer().Deserialize<DeviceParams>(Request.QueryString["par"]);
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

                    for (int i = 0; i < 8; i++)
                        Table.AddColumn().Format.Alignment = ParagraphAlignment.Center;

                    Table.Columns[0].Width = 100;
                    Table.Columns[1].Width = 100;
                    Table.Columns[2].Width = 100;
                    Table.Columns[3].Width = 100;
                    Table.Columns[5].Width = 100;
                    Table.Columns[6].Width = 100;
                    Table.Columns[7].Width = 100;
                    Row = Table.AddRow();
                    Row.HeadingFormat = true;
                    Row.Shading.Color = consts.OneMigraColor;
                    Row.Format.Font.Color = HeaderTextColor;

                    Row.Cells[0].AddParagraph(lbl.Text("PDF", "DEVICE"));
                    Row.Cells[1].AddParagraph(lbl.Text("PDF", "DEVICE_TYPE"));
                    Row.Cells[2].AddParagraph(lbl.Text("PDF", "BRAND"));
                    Row.Cells[3].AddParagraph(lbl.Text("PDF", "MODEL"));
                    Row.Cells[5].AddParagraph(lbl.Text("PDF", "LOCATION"));
                    Row.Cells[6].AddParagraph(lbl.Text("PDF", "SERIAL_NUMBER"));
                    Row.Cells[7].AddParagraph(lbl.Text("PDF", "SITE"));


                    foreach (Device item in Items)
                    {
                        Row = Table.AddRow();
                        //Row.Shading.Color = Pdf.HexColorToMigraColor(item.TextBgColor);
                        //Row.Format.Font.Color = Pdf.HexColorToMigraColor(item.TextColor);
                        Row.Cells[0].AddParagraph(item.DeviceName);
                        Row.Cells[1].AddParagraph(item.DeviceTypeName);
                        Row.Cells[2].AddParagraph(item.DeviceBrandName);
                        Row.Cells[3].AddParagraph(item.DeviceModelName);
                        Row.Cells[5].AddParagraph(item.LocationName);
                        Row.Cells[6].AddParagraph(item.DeviceSerialNumb);
                        Row.Cells[7].AddParagraph(item.SiteName);
                    }

                    Doc.LastSection.Add(Table);

                    Pdf.Download(this, Doc, "Asset");
                    break;
                case "csv":
                    int TotalCount = 0;
                    StringBuilder builder = new StringBuilder();
                    List<string> columnNames = new List<string>();
                    List<string> rows = new List<string>();

                    columnNames.Add(lbl.Text("PDF", "DEVICE"));
                    columnNames.Add(lbl.Text("PDF", "DEVICE_TYPE"));
                    columnNames.Add(lbl.Text("PDF", "BRAND"));
                    columnNames.Add(lbl.Text("PDF", "MODEL"));
                    columnNames.Add(lbl.Text("PDF", "LOCATION"));
                    columnNames.Add(lbl.Text("PDF", "SERIAL_NUMBER"));
                    columnNames.Add(lbl.Text("PDF", "SITE"));

                    builder.Append(string.Join(";", columnNames.ToArray())).Append("\n");
                    foreach (Device item in Items)
                    {
                        List<string> currentRow = new List<string>();
                        currentRow.Add(item.DeviceName);
                        currentRow.Add(item.DeviceTypeName);
                        currentRow.Add(item.DeviceBrandName);
                        currentRow.Add(item.DeviceModelName);
                        currentRow.Add(item.LocationName);
                        currentRow.Add(item.DeviceSerialNumb);
                        currentRow.Add(item.SiteName);
                        rows.Add(string.Join(";", currentRow.ToArray()));
                    }

                    builder.Append(string.Join("\n", rows.ToArray()));

                    Response.Clear();
                    Response.ContentType = "text/csv";
                    Response.AddHeader("Content-Disposition", "attachment;filename=Assets_" + DateTime.Now.ToString("dd/MM/yyyy_hh:mm:ss") + ".csv");
                    Response.Write(builder.ToString());
                    Response.End();
                    break;
                case "xls":
                    var wb = new HSSFWorkbook();
                    var sheet = wb.CreateSheet("Assets");

                    var rowIndex = 0;
                    var row = sheet.CreateRow(rowIndex);
                    row.CreateCell(0).SetCellValue(lbl.Text("PDF", "DEVICE"));
                    row.CreateCell(1).SetCellValue(lbl.Text("PDF", "DEVICE_TYPE"));
                    row.CreateCell(2).SetCellValue(lbl.Text("PDF", "BRAND"));
                    row.CreateCell(3).SetCellValue(lbl.Text("PDF", "MODEL"));
                    row.CreateCell(4).SetCellValue(lbl.Text("PDF", "LOCATION"));
                    row.CreateCell(5).SetCellValue(lbl.Text("PDF", "SERIAL_NUMBER"));
                    row.CreateCell(5).SetCellValue(lbl.Text("PDF", "SITE"));
                    foreach (Device item in Items)
                    {
                        rowIndex++;
                        var dataRow = sheet.CreateRow(rowIndex);

                        dataRow.CreateCell(0).SetCellValue(item.DeviceName);
                        dataRow.CreateCell(1).SetCellValue(item.DeviceTypeName);
                        dataRow.CreateCell(2).SetCellValue(item.DeviceBrandName);
                        dataRow.CreateCell(3).SetCellValue(item.DeviceModelName);
                        dataRow.CreateCell(4).SetCellValue(item.LocationName);
                        dataRow.CreateCell(5).SetCellValue(item.DeviceSerialNumb);
                        dataRow.CreateCell(6).SetCellValue(item.SiteName);
                    }

                    MemoryStream ms = new MemoryStream();
                    wb.Write(ms);
                    byte[] contenuto = ms.ToArray();

                    Response.Clear();
                    Response.ContentType = "application/vnd.ms-excel";
                    Response.AddHeader("Content-Disposition", "attachment;filename=Assets_" + DateTime.Now.ToString("dd/MM/yyyy_hh:mm:ss") + ".xls");
                    Response.BinaryWrite(contenuto);
                    Response.End();

                    break;
            }
        }
    }
}