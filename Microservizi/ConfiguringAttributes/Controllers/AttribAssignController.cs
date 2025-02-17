using System;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.BLL;
using Landscape.DB.DML;
using Landscape.DB.DAL;
using Landscape.LogController;

namespace Landscape.ConfiguringAttributes.Controllers
{
	[RoutePrefix("AttribAssign")]
	public class AttribAssignController : ApiController
	{
        [HttpGet, Route("AttribAssignGet/{AttribAssignID}/{PageNumber}/{PageSize}/{AttribName}/{DeviceTypeName}/{DeviceModelName}")]
        public HttpResponseMessage AttribAssignGet(int AttribAssignID, int PageNumber, int PageSize, String AttribName, String DeviceTypeName, String DeviceModelName)
		{
			try
			{
				List<AttribAssign> result;
				AttribAssign_BLL attribassign_bll = new AttribAssign_BLL();
                result = attribassign_bll.AttribAssignGet(AttribAssignID, PageNumber, PageSize, DF.Str(AttribName), DF.Str(DeviceTypeName), DF.Str(DeviceModelName));
				attribassign_bll.CloseConnection();
				return Request.CreateResponse(HttpStatusCode.OK, result);
			}
			catch (SqlException e)
			{
				Log.WriteError("ERROR SQL AttribAssign.AttribAssignGet: " + e.Message, "AttribAssignGet", "AttribAssign", "Landscape.ConfiguringAttributes", e);

				if (ONE_Config.DebugMode)
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
				else
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
			}
			catch (Exception e)
			{
				Log.WriteError("ERROR AttribAssign.AttribAssignGet: " + e.Message, "AttribAssignGet", "AttribAssign", "Landscape.ConfiguringAttributes", e);

				if (ONE_Config.DebugMode)
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
				else
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
			}

		}

        [HttpGet, Route("AttribAssignDeviceModelGet/{DeviceModelID}/{HidePML}")]
        public HttpResponseMessage AttribAssignDeviceModelGet(int DeviceModelID, int HidePML)
        {
            try
            {
                List<AttribAssignDeviceModel> result;
                AttribAssign_BLL attribassign_bll = new AttribAssign_BLL();
                result = attribassign_bll.AttribAssignDeviceModelGet(DeviceModelID, HidePML);
                attribassign_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL AttribAssign.AttribAssignDeviceModelGet: " + e.Message, "AttribAssignDeviceModelGet", "AttribAssign", "Landscape.ConfiguringAttributes", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR AttribAssign.AttribAssignDeviceModelGet: " + e.Message, "AttribAssignDeviceModelGet", "AttribAssign", "Landscape.ConfiguringAttributes", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

        [HttpGet, Route("AttribAssignDeviceTypeGet/{DeviceTypeID}/{HidePML}")]
        public HttpResponseMessage AttribAssignDeviceTypeGet(int DeviceTypeID, int HidePML)
        {
            try
            {
                List<AttribAssignDeviceModel> result;
                AttribAssign_BLL attribassign_bll = new AttribAssign_BLL();
                result = attribassign_bll.AttribAssignDeviceTypeGet(DeviceTypeID, HidePML);
                attribassign_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL AttribAssign.AttribAssignDeviceTypeGet: " + e.Message, "AttribAssignDeviceTypeGet", "AttribAssign", "Landscape.ConfiguringAttributes", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR AttribAssign.AttribAssignDeviceTypeGet: " + e.Message, "AttribAssignDeviceTypeGet", "AttribAssign", "Landscape.ConfiguringAttributes", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

		[HttpPost, Route("AttribAssignUpd")]
		public HttpResponseMessage AttribAssignUpd(AttribAssign Item)
		{
			try
			{
				Int32 result;
				AttribAssign_BLL attribassign_bll = new AttribAssign_BLL();
				result = attribassign_bll.AttribAssignUpd(Item);
				attribassign_bll.CloseConnection();
				return Request.CreateResponse(HttpStatusCode.OK, result);
			}
			catch (SqlException e)
			{
				Log.WriteError("ERROR SQL AttribAssign.AttribAssignUpd: " + e.Message, "AttribAssignUpd", "AttribAssign", "Landscape.ConfiguringAttributes", e);

				if (ONE_Config.DebugMode)
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
				else
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
			}
			catch (Exception e)
			{
				Log.WriteError("ERROR AttribAssign.AttribAssignUpd: " + e.Message, "AttribAssignUpd", "AttribAssign", "Landscape.ConfiguringAttributes", e);

				if (ONE_Config.DebugMode)
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
				else
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
			}

		}

		[HttpGet, Route("AttribAssignDel/{AttribAssignID}")]
		public HttpResponseMessage AttribAssignDel(int AttribAssignID)
		{
			try
			{
				Int32 result;
				AttribAssign_BLL attribassign_bll = new AttribAssign_BLL();
				result = attribassign_bll.AttribAssignDel(AttribAssignID);
				attribassign_bll.CloseConnection();
				return Request.CreateResponse(HttpStatusCode.OK, result);
			}
			catch (SqlException e)
			{
				Log.WriteError("ERROR SQL AttribAssign.AttribAssignDel: " + e.Message, "AttribAssignDel", "AttribAssign", "Landscape.ConfiguringAttributes", e);

				if (ONE_Config.DebugMode)
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
				else
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
			}
			catch (Exception e)
			{
				Log.WriteError("ERROR AttribAssign.AttribAssignDel: " + e.Message, "AttribAssignDel", "AttribAssign", "Landscape.ConfiguringAttributes", e);

				if (ONE_Config.DebugMode)
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
				else
					return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
			}

		}


	}
}