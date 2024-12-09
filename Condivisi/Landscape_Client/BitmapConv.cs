using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;

namespace ONE.Client
{
    public class BitmapConv
    {
        #region static fields
        static BinaryFormatter BinaryFormatter;
        #endregion

        #region static constructors
        static BitmapConv()
        {
            BinaryFormatter = new BinaryFormatter();
        }
        #endregion

        #region methods
        public static Bitmap ByteArrayToBitmap(byte[] bmp)
        {
            using (MemoryStream ms = new MemoryStream(bmp))
            {
                return (Bitmap)BinaryFormatter.Deserialize(ms);
            }
        }

        public static byte[] BitmapToByteArray(Bitmap bmp)
        {
            using (MemoryStream ms = new MemoryStream())
            {
                BinaryFormatter.Serialize(ms, bmp);
                return ms.GetBuffer();
            }
        }
        #endregion
    }
}
