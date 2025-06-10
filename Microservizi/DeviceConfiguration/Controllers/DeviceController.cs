using System;
using System.Web;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.BLL;
using Landscape.DB.DML;
using Landscape.DB.DAL;
using CallingClasses;
using Landscape.LogController;
using Landscape.DB.DML.DeviceFilter;

namespace Landscape.DeviceConfiguration.Controllers
{
    [RoutePrefix("Device")]
    public class DeviceController : ApiController
    {
        [HttpGet, Route("DeviceGet/{DeviceID}/{DeviceClassID}/{SiteID}/{LocationID}/{DeviceBrandID}/{DeviceTypeID}/{DeviceModelID}/{DeviceName}/{DeviceTypeName}/{DeviceSerialNumb}/{PageNumber}/{PageSize}/{UserID}/{GlobalTenantID}")]
        public HttpResponseMessage DeviceGet(int DeviceID,
                                                int DeviceClassID,
                                                int SiteID,
                                                int LocationID,
                                                int DeviceBrandID,
                                                int DeviceTypeID,
                                                int DeviceModelID,
                                                String DeviceName,
                                                String DeviceTypeName,
                                                String DeviceSerialNumb,
                                                int PageNumber,
                                                int PageSize,
                                                int UserID,
                                                int GlobalTenantID)
        {
            try
            {
                List<Device> result;
                Device_BLL device_bll = new Device_BLL();


                // visualizzo solo i dispositivi del tenant e quando richiesto tutte le pml (dropdown pml nel form dispositivi)
                int TenantID = DeviceClassID == 3 ? -1 : GlobalTenantID;

                result = device_bll.DeviceGet(UserID,
                                                TenantID,
                                                DeviceID,
                                                DeviceClassID,
                                                SiteID,
                                                LocationID,
                                                DeviceBrandID,
                                                DeviceTypeID,
                                                DeviceModelID,
                                                PageNumber,
                                                PageSize,
                                                DF.Str(DeviceName),
                                                DF.Str(DeviceTypeName),
                                                DF.Str(DeviceSerialNumb));
                device_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL Device.DeviceGet: " + e.Message, "DeviceGet", "Device", "Landscape.DeviceConfiguration", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR Device.DeviceGet: " + e.Message, "DeviceGet", "Device", "Landscape.DeviceConfiguration", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

        [HttpPost, Route("DeviceUpd")]
        public HttpResponseMessage DeviceUpd(device Item)
        {
            try
            {
                Int32 result;
                Device_BLL device_bll;
                int UserID = Item.UserID;
                int RoleID = Item.RoleID;
                device_bll = new Device_BLL();
                #region RDD LoggerOperator
                LoggerOperator lo = new LoggerOperator(
                    Item.item.DeviceID.HasValue ? LoggerOperator.Crud.UPDATE : LoggerOperator.Crud.CREATE,
                    LoggerOperator.Entity.DEVICE,
                    Item.UserID, Item.RoleID, Item.TenantID,
                    device_bll);
                if (Item.item.DeviceID.HasValue) lo.SetOldValue(Item.item.DeviceID.Value);
                #endregion
                result = device_bll.DeviceUpd(Item.TenantID, Item.item);
                #region RDD LoggerOperator
                lo.SetNewValue(result);
                lo.StoreLog();
                #endregion
                device_bll.CloseConnection();

                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL Device.DeviceUpd: " + e.Message, "DeviceUpd", "Device", "Landscape.DeviceConfiguration", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR Device.DeviceUpd: " + e.Message, "DeviceUpd", "Device", "Landscape.DeviceConfiguration", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

        [HttpGet, Route("DevicePosUpd/{DeviceID}/{DevicePlanPosX}/{DevicePlanPosY}/{IsSubPlan}")]
        public HttpResponseMessage DevicePosUpd(int DeviceID, int DevicePlanPosX, int DevicePlanPosY, bool IsSubPlan)
        {
            try
            {
                Int32 result;
                Device_BLL device_bll = new Device_BLL();
                result = device_bll.DevicePosUpd(DeviceID, DevicePlanPosX, DevicePlanPosY, IsSubPlan);
                device_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL Device.DevicePosUpd: " + e.Message, "DevicePosUpd", "Device", "Landscape.DeviceConfiguration", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR Device.DevicePosUpd: " + e.Message, "DevicePosUpd", "Device", "Landscape.DeviceConfiguration", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

        [HttpGet, Route("DeviceModelSet/{DeviceID}/{DeviceModelID}")]
        public HttpResponseMessage DeviceModelSet(int DeviceID, int DeviceModelID)
        {
            try
            {
                Int32 result;
                Device_BLL device_bll = new Device_BLL();
                result = device_bll.DeviceModelSet(DeviceID, DeviceModelID);
                device_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL Device.DeviceModelUpd: " + e.Message, "DeviceModelSet", "Device", "Landscape.DeviceConfiguration", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR Device.DeviceModelUpd: " + e.Message, "DeviceModelSet", "Device", "Landscape.DeviceConfiguration", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

        [HttpGet, Route("DeviceLinkUpd/{DeviceID}/{DeviceLinkID}")]
        public HttpResponseMessage DeviceLinkUpd(int DeviceID, int DeviceLinkID)
        {
            try
            {
                Int32 result;
                Device_BLL device_bll = new Device_BLL();
                result = device_bll.DeviceLinkUpd(DeviceID, DeviceLinkID);
                device_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL Device.DeviceLinkUpd: " + e.Message, "DeviceLinkUpd", "Device", "Landscape.DeviceConfiguration", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR Device.DeviceLinkUpd: " + e.Message, "DeviceLinkUpd", "Device", "Landscape.DeviceConfiguration", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

        [HttpGet, Route("DeviceDel/{DeviceID}/{UserID}/{RoleID}/{TenantID}")]
        public HttpResponseMessage DeviceDel(int DeviceID, int UserID, int RoleID, int TenantID)
        {
            try
            {
                Int32 result;
                Device_BLL device_bll = new Device_BLL();
                #region RDD LoggerOperator
                LoggerOperator lo = new LoggerOperator(LoggerOperator.Crud.DELETE,
                    LoggerOperator.Entity.DEVICE,
                    UserID, RoleID, TenantID,
                    device_bll); lo.SetOldValue(DeviceID);
                #endregion
                result = device_bll.DeviceDel(DeviceID);
                #region RDD LoggerOperator
                lo.StoreLog();
                #endregion
                device_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL Device.DeviceDel: " + e.Message, "DeviceDel", "Device", "Landscape.DeviceConfiguration", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR Device.DeviceDel: " + e.Message, "DeviceDel", "Device", "Landscape.DeviceConfiguration", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }


        [HttpPost, Route("DeviceFilterGet")]
        public HttpResponseMessage DeviceFilterGet(DeviceFilterRequest request)
        {
            Device_BLL device_bll = new Device_BLL();

            try
            {
                if (request == null || request.Param == null)
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, "Richiesta non valida.");

                int totalPages;
                int totalCount;

                List<DeviceFilterResultDTO> result = device_bll.DeviceFilterGet(
                    request.UserID,
                    request.Param,
                    out totalPages,
                    out totalCount
                );

                var response = new
                {
                    List = result,
                    _TotalPages = totalPages,
                    _TotalCount = totalCount
                };

                return Request.CreateResponse(HttpStatusCode.OK, response);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL Device.DeviceFilterGet: " + e.Message, "DeviceFilterGet", "Device", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR Device.DeviceFilterGet: " + e.Message, "DeviceFilterGet", "Device", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            finally
            {
                if (device_bll != null)
                    device_bll.CloseConnection();
            }
        }



    }
}