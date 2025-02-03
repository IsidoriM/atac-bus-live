using System;
using System.Collections.Generic;
using System.Collections.Concurrent;
using System.IO;
using System.Net;
using System.Linq;
using System.Web;
using System.Web.SessionState;
using System.Threading;
using System.Threading.Tasks;
using Landscape.DB.DML;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.Text;
using System.Reflection;
using System.Globalization;
using Landscape.Client;

namespace Landscape.Web
{
    public class FixedSizedQueue<T> : Queue<T>
    {
      //  private readonly object syncObject = new object();

        public int Size { get; set; }
        public bool Started { get; set; }

        public FixedSizedQueue(int size)
        {
            Size = size;
        }

        public new void Clear()
        {
            base.Clear();
            Started = true;
        }

        public new void Enqueue(T obj)
        {
            base.Enqueue(obj);
           // lock (syncObject)
            {
                while (base.Count > Size)
                {
                    T outObj;
                    outObj = base.Dequeue();
                }
            }
        }
    }

    public class Video : IHttpHandler, IReadOnlySessionState
    {
        HttpContext ctx;
        DateTime? firstFrameDate = null;
        Bitmap OfflineFrame;
        bool camOnline = false;
        bool isActive = true;
        
        ThreadTimer /*writeTimer,*/ clientFpsTimer;
        Timer writeTimer; // timer con precisione maggiore
        
        FixedSizedQueue<FrameEvent> events;

        int clientFps;
        long quality;
        int maxDelay;

        int DeviceID = -1;
        string StreamClientID = "";
        string streamInfo = "";

        CamSource camSource;

        int scale;
        int minScale = 1;  //1
        int maxScale = 6; //5     oltre 6 il tempo per il resize aumenta troppo
        int startScale = 3;//3

        int addClientQuality = 5;
        int startClientQuality = 40;
        int minClientQuality = 20;
        int middleClientQuality = 40;
        int maxClientQuality = 80;
        int queueSize = 5;

        static int packetSize = 80000;
        static byte[] packet = new byte[packetSize];
        double maxBandUsage = 0.7;

        long lastFrameTime;
        long lastFrameWriteTime;
        long lastFrameEncTime;
        int lastFrameSize;
        object lockObj = new object();

        int lastClientFps;
        List<int> fpsList = new List<int>();
        List<int> writeTimeList = new List<int>();
        List<int> encTimeList = new List<int>();
        List<int> frameTimeList = new List<int>();

        void InitSettings()
        {
            try
            {
                minScale = (int)VideoManager.Settings("minScale");
                maxScale = (int)VideoManager.Settings("maxScale");
                startScale = (int)VideoManager.Settings("startScale");

                addClientQuality = (int)VideoManager.Settings("addClientQuality");
                startClientQuality = (int)VideoManager.Settings("startClientQuality");
                minClientQuality = (int)VideoManager.Settings("minClientQuality");
                middleClientQuality = (int)VideoManager.Settings("middleClientQuality");
                maxClientQuality = (int)VideoManager.Settings("maxClientQuality");

                queueSize = (int)VideoManager.Settings("queueSize");
                packetSize = (int)VideoManager.Settings("packetSize");
                maxBandUsage = VideoManager.Settings("maxBandUsage");
            }
            catch (Exception e)
            {
                Log.WriteError($"Video.ashx.{MethodBase.GetCurrentMethod()}: {e.Message}");
            }
        }

