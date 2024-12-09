using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using System.Threading;

namespace Landscape.Web
{
    public class FrameEvent
    {
        public CamSource Source;
        public Image Frame;
        public byte[] Data;

        public FrameEvent(CamSource camSource, Image frame, byte[] data)
        {
            Source = camSource;
            Frame = frame;
            Data = data;
        }
    }

    public class ImageStream : System.IO.Stream {

        CamSource Source;
        public event EventHandler<FrameEvent> OnFrame;
        public event EventHandler<FrameEvent> OnFrameData;

        long _length = 0;

        byte[] bitmapBuf;
        int bitmapBufPos = 0;
        int stride;
        PixelFormat pxFormat;
        ThreadTimer fpsTimer;
        public object WriteAccess = new object();

        public int FPS;

        public void Stop()
        {
            fpsTimer.Stop();
        }

        public ImageStream(CamSource source, PixelFormat pxFormat) {
            this.Source = source;
            this.pxFormat = pxFormat;
            stride = GetStride(source.Width, pxFormat);

            bitmapBuf = new byte[source.Height * stride];

            fpsTimer = new ThreadTimer(1000);
            fpsTimer.Elapsed += FpsTimer_Elapsed;
            fpsTimer.Start();
            // System.Diagnostics.Debug.WriteLine("Buf len {0} ", bitmapBuf.Length);
        }

        private void FpsTimer_Elapsed(object sender, EventArgs e)
        {
            System.Diagnostics.Debug.WriteLine($"                                                                         FFMPEG FPS {fpsCount}");
           // System.Diagnostics.Debug.WriteLine($"                                                                       writeCount = {writeCount}");
            FPS = fpsCount;
            fpsCount = 0;
            writeCount = 0;
        }

        int fpsCount;

        private int GetStride(int width, PixelFormat pxFormat) {
            int bitsPerPixel = ((int)pxFormat >> 8) & 0xFF;
            //Number of bits used to store the image data per line (only the valid data)
            int validBitsPerLine = width * bitsPerPixel;
            //4 bytes for every int32 (32 bits)
            int stride = ((validBitsPerLine + 31) / 32) * 4;
            return stride;
        }

        public override bool CanRead {
            get { return false; }
        }

        public override bool CanSeek {
            get { return false; }
        }

        public override bool CanWrite {
            get { return true; }
        }

        public override int WriteTimeout { get => base.WriteTimeout; set => base.WriteTimeout = value; }

        public override void Flush() {

        }

        public override long Length {
            get { return _length; }
        }

        public override long Position {
            get {
                return _length;
            }
            set {
                throw new NotImplementedException();
            }
        }

        public override int Read(byte[] buffer, int offset, int count) {
            throw new NotImplementedException();
        }

        public override long Seek(long offset, SeekOrigin origin) {
            throw new NotImplementedException();
        }

        public override void SetLength(long value) {
            throw new NotImplementedException();
        }

        public static T CloneObject<T>(T source)
        {
            if (!typeof(T).IsSerializable)
            {
                throw new ArgumentException("The type must be serializable.", "source");
            }

            // Don't serialize a null object, simply return the default for that object
            if (Object.ReferenceEquals(source, null))
            {
                return default(T);
            }

            IFormatter formatter = new BinaryFormatter();
            System.IO.Stream stream = new MemoryStream();
            using (stream)
            {
                formatter.Serialize(stream, source);
                stream.Seek(0, SeekOrigin.Begin);
                return (T)formatter.Deserialize(stream);
            }
        }

        Bitmap CloneBitmap(Bitmap source)
        {
            Bitmap copy = new Bitmap(source.Width, source.Height);
            using (Graphics graphics = Graphics.FromImage(copy))
            {
                Rectangle imageRectangle = new Rectangle(0, 0, copy.Width, copy.Height);
                graphics.DrawImage(source, imageRectangle, imageRectangle, GraphicsUnit.Pixel);
            }

            return copy;
        }

        Bitmap GetFrame(byte[] buffer)
        {
            Bitmap bmp = null;
            GCHandle handle = GCHandle.Alloc(buffer, GCHandleType.Pinned);

            try
            {
                bmp = new Bitmap(Source.Width, Source.Height, stride, pxFormat, handle.AddrOfPinnedObject());

                if (OnFrame != null)
                {
                    //    OnFrame(this, new Bitmap(bmp));
                    OnFrame(this, new FrameEvent(Source, bmp, null));
                }

            }
            catch (Exception e)
            {

            }
            finally
            {
                handle.Free();
            }

            return bmp;
        }

        void FrameCopy(byte[] srcBuffer)
        {
            byte[] copy = new byte[srcBuffer.Length];
            Buffer.BlockCopy(srcBuffer, 0, copy, 0, srcBuffer.Length);

           // GetFrame(copy);

          //  if (OnFrameData != null)
            //    Task.Run(() => OnFrameData(this, new FrameEvent(DeviceID, null, copy)));

             OnFrameData(this, new FrameEvent(Source, null, copy));

        }
      
        int writeCount = 0;

        public override void Write(byte[] buffer, int offset, int count)
        {
            //System.Diagnostics.Debug.WriteLine("Write {0}", count);
            while (count > 0)
            {
                var copyLen = bitmapBuf.Length - bitmapBufPos;

                if (count < copyLen)
                    copyLen = count;

                Buffer.BlockCopy(buffer, offset, bitmapBuf, bitmapBufPos, copyLen);

                    bitmapBufPos += copyLen;

                _length += copyLen;
                offset += copyLen;
                count -= copyLen;

                if (bitmapBufPos == bitmapBuf.Length)
                {
                    //if (OnFrameData != null)
                    //     OnFrameData(this, new FrameEvent(Source, null, bitmapBuf));

                    FrameCopy(bitmapBuf);

                    fpsCount++;
                    bitmapBufPos = 0;
                }
            }
            writeCount++;
        }

    }
}
