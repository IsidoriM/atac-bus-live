using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Caching;
using System.Text;
using System.Threading.Tasks;

namespace Landscape.DB.Utility
{
    public class CacheHelper
    {

        private static readonly ObjectCache Cache = MemoryCache.Default;

        public static object GetFromCache(string key)
        {
            return Cache[key];
        }

        public static void AddToCache(string key, object value, DateTimeOffset absoluteExpiration)
        {
            Cache.Add(key, value, absoluteExpiration);
        }

    }
}
