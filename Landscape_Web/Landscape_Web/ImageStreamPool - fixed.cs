using System;
using System.Collections.Generic;
using System.Collections.Concurrent;
using System.Linq;
using System.Drawing;
using System.Drawing.Imaging;
using NReco.VideoConverter;
using System.Runtime.InteropServices;
using System.IO;
using System.Reflection;

using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;

using Landscape.DB.BLL;
using Landscape.DB.DML;
using Landscape.DB.DAL;

namespace Landscape.Web
{
    public class CamSource
    {
        public int DeviceID;
        public int Width;
        public int Height;
        public int FPS;
        public string URL;

        public CamSource(int deviceID)
        {
            DeviceID = deviceID;
        }
    }

    public class ImageStreamPool
    {
        class ImageSource
        {
            public int PID;
            public int DeviceID;
            public DateTime LastAlive;
            public ImageStream Stream;
            public NReco.VideoConverter.ConvertLiveMediaTask FFMpeg;
            public int FPS;

            public void SetAlive()
            {
                LastAlive = DateTime.Now;
            }

            public ImageSource()
            {

            }

            public ImageSource(int deviceID, ImageStream stream, NReco.VideoConverter.ConvertLiveMediaTask ffMpeg, int pID)
            {
                DeviceID = deviceID;
                Stream = stream;
                FFMpeg = ffMpeg;
                PID = pID;
                SetAlive();
            }
        }

        public static event EventHandler<FrameEvent> OnFrame;
        static ThreadTimer CheckClients = new ThreadTimer(1000);
        static ConcurrentDictionary<int, ImageSource> Streams = new ConcurrentDictionary<int, ImageSource>();

        static int clientTImeout = 10;
        static string ffmpegExe = "ffmpeg.exe";

        // uso la cartella log così ho l'accesso in scrittura per generare ffmpeg.exe
        static string ffmpegPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "log"); 

        static bool PidExists(int pid)
        {
            return Process.GetProcesses().Count(x => x.Id == pid) > 0;
        }

        public static List<Process> ActiveProcesses()
        {
            List<Process> procs = new List<Process>();

            string fullPath =  Path.Combine(ffmpegPath, ffmpegExe);

            try
            {
                procs = Process.GetProcesses().
                                Where(_ =>  _.ProcessName == "ffmpeg" && // evita eccezione di accesso negato
                                            _.MainModule.FileName == fullPath).ToList();

            }
            catch (Exception ex)
            {

            }

            return procs;
        }

        static void CheckProcesses()
        {
            try
            {
                List<int> procs = GetProcesses();
                List<Process> activeProcs = ActiveProcesses();

                foreach ( Process p in activeProcs)
                {
                    // processo attivo ma non è tra quelli gestiti, quindi lo termino

                    if (!procs.Contains(p.Id) &&
                        DateTime.Now.Subtract(p.StartTime).TotalSeconds > 2) // previene il kill prima che venga messo in lista
                    {
                        p.Kill();
                        Log.WriteInfo($"KILL ORPHAN FFMPEG PID = {p.Id}");
                    }
                }

            }
            catch (Exception ex)
            {

            }
        }

        static ImageStreamPool()
        {
            CheckClients.Elapsed += CheckClients_Elapsed;
            CheckClients.Start();
        }

        private static void CheckClients_Elapsed(object sender, EventArgs e)
        {
            ImageSource imgSource;

            GC.Collect(); // previene l'aumento eccessivo di memoria causato da LockBits

            foreach (int DeviceID in Streams.Keys.ToList())
            {
                if (Streams.TryGetValue(DeviceID, out imgSource))
                {
                    if (DateTime.Now.Subtract(imgSource.LastAlive).TotalSeconds > clientTImeout)
                        RemoveSource(DeviceID);
                }
            }

            CheckProcesses();
        }

        static void RemoveSource(int DeviceID)
        {
            try
            {
                ImageSource imgSource;

                if (Streams.TryGetValue(DeviceID, out imgSource))
                {
                    imgSource.Stream.Stop();
                    imgSource.Stream.Dispose();
                    imgSource.FFMpeg.Abort();
                    imgSource.FFMpeg = null;
                    Log.WriteInfo($"IMAGE SOURCE #{DeviceID} REMOVED");

                    Streams.TryRemove(DeviceID, out imgSource);
                }
            }
            catch(Exception e)
            {

            }
        }
        
        public static List<int> GetProcesses()
        {
            try
            {
                return Streams.Values.Select(_ => _.PID).ToList();
            }
            catch (Exception e)
            {
                return new List<int>();
            }
        }

        public static void SetClientAlive(int DeviceID)
        {
            ImageSource imgSource;

            try
            {
                if (Streams.TryGetValue(DeviceID, out imgSource))
                    imgSource.LastAlive = DateTime.Now;
            }
            catch (Exception e)
            {
            
            }
        }

        public static int GetFps(int DeviceID)
        {
            ImageSource imgSource;

            if (Streams.TryGetValue(DeviceID, out imgSource))
                return imgSource.FPS;
            else
                return 0;
        }

        static void SetFps(int DeviceID, int fps)
        {
            ImageSource imgSource;

            try
            {
                if (Streams.TryGetValue(DeviceID, out imgSource))
                    imgSource.FPS = fps;
            }
            catch (Exception e)
            {
            
            }
        }

