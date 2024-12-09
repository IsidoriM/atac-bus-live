using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

using ImageProcessor;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using Svg;


namespace Landscape.HistoricalDevicesData
{
    public class ImageProc
    {
        public static byte[] ImageToByteArray(System.Drawing.Image imageIn)
        {
            using (var ms = new MemoryStream())
            {
                imageIn.Save(ms, System.Drawing.Imaging.ImageFormat.Jpeg);
                return ms.ToArray();
            }
        }

        public static Image ResizeImage(Image img, int width, int height)
        {
            Bitmap b = new Bitmap(width, height);
            using (Graphics g = Graphics.FromImage((Image)b))
            {
               // g.CompositingMode = CompositingMode.SourceOver;
                //g.CompositingQuality = CompositingQuality.AssumeLinear;
                g.InterpolationMode = InterpolationMode.NearestNeighbor;
                //g.SmoothingMode = SmoothingMode.None;
                //g.PixelOffsetMode = PixelOffsetMode.None;

                g.DrawImage(img, 0, 0, width, height);
            }

            return (Image)b;
        }

        private static ImageCodecInfo GetEncoderInfo(String mimeType)
        {
            int j;
            ImageCodecInfo[] encoders;
            encoders = ImageCodecInfo.GetImageEncoders();
            for (j = 0; j < encoders.Length; ++j)
            {
                if (encoders[j].MimeType == mimeType)
                    return encoders[j];
            }
            return null;

        }

        public static byte[] Resize(byte[] image, int width, int height, int quality = 80, bool isSvg = false)
        {
            byte[] byteOut;
            Image imgSrc, imgOut;
            SvgDocument svg;
            EncoderParameters encoderParameters = new EncoderParameters(1);
            encoderParameters.Param[0] = new EncoderParameter(System.Drawing.Imaging.Encoder.Quality, quality);

            using (MemoryStream ms = new MemoryStream(image, 0, image.Length))
            {
                if (isSvg)
                {
                    svg = SvgDocument.Open<SvgDocument>(ms);
                    imgSrc = svg.Draw();
                }
                else
                {
                    imgSrc = Image.FromStream(ms, true);
                }
            }

            height = height == 0 ? imgSrc.Height / (imgSrc.Width / width) : height;

            imgOut = ResizeImage(imgSrc, width, height);

            using (MemoryStream ms = new MemoryStream())
            {
                imgOut.Save(ms, GetEncoderInfo("image/jpeg"), encoderParameters);
                byteOut = ms.ToArray();
            }

            return byteOut;
        }
    }
}