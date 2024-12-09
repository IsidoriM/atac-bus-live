using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Web;

using MigraDoc.DocumentObjectModel;
using MigraDoc.DocumentObjectModel.Tables;
using NPOI.HSSF.UserModel;

namespace Landscape.Web
{

    public class ExportClass
    {

        public ExportClass()
        {

        }
        /// <summary>
        /// ritorna una lista di elementi formattata per essere usata nell header delle chiamate api al server
        /// </summary>
        /// <param name="paramers">dizionario dei parametri contriene degli standard nei value per riconoscere i tipi: _INT_ per gli interi, _DATE_ per le date </param>
        /// <returns></returns>
        public static List<string> GetParamList(Dictionary<string, string> paramers)
        {
            List<string> paramvalue = new List<string>();
            foreach (var item in paramers)
            {
                if (!string.IsNullOrEmpty(item.Value) && item.Value.Contains("_INT_")) paramvalue.Add(item.Value.Trim("_INT_".ToCharArray()));
                else if (!string.IsNullOrEmpty(item.Value) && item.Value.Contains("_DATE_")) paramvalue.Add(item.Value.Trim("_DATE_".ToCharArray()));
                else paramvalue.Add(item.Value);
            }

            return paramvalue;
        }
       /// <summary>
       /// crea un documento PDF con i dati inseriti
       /// </summary>
       /// <param name="Title"> Titolo del documento</param>
       /// <param name="Params"> dizionario di parametri che ha come chiave il nome del parametro da tradurre con il langfile e come valore il filto inserito</param>
       /// <param name="lbl"></param>
       /// <param name="nameValues">DIzioniario dei Valori la chiave è header della colonna , i valori sono le righe sottostanti</param>
       /// <param name="ImageRoot">posizione dell immagine </param>
       /// <returns></returns>
        public static Document ExportPDF(string Title, Dictionary<string, string> Params, LangFile lbl,Dictionary<string, List<string>> nameValues, string ImageRoot) 
        {
            Row Row;
            Table Table;
            Document Doc;

            String Details = "\n";

            foreach (var param in Params)
            {
                string[] namelbl = param.Key.Split('/');
                if (param.Value != null && param.Value.Contains("_INT_"))
                {
                    string temp = param.Value.Trim("_INT_".ToCharArray());
                    Details += string.Format("\n{0}: {1} ", lbl.Text(namelbl[0], namelbl[1]), ((temp == "0") ? consts.SelectAllText : temp));
                }
                else if (!string.IsNullOrEmpty(param.Value) && param.Value.Contains("_DATE_")) {
                    string temp = DateTime.ParseExact(param.Value.Trim("_DATE_".ToCharArray()), "MMddyyyyHHmmss", null).ToString("dd/MM/yyyy");
                    Details += string.Format("\n{0}: {1} ", lbl.Text(namelbl[0], namelbl[1]), (temp));
                }

                else
                    Details += string.Format("\n{0}: {1} ", lbl.Text(namelbl[0], namelbl[1]), ((string.IsNullOrEmpty(param.Value)) ? consts.SelectAllText : param.Value));
            }
            Doc = Pdf.ReportTemplateStandard(ImageRoot, Title, Details);
            //return Doc;

            Table = new Table();
            Table.Borders.Width = 0;
            Table.LeftPadding = 2;
            Table.RightPadding = 2;
            Table.TopPadding = 2;
            Table.BottomPadding = 2;

            MigraDoc.DocumentObjectModel.Color HeaderTextColor = new MigraDoc.DocumentObjectModel.Color(255, 255, 255);

            for (int i = 0; i < nameValues.Count; i++)
            {
                Table.AddColumn().Format.Alignment = ParagraphAlignment.Center;
                //Table.Columns[i].Width = 800 / Items.Count;
            }
            for (int i = 0; i < nameValues.Count; i++)
            {
                Table.Columns[i].Width = (Unit)(800 / nameValues.Count);
            }
            Row = Table.AddRow();
            Row.HeadingFormat = true;
            Row.Shading.Color = consts.OneMigraColor;
            Row.Format.Font.Color = HeaderTextColor;
            var names = nameValues.Keys.ToArray();

            for (int i = 0; i < nameValues.Count; i++)
            {
                Row.Cells[i].AddParagraph(names[i]);
            }
            try
            {
                for (int i = 0; i < nameValues.First().Value.Count; i++)
                {
                    Row = Table.AddRow();
                    int j = 0;
                    foreach (var item in nameValues)
                    {

                        Row.Cells[j].AddParagraph(item.Value[i] == null ? "": item.Value[i]) ;
                        j++;
                    }
                }
            }
            catch(Exception ex)
            {

            }
            Doc.LastSection.Add(Table);
            return Doc;
        }

