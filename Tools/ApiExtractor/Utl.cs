using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ApiExtractor
{
    public static class Utl
    {
        
        public static Image Resize(this Image img, int width, int height)
        {
            Bitmap bmp = new Bitmap(width, height);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                g.DrawImage(img, 0, 0, width, height);
            }
            return bmp;
        }
        
        public static bool ContainsAtEnd(this string source, string value)
        {
            if (string.IsNullOrEmpty(source) || string.IsNullOrEmpty(value))
                return false;

            return source.EndsWith(value);
        }

        public static List<string> GetControllerFiles(this string percorsoIniziale)
        {
            if (string.IsNullOrWhiteSpace(percorsoIniziale) || !Directory.Exists(percorsoIniziale))
            {
                throw new ArgumentException("Il percorso specificato non è valido.");
            }

            var fileFounds = Directory
                .EnumerateFiles(percorsoIniziale, "*.cs", SearchOption.AllDirectories)
                .Where(file => Path.GetFileName(file).Contains("Controller"))
                .OrderBy(_ => _)
                .ToList();

            return fileFounds;
        }

        public static List<string> GetAspxFiles(this string percorsoIniziale)
        {
            if (string.IsNullOrWhiteSpace(percorsoIniziale) || !Directory.Exists(percorsoIniziale))
            {
                throw new ArgumentException("Il percorso specificato non è valido.");
            }

            var nomiFileUnici = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var fileFounds = new List<string>();

            foreach (var file in Directory.EnumerateFiles(percorsoIniziale, "*.aspx", SearchOption.AllDirectories))
            {
                var nomeFile = Path.GetFileName(file);

                // Esclude file .aspx.cs e file con nomi già presenti
                if (!nomeFile.Contains(".cs") && nomiFileUnici.Add(nomeFile))
                {
                    fileFounds.Add(file);
                }
            }

            return fileFounds.OrderBy(f => f).ToList();
        }
        
        public static List<string> ApiList(this string controllerPath)
        {
            if (!File.Exists(controllerPath))
                throw new FileNotFoundException("File non trovato.", controllerPath);

            var content = File.ReadAllText(controllerPath);

            // Regex per trovare metodi che restituiscono HttpResponseMessage
            //var regex = new Regex(@"\bHttpResponseMessage\s+(\w+)\s*\(", RegexOptions.Compiled);

            var regex = new Regex(@"\b(?:Task<)?HttpResponseMessage>?\s+(\w+)\s*\(", RegexOptions.Compiled);

            var result = new List<string>();
            foreach (Match match in regex.Matches(content))
            {
                if (match.Groups.Count > 1)
                {
                    result.Add(match.Groups[1].Value);
                }
            }

            return result.OrderBy(_ => _).ToList();
        }


    }
}
