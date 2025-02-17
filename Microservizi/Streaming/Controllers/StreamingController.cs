using System;
using System.Net;
using System.Linq;
using System.Net.Http;
using System.Web.Http;
using System.Data.SqlClient;
using System.Collections.Generic;
using System.Collections.Concurrent;

using System.Drawing;

using Landscape.DB.BLL;
using Landscape.DB.DML;
using Landscape.DB.DAL;
using Landscape.LogController;

namespace Landscape.Streaming.Controllers
{
    [RoutePrefix("Streaming")]
    public class StreamingController : ApiController
    {
        const int MaxFrameAgeMs = 3000;
        static ConcurrentDictionary<int, CameraFrame> DeviceFrames = new ConcurrentDictionary<int, CameraFrame>();

        [HttpPost, Route("SetCameraFrame")]
        public HttpResponseMessage SetCameraFrame(CameraFrame Item)
        {
            try
            {
                //Console.Beep(1000, 50);
                Item.CameraFrameDate = DateTime.Now;
                DeviceFrames.AddOrUpdate(Item.CameraFrameDeviceID, Item, (k, v) => Item);
                return Request.CreateResponse(HttpStatusCode.OK, 1);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL Streaming.SetCameraFrame: " + e.Message, "SetCameraFrame", "Streaming", "Landscape.Streaming", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR Streaming.SetCameraFrame: " + e.Message, "SetCameraFrame", "Streaming", "Landscape.Streaming", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
        }

        [HttpGet, Route("GetCameraFrame/{DeviceID}/{Scale}/{Quality}")]
        public HttpResponseMessage GetCameraFrame(int DeviceID, int Scale, int Quality)
        {
            try
            {
                DateTime start = DateTime.Now;
                int newWidth, newHeight;
                CameraFrame CamFrames = new CameraFrame();
                DeviceFrames.TryGetValue(DeviceID, out CamFrames);

                ////////////////////////////////////////////////////////////////////////////////
                //CamFrames = new CameraFrame();
                //CamFrames.CameraFrameWidth = 717;
                //CamFrames.CameraFrameHeight = 720;
                //Bitmap bmp = new Bitmap(@"C:\temp\test.png");
                //byte[] b = ImageProc.ImageToByteArray((Image)bmp);
                //CamFrames.CameraFrames = new List<byte[]>();
                //for (int i = 0; i < 10; i++)
                //    CamFrames.CameraFrames.Add(b);
                ////////////////////////////////////////////////////////////////////////////////

                if (CamFrames == null)
                    return Request.CreateResponse(HttpStatusCode.OK, CamFrames);

                if ((DateTime.Now - CamFrames.CameraFrameDate).TotalMilliseconds > MaxFrameAgeMs)
                {
                    CamFrames.CameraFrameErrorCode = CameraFrameError.CAM_FRAME_OUTDATED;
                    CamFrames.CameraFrames = null;
                }
                else if (CamFrames.CameraFrames!= null)
                {
                    newWidth=CamFrames.CameraFrameWidth / Scale;
                    newHeight=CamFrames.CameraFrameHeight / Scale;

                    for (int i = 0; i < CamFrames.CameraFrames.Count; i++)
                        CamFrames.CameraFrames[i] = ImageProc.Resize(CamFrames.CameraFrames[i],
                                                    newWidth,
                                                    newHeight, Quality);

                    CamFrames.CameraFrameHeight = newHeight;
                    CamFrames.CameraFrameWidth = newWidth;
                }


                DateTime end = DateTime.Now;

                double diff = (end - start).TotalMilliseconds;

                //if (diff > 100)
                //    Console.Beep(3000, 50);

                return Request.CreateResponse(HttpStatusCode.OK, CamFrames);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL Streaming.GetCameraFrame: " + e.Message, "GetCameraFrame", "Streaming", "Landscape.Streaming", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR Streaming.GetCameraFrame: " + e.Message, "GetCameraFrame", "Streaming", "Landscape.Streaming", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }
    }
}