        static public bool IsRegistered(int deviceID)
        {
            try
            {
                return Streams.ContainsKey(deviceID);
            }
            catch (Exception e)
            {
                return false;
            }
        }
       
        public static void Register(CamSource source, bool restart = false)
        {
            if (restart || !Streams.ContainsKey(source.DeviceID))
            {
                Process process;
                string rtspOpts = source.URL.Contains("rtsp:") ? "-rtsp_transport tcp" : "";
                ImageSource imageSource = new ImageSource();
                NReco.VideoConverter.ConvertLiveMediaTask ffMpeg;
                FFMpegConverter videoConv = new FFMpegConverter() { FFMpegToolPath = ffmpegPath/*, FFMpegProcessPriority = ProcessPriorityClass.High*/ };
                ImageStream stream = new ImageStream(source, PixelFormat.Format24bppRgb);

                videoConv.LogReceived += VideoConv_LogReceived;

                ffMpeg = videoConv.ConvertLiveMedia(
                                           source.URL,
                                           null, // autodetect live stream format
                                           stream,
                                           "rawvideo",
                                           new ConvertSettings()
                                           {
                                               CustomInputArgs = $"-flags low_delay -avioflags direct -r {source.FPS} {rtspOpts} -analyzeduration 0 -probesize 32 ", //-thread_queue_size 4096
                                               VideoFrameSize = $"{source.Width}x{source.Height}",
                                               CustomOutputArgs = "-pix_fmt bgr24 -vsync 1 -fflags nobuffer -fflags discardcorrupt -preset ultrafast -tune zerolatency -flags low_delay -flush_packets 1",
                                               VideoFrameRate = source.FPS
                                           });

                ffMpeg.Start();



                new Thread(() =>
                {
                    try
                    {
                        ffMpeg.Wait();
                    }
                    catch (Exception ex) // ffmpeg.exe si è chiuso
                    {
                        Log.WriteError($"FFMPEG ERROR #{source.DeviceID}: {ex.Message}");

                        videoConv.LogReceived -= VideoConv_LogReceived;
                        stream.OnFrameData -= Stream_OnFrameData;
                        ffMpeg = null;

                        // solo se non è andato in errore a seguito di RemoveSource
                        if (imageSource.FFMpeg != null)
                            Register(source, true);

                        //RemoveSource(source.DeviceID);
                    }

                }).Start();

                //NReco non fornisce il PID, quindi assumo che sia l'ultimo lanciato
                process = ActiveProcesses().OrderByDescending(_ => _.StartTime).FirstOrDefault();

                if (process == null)
                    return;

                // stream.OnFrame += Stream_OnFrame;
                stream.OnFrameData += Stream_OnFrameData;
                imageSource = new ImageSource(source.DeviceID, stream, ffMpeg, process.Id);
                Streams.AddOrUpdate(source.DeviceID, imageSource, (key, old) => imageSource);
                Log.WriteInfo($"IMAGE SOURCE #{source.DeviceID} ADDED");
            }
            else
            {
                Log.WriteInfo($"IMAGE SOURCE #{source.DeviceID} PRESENT");
            }
        }

        private static void VideoConv_LogReceived(object sender, FFMpegLogEventArgs e)
        {
            System.Diagnostics.Debug.WriteLine($"FFMPEG> {e.Data}");
        }

        //private static void Stream_OnFrameData(object sender, FrameEvent e)
        //{
        //    Bitmap frame = null;
        //    ImageStream stream = (ImageStream)sender;

        //    frame = new Bitmap(e.Source.Width, e.Source.Height, PixelFormat.Format24bppRgb);
        //    RawToBitmap(e.Data, ref frame);

        //    if (frame == null)
        //        return;

        //    if (OnFrame != null)
        //    {
        //        Task.Run(() => OnFrame(sender, new FrameEvent(e.Source, frame, null)));
        //        SetClientAlive(e.Source.DeviceID);
        //        SetFps(e.Source.DeviceID, stream.FPS);
        //    }
        //}

        private static void Stream_OnFrameData(object sender, FrameEvent e)
        {
            ImageStream stream = (ImageStream)sender;

            if (e.Data == null)
                return;

            if (OnFrame != null)
            {
                Task.Run(() => OnFrame(sender, new FrameEvent(e.Source, null, e.Data)));
                //OnFrame(sender, new FrameEvent(e.Source, null, e.Data);
                //SetClientAlive(e.Source.DeviceID);
               SetFps(e.Source.DeviceID, stream.FPS);
            }
        }

        private static int GetStride(int width, PixelFormat pxFormat)
        {
            int bitsPerPixel = ((int)pxFormat >> 8) & 0xFF;
            //Number of bits used to store the image data per line (only the valid data)
            int validBitsPerLine = width * bitsPerPixel;
            //4 bytes for every int32 (32 bits)
            int stride = ((validBitsPerLine + 31) / 32) * 4;
            return stride;
        }

        static public void RawToBitmap(byte[] data, ref Bitmap bmp)
        {
            try
            {
                BitmapData bmData = bmp.LockBits(new Rectangle(0, 0, bmp.Width, bmp.Height),
                                                    ImageLockMode.ReadWrite, bmp.PixelFormat);
                IntPtr pNative = bmData.Scan0;

                Marshal.Copy(data, 0, pNative, data.Length);
                bmp.UnlockBits(bmData);
                
            }
            catch(Exception e)
            {
                bmp = null;
            }
        }
    }
}