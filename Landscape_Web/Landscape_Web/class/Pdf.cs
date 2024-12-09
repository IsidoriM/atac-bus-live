using System;
using System.Web;
using System.IO;

using PdfSharp.Pdf;
using System.Globalization;
using System.Drawing;

using MigraDoc.Rendering;
using MigraDoc.DocumentObjectModel;
using MigraDoc.DocumentObjectModel.Tables;
using MigraDoc.DocumentObjectModel.Shapes;

namespace Landscape.Web
{
	public class Pdf
	{
        public static MigraDoc.DocumentObjectModel.Color HexColorToMigraColor(String HexColor)
        {
            try
            {
                System.Drawing.Color BgColor = ColorTranslator.FromHtml(HexColor);
                return new MigraDoc.DocumentObjectModel.Color(BgColor.R, BgColor.G, BgColor.B);
            }
            catch
            {
                return new MigraDoc.DocumentObjectModel.Color(255, 255, 255);
            }
        }

        public static String base64Image(String Data)
        {
            return Data.Substring(Data.IndexOf("base64")).Replace(",", ":");
        }

        public static void Download(System.Web.UI.Page Page, Document Doc, String FileName)
        {
            byte[] pdfBytes;
            MemoryStream Ms = new MemoryStream();
            FileName = FileName + DateTime.Now.ToString("_ddMMyyyy_HHmmss") + ".pdf";

            PdfDocumentRenderer pdfRenderer = new PdfDocumentRenderer(false);
            pdfRenderer.Document = Doc;
            pdfRenderer.RenderDocument();
            pdfRenderer.PdfDocument.Save(Ms);
            pdfBytes = Ms.ToArray();

            //////////////////////

            Page.Response.Clear();
            Ms = new MemoryStream(pdfBytes);
            //Page.Response.ContentType = MimeMapping.GetMimeMapping(FileName);
            Page.Response.ContentType = "application/pdf";
            Page.Response.AddHeader("content-length", pdfBytes.Length.ToString());
            Page.Response.AppendHeader("content-disposition", "filename=" + FileName);

            Page.Response.Buffer = true;
            Ms.WriteTo(Page.Response.OutputStream);
            Page.Response.End();
        }

        public static Document ReportTemplate(System.Web.UI.Page Page, String Title, String Details)
        {
            DateTime now = DateTime.Now;
            Row row;
            Style style;
            Table table;
            Section section;
            TextFrame frame;
            Paragraph paragraph;
            Document document = new Document();
            MigraDoc.DocumentObjectModel.Shapes.Image img;

            style = document.Styles["Normal"];
            section = document.AddSection();
            style.Font.Size = 8;
            style.Font.Name = "Arial";

            /////////////////////////

            table = new Table();
            table.Borders.Width = 0;
            table.LeftPadding = 20;
            table.RightPadding = 20;
            table.TopPadding = 20;
            table.BottomPadding = 20;
            table.Rows.Alignment = RowAlignment.Center;

            table.AddColumn().Format.Alignment = ParagraphAlignment.Center;
            table.Columns[0].Width = 200;
            table.Columns[0].Format.Font.Size = 15;

            row = table.AddRow();
            img = row.Cells[0].AddParagraph().AddImage(Page.Server.MapPath("img/landscapeLogoFull.png"));
            img.Width = 80;

            row = table.AddRow();
            paragraph = row.Cells[0].AddParagraph("LANDSCAPE - " + Title + "\n" + now.ToString(consts.DateTimeFormat, CultureInfo.InvariantCulture));

            row = table.AddRow();
            row.Format.Font.Size = 11;
            row.Cells[0].AddParagraph(Details);

            document.LastSection.Add(table);

            /////////////////////////////////////////

            section.AddPageBreak();
            section.PageSetup.Orientation = Orientation.Landscape;
            section.PageSetup.LeftMargin = 20;
            section.PageSetup.RightMargin = 20;
            section.PageSetup.TopMargin = 20;
            section.PageSetup.BottomMargin = 30;

            frame = section.Footers.Primary.AddTextFrame();
            frame.Height = new Unit(12);
            frame.Width = 150;
            frame.RelativeVertical = RelativeVertical.Page;
            frame.WrapFormat.Style = WrapStyle.Through;
            frame.WrapFormat.DistanceLeft = 710;
            frame.WrapFormat.DistanceTop = -22;

            paragraph = frame.AddParagraph();
            paragraph.AddTab();
            paragraph.AddText(consts.CurrentPage + " ");
            paragraph.AddPageField();
            paragraph.AddText(" " + consts.Pages + " ");
            paragraph.AddNumPagesField();
            paragraph.Format.LeftIndent = 0;

            /////

            frame = section.Footers.Primary.AddTextFrame();
            frame.Height = new Unit(12);
            frame.Width = 300;
            frame.RelativeVertical = RelativeVertical.Page;
            frame.WrapFormat.Style = WrapStyle.Through;
            frame.WrapFormat.DistanceLeft = -36;
            frame.WrapFormat.DistanceTop = -22;

            paragraph = frame.AddParagraph();
            paragraph.AddTab();
            paragraph.AddText("LANDSCAPE - " + Title + " - " + now.ToString(consts.DateTimeFormat, CultureInfo.InvariantCulture));
            paragraph.Format.LeftIndent = 0;

            return document;
        }

