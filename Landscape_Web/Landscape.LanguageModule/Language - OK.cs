using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

using System.IO;
using System.Text.RegularExpressions;

namespace Landscape.Web
{
    public class MyStream : MemoryStream
    {
        private Stream _outputStream;
        private byte[] _tmpBuff;

        public void AppendBytes(ref byte[] dst, byte[] src)
        {
            int i = dst.Length;
            Array.Resize(ref dst, dst.Length + src.Length);
            for (int j = 0; j < src.Length; j++)
            {
                dst[i] = src[j];
                i++;
            }
        }

        public MyStream(Stream outputStream)
        {
            _outputStream = outputStream;
        }
        public override void Write(byte[] buffer, int offset, int count)
        {
            string html = System.Text.Encoding.UTF8.GetString(buffer, offset, count);

            if (String.IsNullOrEmpty(html))
                return;

            if (_tmpBuff == null)
                _tmpBuff = new byte[0];

            buffer = System.Text.Encoding.UTF8.GetBytes(html);
            AppendBytes(ref _tmpBuff, buffer);
            //_outputStream.Write(buffer, 0, buffer.Length);
        }

        public override void Flush()
        {
            base.Flush();

            if (_tmpBuff == null)
                return;

            string html = System.Text.Encoding.UTF8.GetString(_tmpBuff, 0, _tmpBuff.Length);
            html = html.Replace("Copertura", "Scopertura");
            byte[] buffer = System.Text.Encoding.UTF8.GetBytes(html);

            _outputStream.Write(buffer, 0, buffer.Length);
            _tmpBuff = null;
            _outputStream.Flush();
            
        }
    }

    public class LanguageModule : IHttpModule
    {
        public void Dispose()
        { }

        public void Init(HttpApplication context)
        {
            context.BeginRequest += (o, e) =>
            {
                string ext = context.Request.CurrentExecutionFilePathExtension;

                if (ext != ".aspx" && ext != ".js" && ext != ".html" && ext != ".htm")
                    return;

                context.Response.Filter = new MyStream(context.Response.Filter);
            };
        }
    }
}
