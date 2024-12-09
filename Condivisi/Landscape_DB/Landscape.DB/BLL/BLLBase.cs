using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Landscape.DB.BLL
{
    public class BLLBase : IDisposable
    {
        public BLLBase()
        {
            //BLL_Conn = StaticData.Connection;
        }

        public void Dispose()
        {
            GC.SuppressFinalize(this);
        }
    }
}
