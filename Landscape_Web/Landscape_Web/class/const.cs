using System;
using System.Collections.Generic;
using System.Drawing;
using MigraDoc.DocumentObjectModel.Shapes;
using System.Web;

namespace Landscape.Web
{
	public class consts
	{
        static LangFile langFile;
        static bool InitDone = false;

        public static String DateFormat = "dd/MM/yyyy";
        public static String DateTimeFormat = "dd/MM/yyyy HH:mm:ss";
        public static String SelectAllText = "tutti";
        public static String NotSetText = "non impostato";
        public static String YesText = "SI";
        public static String NoText = "NO";
        public static String CurrentPage = "Pagina";
        public static String Pages = "di";
        public static Color OneColor = ColorTranslator.FromHtml("#092f56");
        public static MigraDoc.DocumentObjectModel.Color OneMigraColor = Pdf.HexColorToMigraColor("#092f56");

        public static void Init(HttpApplicationState App)
        {
            if (InitDone)
                return;

            Dictionary<String, LangFile> langFiles = (Dictionary<String, LangFile>)App["LangFiles"];

            if (langFiles != null)
            {
                langFile = langFiles["const.cs"];
                DateFormat = langFile.Text("CONST", "DATE_FORMAT");
                DateTimeFormat = langFile.Text("CONST", "DATETIME_FORMAT");
                SelectAllText = langFile.Text("CONST", "SELECT_ALL_TEXT");
                NotSetText = langFile.Text("CONST", "NOT_SET_TEXT");
                YesText = langFile.Text("CONST", "YES_TEXT");
                NoText = langFile.Text("CONST", "NO_TEXT");
                CurrentPage = langFile.Text("CONST", "CURRENT_PAGE");
                Pages = langFile.Text("CONST", "PAGES");
                InitDone = true;
            }
        }
	}
}