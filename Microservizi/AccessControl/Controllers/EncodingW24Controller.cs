using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

using System;
using System.Text;
using System.Security.Cryptography;
using System.Text.RegularExpressions;

using Landscape.DB.BLL;
using Landscape.DB.DAL;
using Landscape.DB.DML;
using Landscape.LogController;

namespace Landscape.AccessControl.Controllers
{
    [RoutePrefix("Wiegand24")]
    public class EncodingW24Controller : ApiController
    {
        private static int MAX_LENGTH = 10;
        
        public static int Wiegand24Hash(String licensePlate)
        {
            String sanitized;

            if (licensePlate == null || licensePlate == "")
                return 0;

            sanitized = RemoveSpecialCharacters(licensePlate);

            if (sanitized == null || sanitized.Length == 0)
                return 0;
            else if (sanitized.Length > MAX_LENGTH)
                throw new Exception("Wiegand does not support license plate containing more than " + MAX_LENGTH + " characters: " + sanitized);
            else
                return ToInt(LessSignifiant24Bits(SHA1(sanitized)));
        }

        public static string RemoveSpecialCharacters(string input)
        {
            return new  Regex("(?:[^a-z0-9 ]|(?<=['\"])s)",
                        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.Compiled).
                        Replace(input.ToUpper(), String.Empty);
        }

        private static byte[] LessSignifiant24Bits(byte[] binary)
        {
            return new byte[3] { binary[binary.Length - 3], binary[binary.Length - 2], binary[binary.Length - 1] };
        }

        private static int ToInt(byte[] binary)
        {
            return (binary[0] << 16) | (binary[1] << 8) | (binary[2]);
        }

        static byte[] SHA1(string input)
        {
            return new SHA1Managed().ComputeHash(Encoding.UTF8.GetBytes(input));
        }

        //[AllowAnonymous] //[Authorize(Roles = "Admin, Operator, System")]
        [HttpGet, Route("Hash/{licensePlate}")]
        public HttpResponseMessage Hash(String licensePlate)
        {
            try
            {
                string result = Wiegand24Hash(licensePlate).ToString("X");
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception e)
            {
                Log.WriteError("ERROR Wiegand24.Hash: " + e.Message, "Hash", "Wiegand24", "Landscape.AccessControl", e);

                if (ONE_Config.DebugMode)
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(e.HResult, e.Message));
                else
                    return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, DF.ErrMsg(-1, ""));
            }

        }
    }
}
