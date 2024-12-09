using System.Web;
using System.Web.Mvc;

namespace Landscape.StreamingMulticast
{
    public class FilterConfig
    {
        public static void RegisterGlobalFilters(GlobalFilterCollection filters)
        {
            filters.Add(new HandleErrorAttribute());
        }
    }
}
