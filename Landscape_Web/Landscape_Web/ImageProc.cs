using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;

using TurboJpegWrapper;
using AForge;
using AForge.Imaging;
using AForge.Imaging.Filters;
using Landscape.Client;

namespace Landscape.Web
{
    public static class ImageProc
    {
        static ImageCodecInfo JpgEncoder = GetEncoder(ImageFormat.Jpeg);
        static System.Drawing.Imaging.Encoder QualityEncoder = System.Drawing.Imaging.Encoder.Quality;

        static ImageCodecInfo GetEncoder(ImageFormat format)
        {
            ImageCodecInfo[] codecs = ImageCodecInfo.GetImageEncoders();
            foreach (ImageCodecInfo codec in codecs)
            {
                if (codec.FormatID == format.Guid)
                {
                    return codec;
                }
            }
            return null;
        }

        public static System.Drawing.Image ResizeImage(System.Drawing.Image image, int width, int height, string text)
        {
            Bitmap result = new Bitmap(width, height);
            result.SetResolution(image.HorizontalResolution, image.VerticalResolution);

            using (Graphics graphics = Graphics.FromImage(result))
            {
                graphics.CompositingQuality = System.Drawing.Drawing2D.CompositingQuality.HighSpeed;
                graphics.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.NearestNeighbor;
                graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighSpeed;

                graphics.DrawImage(image, 0, 0, result.Width, result.Height);
                //graphics.DrawString(text, new Font("Arial", 20), Brushes.Yellow, new PointF(10f, 10f));
                //graphics.Save();
            }

            return result;
        }

        public static byte[] ImageToJpeg(System.Drawing.Image bmp, long quality, int width, int height)
        {
            try
            {
                byte[] result = null;
                EncoderParameters encParams = new EncoderParameters(1);
                encParams.Param[0] = new EncoderParameter(QualityEncoder, quality);

                if (width != bmp.Width || height != bmp.Height)
                    bmp = ResizeImage(bmp, width, height, $"{width}x{height} | Q={quality}");

                using (MemoryStream stream = new MemoryStream())
                {
                    bmp.Save(stream, JpgEncoder, encParams);
                    result = stream.ToArray();
                }
                //Thread.Sleep(150);
                return result;
            }
            catch (Exception e)
            {
                return null;
            }
        }

        static int getStride(int width, int bpp)
        {
            int stride = width * bpp;
            stride += 31;
            stride /= 32;
            stride *= 4;
            return stride;
        }

        static object lockObj = new object();

        public static byte[] ScaleBitmap(byte[] src, int width, int height, int newWidth, int newHeight, int Quality)
        {
            try
            {
                if (src == null || src.Length < 10000)
                    return null;

                byte[] scaled;
                UnmanagedImage img;
                UnmanagedImage resized;
                IntPtr ptr = new IntPtr(0);

               // ResizeBilinear filter = new ResizeBilinear(newWidth, newHeight);
                ResizeNearestNeighbor filter = new ResizeNearestNeighbor(newWidth, newHeight);
                // ResizeBicubic filter = new ResizeBicubic(newWidth, newHeight);

                int stride = getStride(width, 24);

                unsafe {

                    fixed (byte* p = src) { ptr = (IntPtr)p; }

                    if (ptr == null)
                        return null;

                    img = new UnmanagedImage(ptr, width, height, stride, PixelFormat.Format24bppRgb);

                    if (width != newWidth || height != newHeight)
                        img = filter.Apply(img);

                    TJCompressor tc = new TJCompressor();
                    scaled = tc.Compress(img.ImageData, img.Stride, newWidth, newHeight, TJPixelFormats.TJPF_BGR, TJSubsamplingOptions.TJSAMP_420, Quality, TJFlags.FASTDCT | TJFlags.FASTUPSAMPLE);
                    img.Dispose();
                    tc.Dispose();
                }
               
                return scaled;
            }
            catch (Exception e)
            {
                Log.WriteError("ImageProc.ScaleBitmap: " + e.Message);
                return null;
            }
        }

    }
}
