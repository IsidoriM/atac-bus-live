using CallBridge;
using corespace;
using DocumentFormat.OpenXml.Wordprocessing;
using Landscape.DB.BLL;
using Landscape.DB.DAL;
using Landscape.DB.DML;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;

namespace Landscape.Server.Controllers
{
    [RoutePrefix("DeviceType")]
    public class DeviceTypeController : ApiController
    {
        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System, Technician")]
        [HttpGet, Route("DeviceTypeGet/{DeviceTypeID}/{PageNumber}/{PageSize}/{DeviceTypeName}")]
        public HttpResponseMessage DeviceTypeGetAsync(int DeviceTypeID, int PageNumber, int PageSize, String DeviceTypeName)
        {
            try
            {
                string command = core.getUrl($"DeviceType/DeviceTypeGet/{DeviceTypeID.ToString()}/{PageNumber.ToString()}/{PageSize.ToString()}/{DeviceTypeName}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }

           
        }

        [Authorize(Roles = "Admin, AcsOperator, Operator, ReadOnly, System, Technician")]
        [HttpGet, Route("StatValueDeviceTypeGet")]
        public HttpResponseMessage StatValueDeviceTypeGetAsync()
        {
            try
            {
                string command = core.getUrl($"DeviceType/StatValueDeviceTypeGet");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }

           
        }

        [Authorize(Roles = "Admin")]
        [HttpPost, Route("DeviceTypeUpd")]
        public HttpResponseMessage DeviceTypeUpdAsync(DeviceType Item)
        {
            try
            {
                StringContent parameter = core.Content<DeviceType>(Item);
                string command = core.getUrl("DeviceType/DeviceTypeUpd");
                return this.CallPost(command, parameter);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }

           
        }

        [Authorize(Roles = "Admin")]
        [HttpGet, Route("DeviceTypeDel/{DeviceTypeID}")]
        public HttpResponseMessage DeviceTypeDelAsync(int DeviceTypeID)
        {
            try
            {
                string command = core.getUrl($"DeviceType/DeviceTypeDel/{DeviceTypeID.ToString()}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }

           
        }
    }
}