        public static Document ReportTemplateStandard( string ImageRoot, String Title, String Details)
        {
            DateTime now = DateTime.Now;
            Row row;
            Style style;
            Table table;
            Section section;
            TextFrame frame;
            Paragraph paragraph;
            Document document = new Document();
            MigraDoc.DocumentObjectModel.Shapes.Image img;

            style = document.Styles["Normal"];
            section = document.AddSection();
            style.Font.Size = 8;
            style.Font.Name = "Arial";

            /////////////////////////

            table = new Table();
            table.Borders.Width = 0;
            table.LeftPadding = 20;
            table.RightPadding = 20;
            table.TopPadding = 20;
            table.BottomPadding = 20;
            table.Rows.Alignment = RowAlignment.Center;

            table.AddColumn().Format.Alignment = ParagraphAlignment.Center;
            table.Columns[0].Width = 200;
            table.Columns[0].Format.Font.Size = 15;

            row = table.AddRow();
            img = row.Cells[0].AddParagraph().AddImage(ImageRoot);
            img.Width = 80;

            row = table.AddRow();
            paragraph = row.Cells[0].AddParagraph("LANDSCAPE - " + Title + "\n" + now.ToString(consts.DateTimeFormat, CultureInfo.InvariantCulture));

            row = table.AddRow();
            row.Format.Font.Size = 11;
            row.Cells[0].AddParagraph(Details);

            document.LastSection.Add(table);

            /////////////////////////////////////////

            section.AddPageBreak();
            section.PageSetup.Orientation = Orientation.Landscape;
            section.PageSetup.LeftMargin = 20;
            section.PageSetup.RightMargin = 20;
            section.PageSetup.TopMargin = 20;
            section.PageSetup.BottomMargin = 30;

            frame = section.Footers.Primary.AddTextFrame();
            frame.Height = new Unit(12);
            frame.Width = 150;
            frame.RelativeVertical = RelativeVertical.Page;
            frame.WrapFormat.Style = WrapStyle.Through;
            frame.WrapFormat.DistanceLeft = 710;
            frame.WrapFormat.DistanceTop = -22;

            paragraph = frame.AddParagraph();
            paragraph.AddTab();
            paragraph.AddText(consts.CurrentPage + " ");
            paragraph.AddPageField();
            paragraph.AddText(" " + consts.Pages + " ");
            paragraph.AddNumPagesField();
            paragraph.Format.LeftIndent = 0;

            /////

            frame = section.Footers.Primary.AddTextFrame();
            frame.Height = new Unit(12);
            frame.Width = 300;
            frame.RelativeVertical = RelativeVertical.Page;
            frame.WrapFormat.Style = WrapStyle.Through;
            frame.WrapFormat.DistanceLeft = -36;
            frame.WrapFormat.DistanceTop = -22;

            paragraph = frame.AddParagraph();
            paragraph.AddTab();
            paragraph.AddText("LANDSCAPE - " + Title + " - " + now.ToString(consts.DateTimeFormat, CultureInfo.InvariantCulture));
            paragraph.Format.LeftIndent = 0;

            return document;
        }
    }
}