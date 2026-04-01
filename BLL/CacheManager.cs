using System;
using System.Collections.Generic;

namespace InventaPro.BLL
{
    /// <summary>
    /// مدير التخزين المؤقت للبيانات
    /// يحسن الأداء بتخزين البيانات المتكررة في الذاكرة
    /// </summary>
    public class CacheManager
    {
        private static Dictionary<string, CacheItem> cache = new Dictionary<string, CacheItem>();
        private static object lockObject = new object();

        /// <summary>
        /// الحصول على قيمة من الذاكرة المؤقتة
        /// </summary>
        public static T Get<T>(string key) where T : class
        {
            lock (lockObject)
            {
                if (cache.ContainsKey(key))
                {
                    CacheItem item = cache[key];
                    
                    // التحقق من انتهاء الصلاحية
                    if (item.ExpiryTime > DateTime.Now)
                    {
                        return item.Value as T;
                    }
                    else
                    {
                        // حذف العنصر المنتهي
                        cache.Remove(key);
                    }
                }
                
                return null;
            }
        }

        /// <summary>
        /// تخزين قيمة في الذاكرة المؤقتة
        /// </summary>
        public static void Set<T>(string key, T value, int minutes = 5)
        {
            lock (lockObject)
            {
                CacheItem item = new CacheItem
                {
                    Value = value,
                    ExpiryTime = DateTime.Now.AddMinutes(minutes)
                };

                if (cache.ContainsKey(key))
                {
                    cache[key] = item;
                }
                else
                {
                    cache.Add(key, item);
                }
            }
        }

        /// <summary>
        /// حذف عنصر من الذاكرة المؤقتة
        /// </summary>
        public static void Remove(string key)
        {
            lock (lockObject)
            {
                if (cache.ContainsKey(key))
                {
                    cache.Remove(key);
                }
            }
        }

        /// <summary>
        /// مسح جميع العناصر من الذاكرة المؤقتة
        /// </summary>
        public static void Clear()
        {
            lock (lockObject)
            {
                cache.Clear();
            }
        }

        /// <summary>
        /// حذف العناصر المنتهية الصلاحية
        /// </summary>
        public static void CleanExpired()
        {
            lock (lockObject)
            {
                List<string> expiredKeys = new List<string>();
                
                foreach (var kvp in cache)
                {
                    if (kvp.Value.ExpiryTime <= DateTime.Now)
                    {
                        expiredKeys.Add(kvp.Key);
                    }
                }

                foreach (string key in expiredKeys)
                {
                    cache.Remove(key);
                }
            }
        }

        /// <summary>
        /// الحصول على عدد العناصر في الذاكرة المؤقتة
        /// </summary>
        public static int Count
        {
            get
            {
                lock (lockObject)
                {
                    return cache.Count;
                }
            }
        }
    }

    /// <summary>
    /// عنصر في الذاكرة المؤقتة
    /// </summary>
    internal class CacheItem
    {
        public object Value { get; set; }
        public DateTime ExpiryTime { get; set; }
    }
}