        CamSource GetCamSource(int deviceID)
        {
            CamSource result = null;

            try
            {
                int widthAttribID = int.Parse(ctx.Application["CamWidthAttribID"].ToString());
                int heightAttribID = int.Parse(ctx.Application["CamHeightAttribID"].ToString());
                int fpsAttribID = int.Parse(ctx.Application["CamFpsAttribID"].ToString());
                int urlAttribID = int.Parse(ctx.Application["CamUrlAttribID"].ToString());

                int userAttribID = int.Parse(ctx.Application["CamUsernameAttribID"].ToString());
                int pwdAttribID = int.Parse(ctx.Application["CamPasswordAttribID"].ToString());

                // utlizzo l'istanza dell'utente loggato nella piattaforma
                // così verifico che l'utente abbia il diritto di accedere al dispositivo
                string ClientID = ((SessionVariables)ctx.Session["VARS"]).ClientID;


                List<StatusAttrib> attribs = Glb.Api(ClientID).GetList("Status",
                                            "StatusAttribGet",
                                            new StatusAttribParam() { DeviceID = deviceID })
                                            .Result.ToObject<List<StatusAttrib>>();

                result = new CamSource(DeviceID);
                result.Width = attribs.First(_ => _.AttribID == widthAttribID).StatusValueInteger;
                result.Height = attribs.First(_ => _.AttribID == heightAttribID).StatusValueInteger;
                result.FPS = attribs.First(_ => _.AttribID == fpsAttribID).StatusValueInteger;
                result.URL = attribs.First(_ => _.AttribID == urlAttribID).StatusValueVarchar;

                string user = attribs.First(_ => _.AttribID == userAttribID).StatusValueVarchar;
                string pwd = attribs.First(_ => _.AttribID == pwdAttribID).StatusValueVarchar;


                if (user != "" && pwd != "" && !result.URL.Contains("@"))
                {
                    Uri uri = new Uri(result.URL);
                    result.URL = result.URL.Replace(uri.Host, $"{user}:{pwd}@{uri.Host}");
                    
                }

                return result;

            }
            catch (Exception e)
            {
                Log.WriteError($"Video.ashx.{MethodBase.GetCurrentMethod()}: {e.Message}");
            }

            return result;

        }

        void Init()
        {
            InitSettings();
            camSource = GetCamSource(DeviceID);

            if (camSource == null)
                return;

           
            quality = startClientQuality;
            scale = startScale;
            OfflineFrame = new Bitmap(ctx.Server.MapPath("img\\camOffline.jpg"));
            events = new FixedSizedQueue<FrameEvent>(queueSize);

            MjpegInit();

            clientFpsTimer = new ThreadTimer(1000);
            clientFpsTimer.Elapsed += ClientFpsTimer_Elapsed;

            maxDelay = (int)(1000 / camSource.FPS);

            writeTimer = new Timer();
            writeTimer.Period = (int)maxDelay;
            writeTimer.Resolution = 0;
            writeTimer.Mode = TimerMode.Periodic;
            writeTimer.Tick += WriteTimer_Tick;

            Log.WriteInfo($"INIT Video.ashx DeviceID = {DeviceID}");

        }

        private void WriteTimer_Tick(object sender, EventArgs e)
        {
            Write();
        }

        void Start()
        {
            Log.WriteInfo($"STARTING Video.ashx DeviceID = {DeviceID}");
            
            WriteImage(ImageProc.ImageToJpeg(OfflineFrame, quality, camSource.Width / scale, camSource.Height / scale));
            clientFpsTimer.Start();

            ImageStreamPool.Register(camSource);
            
            ImageStreamPool.OnFrame += ImageStreamPool_OnFrame;
            writeTimer.Start();

            while (isActive && ImageStreamPool.IsRegistered(DeviceID))
                Thread.Sleep(1000);

            Log.WriteInfo($"CLOSING Video.ashx DeviceID = {DeviceID}");
            ImageStreamPool.OnFrame -= ImageStreamPool_OnFrame;
            clientFpsTimer.Stop();
            //writeTimer.Stop();
        }


        private void ImageStreamPool_OnFrame(object sender, FrameEvent e)
        {
            if (e.Source.DeviceID != DeviceID)
                return;

            if(firstFrameDate == null)
                firstFrameDate = DateTime.UtcNow;

            events.Enqueue(e);

        }

        //private void ImageStreamPool_OnFrame(object sender, FrameEvent e)
        //{
        //    if (e.Source.DeviceID != DeviceID)
        //        return;

        //    StreamFrame(e.Data);
        //}