        /// <summary>
        /// ritorna un documento CSV con i dati inseriti
        /// </summary>
        /// <param name="Title"> Titolo del documento</param>
        /// <param name="Params"> dizionario di parametri che ha come chiave il nome del parametro da tradurre con il langfile e come valore il filto inserito</param>
        /// <param name="lbl"></param>
        /// <param name="nameValues">DIzioniario dei Valori la chiave è header della colonna , i valori sono le righe sottostanti</param>
        /// <param name="ImageRoot">posizione dell immagine </param>
        /// <returns></returns>
        public static void ExportCSV(string Title,  Dictionary<string, List<string>> nameValues, System.Web.UI.Page Page) 
        {
            int TotalCount = 0;
            StringBuilder builder = new StringBuilder();
            List<string> columnNames = new List<string>();
            List<string> rows = new List<string>();

            foreach (var name in nameValues)
            {
                columnNames.Add(name.Key);

            }

            builder.Append(string.Join(";", columnNames.ToArray())).Append("\n");

            for (int i = 0; i < nameValues.First().Value.Count; i++)
            {
                List<string> currentRow = new List<string>();
                // currentRow.Add(((DateTime)item.StatusHistoryDate).ToString(consts.DateTimeFormat, CultureInfo.InvariantCulture));


                
                foreach (var item in nameValues)
                {
                    currentRow.Add(item.Value[i]);

                }


                rows.Add(string.Join(";", currentRow.ToArray()));
            }

            builder.Append(string.Join("\n", rows.ToArray()));

            Page.Response.Clear();
            Page.Response.ContentType = "text/csv";
            Page.Response.AddHeader("Content-Disposition", "attachment;filename=" + Title + "_" + DateTime.Now.ToString("dd/MM/yyyy_hh:mm:ss") + ".csv");
            Page.Response.Write(builder.ToString());
            Page.Response.End();
        }

        /// <summary>
        /// ritorna un documento XLS con i dati inseriti
        /// </summary>
        /// <param name="Title"> Titolo del documento</param>
        /// <param name="Params"> dizionario di parametri che ha come chiave il nome del parametro da tradurre con il langfile e come valore il filto inserito</param>
        /// <param name="lbl"></param>
        /// <param name="nameValues">DIzioniario dei Valori la chiave è header della colonna , i valori sono le righe sottostanti</param>
        /// <param name="ImageRoot">posizione dell immagine </param>
        /// <returns></returns>
        public static void ExportXLS(string Title, Dictionary<string, List<string>> nameValues, System.Web.UI.Page Page) 
        {
            var wb = new HSSFWorkbook();
            var sheet = wb.CreateSheet(Title);

            var rowIndex = 0;
            var row = sheet.CreateRow(rowIndex);


            int i = 0;
            foreach (var name in nameValues)
            {
                row.CreateCell(i).SetCellValue(name.Key);
                i++;
            }


            for (i = 0; i < nameValues.First().Value.Count; i++)
            {
                rowIndex++;
                var dataRow = sheet.CreateRow(rowIndex);
                int j = 0;
                foreach (var item in nameValues)
                {
                    
                    dataRow.CreateCell(j).SetCellValue(item.Value[i]);
                    j++;
                }
            }
            MemoryStream ms = new MemoryStream();
            wb.Write(ms);
            byte[] contenuto = ms.ToArray();

            Page.Response.Clear();
            Page.Response.ContentType = "application/vnd.ms-excel";
            Page.Response.AddHeader("Content-Disposition", "attachment;filename=" + Title + "_" + DateTime.Now.ToString("dd/MM/yyyy_hh:mm:ss") + ".xls");
            Page.Response.BinaryWrite(contenuto);
            Page.Response.End();
        }
    }
    }
