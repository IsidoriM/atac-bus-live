using Landscape.DB.DML;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
//using System.Web.UI.WebControls;

using MigraDoc.DocumentObjectModel;
using MigraDoc.DocumentObjectModel.Tables;
using System.Web.Script.Serialization;
using System.Text;
using System.Data;

namespace Landscape.Web
{
    public partial class StatsCount : System.Web.UI.Page
    {
        LangFile lbl;

        List<StatCountR> GetData(StatCountParam StatusParams, String ClientID, ref int TotalCount, ref String LineChart, ref String PieChart)
        {
            try
            {
                StatusParams.ChartMode = 0;
                StatusParams.PageNumber = 0;
                StatusParams.PageSize = 0;

                StatCountResult result = Glb.Api(ClientID).
                                                GetObj("StatCount", "StatCountRGet", StatusParams).
                                                Result.ToObject<StatCountResult>();

                List<StatCountR> list = result.Data;

                TotalCount = list.Count;


                //StatusParams.ChartMode = 1;

                //result = Glb.Api(ClientID).
                //        GetObj("StatValue", "StatValueGet", StatusParams).
                //        Result.ToObject<StatValueResult>();

                //LineChart = result.LineChart;

                return list;
            }
            catch (Exception e)
            {
                return null;
            }
        }

        class SelectedNames
        {
            public String DeviceName { get; set; }
            public String AttribName { get; set; }
        }

        String GetDetails(StatCountParam Params, SelectedNames Names, int Count)
        {
            String Details = String.Format("\n{0}", lbl.Text("PDF", "PARAMS"));

            if (Params.DateStart != null)
                Details += String.Format("\n{0}: ", lbl.Text("FILTER", "DATE_START")) + ((DateTime)Params.DateStart).ToString(consts.DateFormat);
            if (Params.DateEnd != null)
                Details += String.Format("\n{0}: ", lbl.Text("FILTER", "DATE_END")) + ((DateTime)Params.DateEnd).ToString(consts.DateFormat);

            Details += String.Format("\n{0}: ", lbl.Text("FILTER", "DEV")) + (Params.DeviceID != 0 ? Names.DeviceName : consts.SelectAllText) +
                        String.Format("\n{0}: ", lbl.Text("FILTER", "ATTRIB")) + (Params.AttribID != 0 ? Names.AttribName : consts.SelectAllText);

            return Details;
        }

        String GetDetailsCsv(StatCountParam Params, SelectedNames Names, int Count)
        {
            String Details = String.Format(" {0}", lbl.Text("PDF", "PARAMS"));

            if (Params.DateStart != null)
                Details += String.Format(" {0}: ", lbl.Text("FILTER", "DATE_START")) + ((DateTime)Params.DateStart).ToString(consts.DateFormat);
            if (Params.DateEnd != null)
                Details += String.Format(" {0}: ", lbl.Text("FILTER", "DATE_END")) + ((DateTime)Params.DateEnd).ToString(consts.DateFormat);

            Details += String.Format(" {0}: ", lbl.Text("FILTER", "DEV")) + (Params.DeviceID != 0 ? Names.DeviceName : consts.SelectAllText) +
                        String.Format(" {0}: ", lbl.Text("FILTER", "ATTRIB")) + (Params.AttribID != 0 ? Names.AttribName : consts.SelectAllText);

            return Details;
        }

