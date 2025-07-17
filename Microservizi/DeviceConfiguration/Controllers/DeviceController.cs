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
using System.Linq;

namespace Landscape.DeviceConfiguration.Controllers
{
    [RoutePrefix("Device")]
    public class DeviceController : ApiController
    {
        [HttpGet, Route("DeviceGet/{DeviceID}/{DeviceClassID}/{SiteID}/{LocationID}/{DeviceBrandID}/{DeviceTypeID}/{DeviceModelID}/{DeviceName}/{DeviceTypeName}/{DeviceSerialNumb}/{PageNumber}/{PageSize}/{UserID}")]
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
                                                int UserID)
        {
            try
            {
                List<Device> result;
                Device_BLL device_bll = new Device_BLL();

                // visualizzo solo i dispositivi del tenant e quando richiesto tutte le pml (dropdown pml nel form dispositivi)
               // int TenantID = DeviceClassID == 3 ? -1 : GlobalTenantID;

                result = device_bll.DeviceGet(  UserID,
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
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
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
                bool add = Item.UserID == 0;

                result = device_bll.DeviceUpd(Item.UserID, Item.item);
                Device device = device_bll.DeviceGet(-1, result, 0, 0, 0, 0, 0, 0, 0, 0, null, null, null).FirstOrDefault();
                AdtClient.Add(add ? AdtAction.ADD : AdtAction.UPD, AdtType.INFO, 0, AdtEntityType.DEVICE, Request, device);

                device_bll.CloseConnection();

                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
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
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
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
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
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
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }


        }

        [HttpGet, Route("DeviceDel/{DeviceID}/{UserID}/{RoleID}")]
        public HttpResponseMessage DeviceDel(int DeviceID, int UserID, int RoleID)
        {
            try
            {
                Int32 result;
                Device_BLL device_bll = new Device_BLL();

                Device device = device_bll.DeviceGet(-1, DeviceID, 0, 0, 0, 0, 0, 0, 0, 0, null, null, null).FirstOrDefault();
                result = device_bll.DeviceDel(UserID, DeviceID);
                AdtClient.Add(AdtAction.DEL, AdtType.INFO, 0, AdtEntityType.DEVICE, Request, device);

                device_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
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
            catch (Exception e)
            {
                return e.Handle(Request, AdtAction.GENERIC_MICROSERVICE_CALL, ONE_Config.DebugMode);
            }

            finally
            {
                if (device_bll != null)
                    device_bll.CloseConnection();
            }
        }



    }
}