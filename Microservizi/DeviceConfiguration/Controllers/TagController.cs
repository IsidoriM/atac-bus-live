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

namespace Landscape.DeviceConfiguration.Controllers
{
    [RoutePrefix("Tag")]
    public class TagController : ApiController
    {
        [HttpGet, Route("TagGet/{TagID}/{PageNumber}/{PageSize}/{TagName}")]
        public HttpResponseMessage TagGet(int TagID, int PageNumber, int PageSize, String TagName)
        {
            try
            {
                List<Tag> result;
                Tag_BLL Tag_bll = new Tag_BLL();
                result = Tag_bll.TagGet(TagID, PageNumber, PageSize, DF.Str(TagName));
                Tag_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL Tag.TagGet: " + e.Message, "TagGet", "Tag", "Landscape.DeviceConfiguration", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR Tag.TagGet: " + e.Message, "TagGet", "Tag", "Landscape.DeviceConfiguration", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

        [HttpPost, Route("TagUpd")]
        public HttpResponseMessage TagUpd(Tag Item)
        {
            try
            {
                Int32 result;
                Tag_BLL Tag_bll = new Tag_BLL();
                result = Tag_bll.TagUpd(Item);
                Tag_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL Tag.TagUpd: " + e.Message, "TagUpd", "Tag", "Landscape.DeviceConfiguration", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR Tag.TagUpd: " + e.Message, "TagUpd", "Tag", "Landscape.DeviceConfiguration", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }

        [HttpGet, Route("TagDel/{TagID}")]
        public HttpResponseMessage TagDel(int TagID)
        {
            try
            {
                Int32 result;
                Tag_BLL Tag_bll = new Tag_BLL();
                result = Tag_bll.TagDel(TagID);
                Tag_bll.CloseConnection();
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (SqlException e)
            {
                Log.WriteError("ERROR SQL Tag.TagDel: " + e.Message, "TagDel", "Tag", "Landscape.DeviceConfiguration", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.Number, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR Tag.TagDel: " + e.Message, "TagDel", "Tag", "Landscape.DeviceConfiguration", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }
        }
    }
}