using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Web;
using System.Web.Caching;
using System.Collections;

namespace Library.AppCore
{
    public class ProgramCache
    {

        #region Constants

        private const int CACHE_TIMESPAN = 60; // Minutes

        #endregion

        #region Set of ASP.NET run-time services to the current application

        private static HttpRuntime _httpRuntime;

        public static Cache Cache
        {
            get
            {
                EnsureHttpRuntime();
                return HttpRuntime.Cache;
            }
        }

        private static void EnsureHttpRuntime()
        {
            if (null == _httpRuntime)
            {
                try
                {
                    Monitor.Enter(typeof(ProgramCache));
                    if (null == _httpRuntime)
                    {
                        // Create an Http Content to give us access to the cache.
                        _httpRuntime = new HttpRuntime();
                    }
                }
                finally
                {
                    Monitor.Exit(typeof(ProgramCache));
                }
            }
        }

        #endregion

        #region Support Functions

        /// <summary>
        /// Insert a value to Cache
        /// </summary>
        /// <param name="strCacheKey">Cache Key</param>
        /// <param name="objValue">Value</param>
        public static void InsertCache(String strCacheKey, object objValue)
        {
            if (objValue == null || string.IsNullOrEmpty(strCacheKey))
                return;
            ProgramCache.Cache.Insert(
                strCacheKey,
                objValue,
                null,

                // Thời gian Cache tính từ lúc cache đến sau lúc cache CACHE_TIMESPAN phút
                DateTime.Now.AddMinutes(CACHE_TIMESPAN),
                TimeSpan.Zero

                /*
                // Thời gian Cache tính từ lúc cache đến sau lần GetCache() cuối CACHE_TIMESPAN phút
                Cache.NoAbsoluteExpiration,
                TimeSpan.FromSeconds(CACHE_TIMESPAN)
                */
            );
        }

        /// <summary>
        /// Get Value from Cache
        /// </summary>
        /// <param name="strCacheKey">Cache Key</param>
        /// <returns>If there is no value then return null else return value</returns>
        public static object GetCache(String strCacheKey)
        {
            if (string.IsNullOrEmpty(strCacheKey))
                return null;
            object objValue = ProgramCache.Cache[strCacheKey] as object;
            return objValue;
        }

        /// <summary>
        /// Xóa tất cả các cache
        /// Nếu bolIsSimilar = true
        /// </summary>
        public static void ClearCache(String strCacheKey, bool bolIsSimilar)
        {
            if (string.IsNullOrEmpty(strCacheKey))
                return;
            if(bolIsSimilar)
            {
                IDictionaryEnumerator enumerator = ProgramCache.Cache.GetEnumerator();
                while (enumerator.MoveNext())
                {
                    if (enumerator.Key.ToString().Contains(strCacheKey))
                    {
                        ProgramCache.Cache.Remove(enumerator.Key.ToString());
                    }
                }
            }
            else
            {
                ClearCache(strCacheKey);
            }            
        }


        /// <summary>
        /// Remove Value from Cache
        /// </summary>
        /// <param name="strCacheKey"></param>
        public static void ClearCache(String strCacheKey)
        {
            if (string.IsNullOrEmpty(strCacheKey))
                return;
            ProgramCache.Cache.Remove(strCacheKey);
        }

        /// <summary>
        /// If Cache[strCacheKey] existing
        /// </summary>
        /// <param name="strCacheKey"></param>
        /// <returns>true if Cache[strCacheKey] is exists</returns>
        public static bool CacheExists(String strCacheKey)
        {
            return ProgramCache.Cache[strCacheKey] != null;
        }

        #endregion

    }
}