        String GetGroupName(int GroupMode)
        {
            switch (GroupMode)
            {
                case 1: return lbl.Text("TIME", "CYCLE");
                case 2: return lbl.Text("TIME", "HOUR");
                case 3: return lbl.Text("TIME", "DAY");
                case 4: return lbl.Text("TIME", "MONTH");
                case 5: return lbl.Text("TIME", "YEAR");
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


        static string MigraDocFilenameFromByteArray(byte[] image)
        {
            return "base64:" +
                   Convert.ToBase64String(image);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Request.QueryString["par"] == null ||
                Request.QueryString["nms"] == null ||
                Session["VARS"] == null)
                return;

            StatCountParam Params;
            SelectedNames Names = new SelectedNames();
            Params = new JavaScriptSerializer().Deserialize<StatCountParam>(Request.QueryString["par"]);
            Names = new JavaScriptSerializer().Deserialize<SelectedNames>(Request.QueryString["nms"]);
            SessionVariables Vars = (SessionVariables)Session["VARS"];
            String LineChart = "", PieChart = "";
            Dictionary<String, LangFile> langFiles = (Dictionary<String, LangFile>)Application["LangFiles"];
            lbl = langFiles[Page.AppRelativeVirtualPath.Replace("~/", "")];

            if (Params.TypeExport == "CSV")
            {
                int TotalCount = 0;
                var Items = GetData(Params, Vars.ClientID, ref TotalCount, ref LineChart, ref PieChart);
                StringBuilder builder = new StringBuilder();
                List<string> columnNames = new List<string>();
                List<string> rows = new List<string>();


                columnNames.Add(GetGroupName(Params.GroupMode));
                columnNames.Add(lbl.Text("PDF", "VALUE"));


                builder.Append(string.Join(";", columnNames.ToArray())).Append("\n");
                foreach (StatCountR item in Items)
                {
                    List<string> currentRow = new List<string>();
                    currentRow.Add(item.DisplayTime);
                    currentRow.Add(item.Count == null ? "N/A" : item.Count + "");
                    rows.Add(string.Join(";", currentRow.ToArray()));
                }

                builder.Append(string.Join("\n", rows.ToArray()));

                Response.Clear();
                Response.ContentType = "text/csv";
                Response.AddHeader("Content-Disposition", "attachment;filename=StatsCount_" + DateTime.Now.ToString("dd/MM/yyyy_hh:mm:ss") + GetDetailsCsv(Params, Names, Items.Count) + ".csv");
                Response.Write(builder.ToString());
                Response.End();

            }
            else if (Params.TypeExport == "PDF")
            {
                Row Row;
                Table Table;
                Document Doc;
                Section section;
                int TotalCount = 0;
                Table table = new Table();
                List<StatCountR> Items;
                //StatCountParam Params;
                //String LineChart = "", PieChart = "";
                //SelectedNames Names = new SelectedNames();
                MigraDoc.DocumentObjectModel.Shapes.Image img;


                //Params = new JavaScriptSerializer().Deserialize<StatCountParam>(Request.QueryString["par"]);
                //Names = new JavaScriptSerializer().Deserialize<SelectedNames>(Request.QueryString["nms"]);
                Items = GetData(Params, Vars.ClientID, ref TotalCount, ref LineChart, ref PieChart);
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

                Table.Columns[0].Width = 400;
                Table.Columns[1].Width = 140;
                //Table.Columns[2].Width = 140;
                //Table.Columns[3].Width = 140;
                //Table.Columns[4].Width = 120;
                //Table.Columns[5].Width = 130;

                Row = Table.AddRow();
                Row.HeadingFormat = true;
                Row.Shading.Color = consts.OneMigraColor;
                Row.Format.Font.Color = HeaderTextColor;

                Row.Cells[0].AddParagraph(GetGroupName(Params.GroupMode));
                Row.Cells[1].AddParagraph(lbl.Text("PDF", "VALUE"));

                foreach (StatCountR item in Items)
                {
                    Row = Table.AddRow();

                    Row.Cells[0].AddParagraph(item.DisplayTime);
                    Row.Cells[1].AddParagraph(item.Count == null ? "N/A" : item.Count + "");
                }

                Row = Table.AddRow();
                Row.Shading.Color = Pdf.HexColorToMigraColor("#d7e9ff");
                Row.Format.Font.Bold = true;
                Row.Cells[0].AddParagraph(lbl.Text("PDF", "COUNT"));
                Row.Cells[1].AddParagraph(TotalCount.ToString());

                Doc.LastSection.Add(Table);

                ///////////////////

                //section = Doc.AddSection();

                //table = new Table();
                //table.Borders.Width = 0;
                //table.TopPadding = 70;
                //table.Rows.Alignment = RowAlignment.Center;

                //table.AddColumn().Format.Alignment = ParagraphAlignment.Center;
                //table.Columns[0].Width = 200;
                //table.Columns[0].Format.Font.Size = 15;

                //Row = table.AddRow();
                //img = Row.Cells[0].AddParagraph().AddImage(Pdf.base64Image(LineChart));
                //img.Width = 850;

                //section.Add(table);

                Pdf.Download(this, Doc, "StatsCount");
            }
        }
    }
}