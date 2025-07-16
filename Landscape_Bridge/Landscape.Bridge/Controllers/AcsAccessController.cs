using System;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Data.SqlClient;
using System.Collections.Generic;

using Landscape.DB.BLL;
using Landscape.DB.DML;
using Landscape.DB.DAL;
using System.Linq;
using corespace;
using CallBridge;
using System.Threading.Tasks;
using System.Web.UI.WebControls.WebParts;
using CallingClasses;
using Landscape.Bridge.Helpers;

namespace Landscape.Server.Controllers
{
    [RoutePrefix("AcsAccess")]
    public class AcsAccessController : ApiController
    {
        [CustomAuthorize]
        [HttpPost, Route("AcsAccessGet")]
        public HttpResponseMessage AcsAccessGet(AcsAccessGetParam Param)
        {
            try
            {
                acsAccess acsParam = new acsAccess()
                {
                    param = Param,
                    UserID = Global.GetCurrentUserID(this),
                };
                StringContent parameter = core.Content<acsAccess>(acsParam);
                string command = core.getUrl("AcsAccess/AcsAccessGet");
                return this.CallPost(command, parameter);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }

            
        }

        [CustomAuthorize]
        [HttpGet, Route("AcsAuthActiveGateGet/{PmlDeviceID}")]
        public HttpResponseMessage AcsAuthActiveGateGet(int PmlDeviceID)
        {
            try
            {
                string command = core.getUrl($"AcsAccess/AcsAuthActiveGateGet/{PmlDeviceID.ToString()}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }
           
        }

        [CustomAuthorize]
        [HttpGet, Route("AcsAccessAuthGet/{DeviceID}/{GroupID}/{AcsBadgeCode}/{AcsAccessNotes}/{SkipInsert}")]
        public HttpResponseMessage AcsAccessAuthGet(int DeviceID, String GroupID, String AcsBadgeCode, String AcsAccessNotes, int SkipInsert)
        {
            try
            {
                string command = core.getUrl($"AcsAccess/AcsAccessAuthGet/{DeviceID.ToString()}/{GroupID}/{AcsBadgeCode}/{AcsAccessNotes}/{SkipInsert.ToString()}");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }

            
        }

        [CustomAuthorize]
        [HttpPost, Route("AcsAccessAdd")]
        public HttpResponseMessage AcsAccessAdd(AcsAccessAdd Item)
        {
            try
            {
                StringContent parameter = core.Content<AcsAccessAdd>(Item);
                string command = core.getUrl("AcsAccess/AcsAccessAdd");
                return this.CallPost(command, parameter);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }

            
        }

        [CustomAuthorize]
        [HttpGet, Route("AcsEventGet")]
        public HttpResponseMessage AcsEventGet()
        {
            try
            {
                string command = core.getUrl($"AcsAccess/AcsEventGet");
                return this.CallGet(command);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }

           
        }

        [CustomAuthorize]
        [HttpPost, Route("AcsAreaAccessGet")]
        public HttpResponseMessage AcsAreaAccessGet(AcsAreaAccessGetParam Param)
        {
            try
            {
                acsAccessGet acsParam = new acsAccessGet()
                {
                    param = Param,
                    UserID = Global.GetCurrentUserID(this),
                };
                StringContent parameter = core.Content<acsAccessGet>(acsParam);
                string command = core.getUrl("AcsAccess/AcsAreaAccessGet");
                return this.CallPost(command, parameter);
            }

            catch (Exception e)
            {
                return e.Handle(Request, this, AdtAction.GENERIC_BRIDGE_CALL, ONE_Config.DebugMode);
            }

           

        }
    }
}