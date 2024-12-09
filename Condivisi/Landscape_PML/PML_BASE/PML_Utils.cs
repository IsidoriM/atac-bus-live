
using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml.Serialization;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;

namespace Landscape.PML
{
    public class PML_Utils
    {
        static Object ConsoleLock = new object();

        public static T Serialize<T>(String xml)
        {
            var serializer = new XmlSerializer(typeof(T));
            return (T)serializer.Deserialize(new StringReader(xml));
        }

        public static T Deserialize<T>(String xml)
        {
            T result;
            XmlSerializer ser = new XmlSerializer(typeof(T));
            using (TextReader tr = new StringReader(xml))
            {
                result = (T)ser.Deserialize(tr);
            }
            return result;
        }

        public static void WriteTextColor(string text, ConsoleColor color)
        {
            lock (ConsoleLock)
            {
                Console.BackgroundColor = color;
                Console.ForegroundColor = ConsoleColor.Black;
                Console.WriteLine(text);
                Console.ResetColor();
            }
        }

        public static void WriteAlertText(string text)
        {
            lock (ConsoleLock)
            {
                Console.BackgroundColor = ConsoleColor.Red;
                Console.ForegroundColor = ConsoleColor.Black;
                Console.WriteLine(text);
                Console.ResetColor();
            }
        }

        public static void WriteSuccessText(string text)
        {
            lock (ConsoleLock)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine(text);
                Console.ResetColor();
            }
        }

        public static void WriteInfoText(string text)
        {
            lock (ConsoleLock)
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine(text);
                Console.ResetColor();
            }
        }

        public static void WriteInfo2Text(string text)
        {
            lock (ConsoleLock)
            {
                Console.ForegroundColor = ConsoleColor.Gray;
                Console.WriteLine(text);
                Console.ResetColor();
            }
        }

        public static void WriteErrorText(string text)
        {
            lock (ConsoleLock)
            {
                Console.BackgroundColor = ConsoleColor.Magenta;
                Console.ForegroundColor = ConsoleColor.Black;
                Console.WriteLine(text);
                Console.ResetColor();
            }
        }
    }

    // classe per la serializzazione / deserializzazione di DualKey (usata da StoredData)
    public class DualKeyTypeConverter : TypeConverter
    {
        public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
        {
            return sourceType == typeof(string) || base.CanConvertFrom(context, sourceType);
        }

        public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
        {
            return destinationType == typeof(string) || base.CanConvertTo(context, destinationType);
        }

        public override object ConvertFrom(ITypeDescriptorContext context, System.Globalization.CultureInfo culture, object value)
        {
            if (value is string)
            {
                string[] parts = ((string)value).Split(',');

                if (parts.Length == 2 && int.TryParse(parts[0], out int key1) && int.TryParse(parts[1], out int key2))
                    return new DualKey(key1, key2);
            }

            return base.ConvertFrom(context, culture, value);
        }

        public override object ConvertTo(ITypeDescriptorContext context, System.Globalization.CultureInfo culture, object value, Type destinationType)
        {
            if (destinationType == typeof(string))
            {
                DualKey dualKey = (DualKey)value;
                return $"{dualKey.Key1},{dualKey.Key2}";
            }

            return base.ConvertTo(context, culture, value, destinationType);
        }
    }

    [TypeConverter(typeof(DualKeyTypeConverter))]
    public class DualKey : IEquatable<DualKey>
    {
        public int? Key1 { get; set; }
        public int? Key2 { get; set; }

        public DualKey(int? Key1, int? Key2)
        {
            this.Key1 = Key1;
            this.Key2 = Key2;
        }

        public override int GetHashCode()
        {
            return Key1.GetHashCode() ^ Key2.GetHashCode();
        }

        public bool Equals(DualKey obj)
        {
            return (this.Key1.Equals(obj.Key1) && this.Key2.Equals(obj.Key2));
        }
    }
}
