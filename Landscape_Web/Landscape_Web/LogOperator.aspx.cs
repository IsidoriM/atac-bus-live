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
    public partial class LogOperatorPage : System.Web.UI.Page
    {
        LangFile lbl;

        List<LogOperator> GetData(LogOperatorGetParam Params, String ClientID)
        {
            try
            {
                return Glb.Api(ClientID).
                        GetList("LogOperator", "LogOperatorGet", Params).
                        Result.ToObject<List<LogOperator>>();

            }
            catch (Exception e)
            {
                return null;
            }
        }

        class SelectedNames
        {
            public String OperationID { get; set; }
            public String UserID { get; set; }
            public String RoleID { get; set; }
            public String EntityID { get; set; }
            public String DateFrom { get; set; }
            public String DateTo { get; set; }
        }

        String GetDetails(LogOperatorGetParam Params, SelectedNames Names, int Count)
        {
            String Details = String.Format("\n{0}", lbl.Text("PDF", "PARAMS"));

            if (Params.DateFrom != null)
                Details += String.Format("\n{0}: ", lbl.Text("FILTER", "DATE_START")) + ((DateTime)Params.DateFrom).ToString(consts.DateFormat);
            if (Params.DateTo != null)
                Details += String.Format("\n{0}: ", lbl.Text("FILTER", "DATE_END")) + ((DateTime)Params.DateTo).ToString(consts.DateFormat);

            Details += String.Format("\n{0}: ", lbl.Text("FILTER", "OPERATION")) + (Params.OperationID != "" ? Names.OperationID : consts.SelectAllText) +
                        String.Format("\n{0}: ", lbl.Text("FILTER", "USER")) + (Params.UserID > 0 ? Names.UserID : consts.SelectAllText) +
                        String.Format("\n{0}: ", lbl.Text("FILTER", "ROLE")) + (Params.RoleID > 0 ? Names.RoleID : consts.SelectAllText) +
                        String.Format("\n{0}: ", lbl.Text("FILTER", "ENTITY")) + (!string.IsNullOrWhiteSpace(Params.EntityID) ? Names.EntityID : consts.SelectAllText);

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
            List<LogOperator> Items;
            LogOperatorGetParam Params;
            SessionVariables Vars = (SessionVariables)Session["VARS"];
            SelectedNames Names = new SelectedNames();

            Dictionary<String, LangFile> langFiles = (Dictionary<String, LangFile>)Application["LangFiles"];
            lbl = langFiles[Page.AppRelativeVirtualPath.Replace("~/", "")];

            Params = new JavaScriptSerializer().Deserialize<LogOperatorGetParam>(Request.QueryString["par"]);
            Params.PageNumber = 0;
            Params.PageSize = 0;
            Names = new JavaScriptSerializer().Deserialize<SelectedNames>(Request.QueryString["nms"]);
            var format = Request.QueryString["format"];

            Items = GetData(Params, Vars.ClientID);

            foreach (var item in Items)
            {
                item.LogOperatorOperation = lbl.Text("OPERATION", item.LogOperatorOperation);
                item.LogOperatorEntity = lbl.Text("ENTITY", item.LogOperatorEntity);
                item.LogOperatorEntityName = item.LogOperatorEntityName.Replace("§", "/");
            }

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
                    Row.Cells[1].AddParagraph(lbl.Text("PDF", "OPERATION"));
                    Row.Cells[2].AddParagraph(lbl.Text("PDF", "USER"));
                    Row.Cells[3].AddParagraph(lbl.Text("PDF", "ROLE"));
                    Row.Cells[4].AddParagraph(lbl.Text("PDF", "ENTITY"));
                    Row.Cells[5].AddParagraph(lbl.Text("PDF", "NAME"));

                    foreach (LogOperator item in Items)
                    {
                        Row = Table.AddRow();
                        Row.Cells[0].AddParagraph(item.LogOperatorDate.ToString(consts.DateTimeFormat, CultureInfo.InvariantCulture));
                        Row.Cells[1].AddParagraph(item.LogOperatorOperation);
                        Row.Cells[2].AddParagraph(item.LogOperatorUserName);
                        Row.Cells[3].AddParagraph(item.LogOperatorRoleName);
                        Row.Cells[4].AddParagraph(item.LogOperatorEntity);
                        Row.Cells[5].AddParagraph(item.LogOperatorEntityName);
                    }

                    Doc.LastSection.Add(Table);

                    Pdf.Download(this, Doc, "LogOperator");
                    break;
                case "csv":
                    int TotalCount = 0;
                    StringBuilder builder = new StringBuilder();
                    List<string> columnNames = new List<string>();
                    List<string> rows = new List<string>();

                    columnNames.Add(lbl.Text("PDF", "DATE"));
                    columnNames.Add(lbl.Text("PDF", "OPERATION"));
                    columnNames.Add(lbl.Text("PDF", "USER"));
                    columnNames.Add(lbl.Text("PDF", "ROLE"));
                    columnNames.Add(lbl.Text("PDF", "ENTITY"));
                    columnNames.Add(lbl.Text("PDF", "NAME"));

                    builder.Append(string.Join(";", columnNames.ToArray())).Append("\n");
                    foreach (LogOperator item in Items)
                    {
                        List<string> currentRow = new List<string>();
                        currentRow.Add(item.LogOperatorDate.ToString(consts.DateTimeFormat, CultureInfo.InvariantCulture));
                        currentRow.Add(item.LogOperatorOperation);
                        currentRow.Add(item.LogOperatorUserName);
                        currentRow.Add(item.LogOperatorRoleName);
                        currentRow.Add(item.LogOperatorEntity);
                        currentRow.Add(item.LogOperatorEntityName);

                        rows.Add(string.Join(";", currentRow.ToArray()));
                    }

                    builder.Append(string.Join("\n", rows.ToArray()));

                    Response.Clear();
                    Response.ContentType = "text/csv";
                    Response.AddHeader("Content-Disposition", "attachment;filename=LogOperator_" + DateTime.Now.ToString("dd/MM/yyyy_hh:mm:ss") + ".csv");
                    Response.Write(builder.ToString());
                    Response.End();
                    break;
                case "xls":
                    var wb = new HSSFWorkbook();
                    var sheet = wb.CreateSheet("LogOperator");

                    var rowIndex = 0;
                    var row = sheet.CreateRow(rowIndex);
                    row.CreateCell(0).SetCellValue(lbl.Text("PDF", "DATE"));
                    row.CreateCell(1).SetCellValue(lbl.Text("PDF", "OPERATION"));
                    row.CreateCell(2).SetCellValue(lbl.Text("PDF", "USER"));
                    row.CreateCell(3).SetCellValue(lbl.Text("PDF", "ROLE"));
                    row.CreateCell(4).SetCellValue(lbl.Text("PDF", "ENTITY"));
                    row.CreateCell(5).SetCellValue(lbl.Text("PDF", "NAME"));

                    foreach (LogOperator item in Items)
                    {
                        rowIndex++;
                        var dataRow = sheet.CreateRow(rowIndex);

                        dataRow.CreateCell(0).SetCellValue(item.LogOperatorDate.ToString(consts.DateTimeFormat, CultureInfo.InvariantCulture));
                        dataRow.CreateCell(1).SetCellValue(item.LogOperatorOperation);
                        dataRow.CreateCell(2).SetCellValue(item.LogOperatorUserName);
                        dataRow.CreateCell(3).SetCellValue(item.LogOperatorRoleName);
                        dataRow.CreateCell(4).SetCellValue(item.LogOperatorEntity);
                        dataRow.CreateCell(5).SetCellValue(item.LogOperatorEntityName);
                    }

                    MemoryStream ms = new MemoryStream();
                    wb.Write(ms);
                    byte[] contenuto = ms.ToArray();

                    Response.Clear();
                    Response.ContentType = "application/vnd.ms-excel";
                    Response.AddHeader("Content-Disposition", "attachment;filename=LogOperator_" + DateTime.Now.ToString("dd/MM/yyyy_hh:mm:ss") + ".xls");
                    Response.BinaryWrite(contenuto);
                    Response.End();

                    break;
            }

        }
    }
}