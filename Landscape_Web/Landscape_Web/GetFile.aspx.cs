using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Web;

using Landscape.DB.DML;

namespace Landscape.Web
{
    public partial class GetFile : System.Web.UI.Page
    {
        DB.DML.File GetFileData(int FileID, String ClientID)
        {
            try
            {
                List<DB.DML.File> file;

                file = Glb.Api(ClientID).
                        GetList("File", "FileDataGet", FileID.ToString()).
                        Result.ToObject<List<DB.DML.File>>();

                if (file.Count > 0)
                    return file[0];
                else
                    return null;
            }
            catch (Exception e)
            {
                return null;
            }
        }

        public byte[] FileToByteArray(string fileName)
        {
            byte[] fileData = null;

            try
            {
                using (FileStream fs = System.IO.File.OpenRead(fileName))
                {
                    using (BinaryReader binaryReader = new BinaryReader(fs))
                    {
                        fileData = binaryReader.ReadBytes((int)fs.Length);
                    }
                }
            }
            catch
            {

            }
            return fileData;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            String FileID;
            String VideoID;
            String NewName;
            MemoryStream Ms;
            SessionVariables Vars;
            DB.DML.File File = null;

            FileID = Request.QueryString["id"];
            VideoID = Request.QueryString["v"];
            NewName = Request.QueryString["n"];

            if (Session["VARS"] == null || (FileID == null && VideoID == null))
                return;

            Response.Clear();

            if (FileID != null)
            {
                Vars = (SessionVariables)Session["VARS"];
                File = GetFileData(int.Parse(FileID), Vars.ClientID);
                Ms = new MemoryStream(File.FileData);
                Response.ContentType = MimeMapping.GetMimeMapping(File.FileName);
                Response.AddHeader("content-length", File.FileData.Length.ToString());
                Response.AppendHeader("content-disposition", "inline;filename=" + File.FileName);
            }
            else
            {
                File = new DB.DML.File();
                File.FileData = FileToByteArray(Properties.Settings.Default.RecordingsPath + "\\" + VideoID);

                if (File.FileData == null)
                    return;

                Ms = new MemoryStream(File.FileData);
                Response.ContentType = "application/force-download";
                Response.AddHeader("content-length", File.FileData.Length.ToString());
                Response.AppendHeader("content-disposition", "attachment;filename=" + NewName);
            }

            if (File == null)
                return;

            Response.Buffer = true;
            Ms.WriteTo(Response.OutputStream);
            Response.End();
        }
    }
}