        public void ProcessRequest(HttpContext context)
        {
            double delay;
            ctx = context;
            //sotto i 100k la stima è inattendibile
            double connectionKbps;

            ctx.Response.BufferOutput = false;

            // la richiesta contiene il "client id"
            if (!ctx.Request.QueryString.AllKeys.Contains("c"))
                return;

            StreamClientID = ctx.Request.QueryString["c"].ToString();

            if (ctx.Request.QueryString.AllKeys.Contains("b"))
            {
                if (!VideoManager.ContainsClient(StreamClientID))
                    return;

                string delayStr = ctx.Request.QueryString["b"].ToString().Replace("_",".");

                delay = double.Parse(delayStr, System.Globalization.CultureInfo.InvariantCulture);

                if (delay == 0)
                {
                    ctx.Response.BinaryWrite(packet);
                    return;
                }
                else
                {
                    delay = delay / 1000;
                    connectionKbps = (((packetSize / 1000) / delay)) * 8;
                    //connectionKbps *= 1.5;

                    //double sentKb = (packetSize / 1000) * 8;
                    //connectionKbps = (sentKb / (delay / 1000));
                    VideoManager.SetQuality(StreamClientID, connectionKbps);
                }
            }

            if (ctx.Request.QueryString.AllKeys.Contains("id"))
            {
                VideoManager.AddClient(StreamClientID, this);

                DeviceID = int.Parse(ctx.Request.QueryString["id"].ToString());
                Init();

                if (camSource != null)
                    Start();
            }
            else // non contiene il DeviceID da streammare, quindi è una richiesta di info su un client
            {
                ctx.Response.Write(VideoManager.GetInfo(StreamClientID));
            }
        }

        private void ClientFpsTimer_Elapsed(object sender, EventArgs e)
        {
            try
            {
                lastClientFps = clientFps;
                clientFps = 0;
                fpsList.Add(lastClientFps);
                ImageStreamPool.SetClientAlive(camSource.DeviceID);
                VideoManager.SetAlive(StreamClientID);

                // a volte la coda si riempie subito dopo l'avvio, quindi dopo qualche secondo la svuoto
                if (firstFrameDate != null && !events.Started &&
                    DateTime.UtcNow.Subtract((DateTime)firstFrameDate).TotalMilliseconds > 5000)
                    events.Clear();
            }
            catch (Exception ex)
            {

            }
        }

        string Speed(double kbps)
        {
            if (kbps >= 1000)
                return $"{(kbps / 1000):0.00} Mbps";
            else
                return $"{kbps:0.00} Kbps";
        }

        public string GetStreamInfo()
        {
            return streamInfo;
        }

        List<double> kbpsList = new List<double>();
        DateTime lastSlow = DateTime.MinValue;

        public void SetQuality(double connectionKbps)
        {
            double bandUsage;
            int kbps, fps, acquiredFPS, writeTime = -1, encTime = -1, frameTime = -1;

            if (!VideoManager.ContainsClient(StreamClientID))
                return;

            if (fpsList.Count < 1)
                return;

            kbps = ((lastFrameSize * camSource.FPS) / 1000) * 8;

            fps = fpsList.Min();
            fpsList = new List<int>();

            if (writeTimeList.Count > 0)
            {
                writeTime = writeTimeList.Max();
                writeTimeList = new List<int>();
            }

            if (encTimeList.Count > 0)
            {
                encTime = encTimeList.Max();
                encTimeList = new List<int>();
            }

            if (frameTimeList.Count > 0)
            {
                frameTime = frameTimeList.Max();
                frameTimeList = new List<int>();
            }

            acquiredFPS = ImageStreamPool.GetFps(DeviceID);
            acquiredFPS = Math.Max(acquiredFPS, 10);

            streamInfo = $"FPS:{fps}/{acquiredFPS}   SCALE:1/{scale}   QUALITY:{quality}   WRITE:{frameTime}/{maxDelay}   QUEUE:{events.Count}/{events.Size}   {Speed(kbps)}";
            System.Diagnostics.Debug.WriteLine(streamInfo);

            bandUsage = kbps / connectionKbps;


            if (DateTime.Now.Subtract(lastSlow).TotalMilliseconds < 5000)
                return;

            if (camOnline)
            {
                if (frameTime >= (double)maxDelay*maxBandUsage /*|| fps < ((double)acquiredFPS * 0.8)*/)
                {
                    if (quality > minClientQuality)
                    {
                        quality = Math.Max(quality-(addClientQuality*4), minClientQuality);
                        System.Diagnostics.Debug.WriteLine($"-QUALITY = {quality}");
                    }
                    else if (quality <= minClientQuality && scale < maxScale)
                    {
                        scale++;
                        quality = middleClientQuality;
                        System.Diagnostics.Debug.WriteLine($"+SCALE = {scale}");
                    }
                }
                else
                {
                    if (quality < maxClientQuality)
                    {
                        quality += addClientQuality;
                        System.Diagnostics.Debug.WriteLine($"+QUALITY = {quality}");
                    }
                    else if (quality >= maxClientQuality && scale > minScale)
                    {
                        scale--;
                        quality = middleClientQuality;
                        System.Diagnostics.Debug.WriteLine($"-SCALE = {scale}");
                    }
                }
            }
        }

