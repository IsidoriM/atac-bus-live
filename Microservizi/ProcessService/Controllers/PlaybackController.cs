using System;
using System.Web;
using System.Net;
using System.Linq;
using System.Net.Http;
using System.Web.Http;
using System.Data.SqlClient;
using System.Collections.Generic;
using System.Collections.Concurrent;

using Landscape.DB.BLL;
using Landscape.DB.DML;
using Landscape.DB.DAL;

using System.IO;
using Landscape.LogController;

namespace Landscape.ProcessService.Controllers
{
    [RoutePrefix("Playback")]
    public class PlaybackController : ApiController
    {
        [HttpGet, Route("PlaybackInfoGet/{StatusHistoryID}/{UserID}/{TenantID}")]
        public HttpResponseMessage PlaybackInfoGet(int StatusHistoryID, int UserID, int TenantID)
        {
            try
            {
                DirectoryInfo dir;
                List<Device> devices;
                Device_BLL device_bll;
                Playback_BLL playback_bll;
                PlaybackInfo result = new PlaybackInfo();
                result.Info = new PlaybackAlarmInfo();
                result.Files = new List<PlaybackFile>();
                String path = Global.PlaybackPath + "\\" + StatusHistoryID;

                playback_bll = new Playback_BLL();
                result.Info = playback_bll.StatusHistoryPlaybackInfoGet(StatusHistoryID);
                playback_bll.CloseConnection();

                if (Directory.Exists(path))
                {
                    dir = new DirectoryInfo(path);
                    List<FileInfo> fileList = new List<FileInfo>(dir.GetFiles("*.mp4"));

                    //if(result.Info.CameraCount == fileList.Count)
                    device_bll = new Device_BLL();
                    devices = device_bll.DeviceGet(UserID, TenantID, 0, 0, 0, 0, 0, 0, 0, 0, 0, null, null, null);
                    device_bll.CloseConnection();

                    result.Files = (from d in devices
                                    join f in fileList
                                    on d.DeviceID.ToString() equals Path.GetFileNameWithoutExtension(f.Name)
                                    select new PlaybackFile
                                    {
                                        DeviceID = (int)d.DeviceID,
                                        DeviceName = d.DeviceName,
                                        FileName = f.Name
                                    }).ToList();
                }

                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL Playback.PlaybackInfoGet: " + e.Message, "PlaybackInfoGet", "Playback", "Landscape.ProcessService", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR Playback.PlaybackInfoGet: " + e.Message, "PlaybackInfoGet", "Playback", "Landscape.ProcessService", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

    }
}