        void StreamFrame(byte[] frame)
        {
            Stopwatch w = new Stopwatch();
            Byte[] output;

            if (frame != null)
            {
                w.Start();
                output = ImageProc.ScaleBitmap(frame, camSource.Width, camSource.Height, camSource.Width / scale, camSource.Height / scale, (int)quality);

                if (output == null)
                    return;

                lastFrameEncTime = w.ElapsedMilliseconds;

                w = new Stopwatch();
                w.Start();

                WriteImage(output);
                lastFrameSize = output.Length;
                lastFrameWriteTime = w.ElapsedMilliseconds;

                lastFrameTime = lastFrameWriteTime;
                writeTimeList.Add((int)lastFrameTime);
                encTimeList.Add((int)lastFrameEncTime);

                frameTimeList.Add((int)(lastFrameEncTime+ lastFrameWriteTime));

                clientFps++;
            }
            else
            {
                output = ImageProc.ImageToJpeg(OfflineFrame, quality, camSource.Width / scale, camSource.Height / scale);
                lastFrameSize = output.Length;
                WriteImage(output);
            }
        }


        bool priority = false;

        void Write()
        {
            //if (!priority)
            //{
            //    Process prc = Process.GetCurrentProcess();
            //    prc.PriorityClass = ProcessPriorityClass.RealTime;
            //    //Thread.CurrentThread.Priority = ThreadPriority.BelowNormal;
            //    priority = true;
            //}

            bool lockTaken = false;

            try
            {
                Monitor.TryEnter(lockObj, maxDelay, ref lockTaken);

                if (lockTaken)
                {
                    FrameEvent evt = null;

                    if (events.Count < 1)
                    {
                        if (!camOnline)
                            WriteImage(ImageProc.ImageToJpeg(OfflineFrame, quality, camSource.Width / scale, camSource.Height / scale));

                        return;
                    }

                    camOnline = true;
                    evt = events.Dequeue();

                    if (evt != null && evt.Data != null)
                        //lock(evt) // previene access violation in release
                            StreamFrame(evt.Data);
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine($"<<<<<<<<< TRY ENTER TIMEOUT >>>>>>>>>");
                }
            }
            finally
            {
                if (lockTaken)
                    Monitor.Exit(lockObj);
            }
        }

        void MjpegInit()
        {
            ctx.Response.ClearContent();
            ctx.Response.ContentType = "multipart/x-mixed-replace; boundary=myboundary";
            ctx.Response.CacheControl = "no-cache";
            ctx.Response.Flush();
        }

        List<double> connSpeed = new List<double>();
        string sBundary; byte[] boundary = null;

        void WriteImage(byte[] data)
        {
            

            try
            {
                if (data is null)
                    return;

                if (boundary == null)
                {
                    sBundary = "--myboundary\r\nContent-Type: image/jpeg\r\n\r\n";
                    boundary = Encoding.ASCII.GetBytes(sBundary);
                    //     sBundary = "--myboundary\r\nContent-Type: image/jpeg\r\nContent-Length: " + data.Length.ToString() + "\r\n\r\n";
                }
                // ctx.Response.OutputStream.Write(boundary, 0, boundary.Length);
                //  ctx.Response.OutputStream.Write(data, 0, data.Length);

                ctx.Response.BinaryWrite(boundary);
                ctx.Response.BinaryWrite(data);
                ctx.Response.Flush();
            }
            catch (Exception ex)
            {
                // non sono riuscito a scrivere nel browser
                // assumo quindi che è stato chiuso e arresto tutto
                Log.WriteError($"MJPEG #{DeviceID} WRITE ERROR");
                isActive = false;
            }
        }

        public bool IsReusable
        {
            get
            {
                return false;
            }
        }
    }
}
 