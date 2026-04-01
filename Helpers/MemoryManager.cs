using System;
using System.Data;
using System.Diagnostics;
using System.Runtime;

namespace InventaPro.Helpers
{
    /// <summary>
    /// مدير الذاكرة - لتحسين استهلاك الذاكرة والموارد
    /// </summary>
    public static class MemoryManager
    {
        private static long lastMemoryUsage = 0;
        private static DateTime lastCleanupTime = DateTime.Now;

        /// <summary>
        /// الحصول على استهلاك الذاكرة الحالي بالميجابايت
        /// </summary>
        public static long GetCurrentMemoryUsageMB()
        {
            Process currentProcess = Process.GetCurrentProcess();
            return currentProcess.WorkingSet64 / 1024 / 1024;
        }

        /// <summary>
        /// تنظيف الذاكرة بشكل قوي
        /// </summary>
        public static void ForceCleanup()
        {
            // تنظيف الذاكرة المُدارة
            GC.Collect();
            GC.WaitForPendingFinalizers();
            GC.Collect();

            // ضغط الذاكرة
            GCSettings.LargeObjectHeapCompactionMode = GCLargeObjectHeapCompactionMode.CompactOnce;
            GC.Collect();

            lastCleanupTime = DateTime.Now;
        }

        /// <summary>
        /// تنظيف تلقائي إذا تجاوز الاستهلاك حد معين
        /// </summary>
        /// <param name="thresholdMB">الحد الأقصى بالميجابايت (افتراضي: 200 MB)</param>
        public static void AutoCleanup(long thresholdMB = 200)
        {
            long currentMemory = GetCurrentMemoryUsageMB();

            // تنظيف إذا تجاوز الحد أو مر أكثر من 5 دقائق
            if (currentMemory > thresholdMB || 
                (DateTime.Now - lastCleanupTime).TotalMinutes > 5)
            {
                ForceCleanup();
            }

            lastMemoryUsage = currentMemory;
        }

        /// <summary>
        /// تنظيف DataTable بشكل صحيح
        /// </summary>
        public static void DisposeDataTable(DataTable dataTable)
        {
            if (dataTable != null)
            {
                dataTable.Clear();
                dataTable.Dispose();
            }
        }

        /// <summary>
        /// تنظيف DataSet بشكل صحيح
        /// </summary>
        public static void DisposeDataSet(DataSet dataSet)
        {
            if (dataSet != null)
            {
                foreach (DataTable table in dataSet.Tables)
                {
                    table.Clear();
                }
                dataSet.Clear();
                dataSet.Dispose();
            }
        }

        /// <summary>
        /// الحصول على معلومات الذاكرة
        /// </summary>
        public static string GetMemoryInfo()
        {
            Process currentProcess = Process.GetCurrentProcess();
            long workingSet = currentProcess.WorkingSet64 / 1024 / 1024;
            long privateMemory = currentProcess.PrivateMemorySize64 / 1024 / 1024;
            long virtualMemory = currentProcess.VirtualMemorySize64 / 1024 / 1024;

            return $"استهلاك الذاكرة:\n" +
                   $"Working Set: {workingSet} MB\n" +
                   $"Private Memory: {privateMemory} MB\n" +
                   $"Virtual Memory: {virtualMemory} MB\n" +
                   $"آخر تنظيف: {lastCleanupTime:HH:mm:ss}";
        }

        /// <summary>
        /// تحسين أداء Garbage Collector
        /// </summary>
        public static void OptimizeGC()
        {
            // استخدام وضع Server GC للأداء الأفضل
            if (GCSettings.IsServerGC)
            {
                // Server GC مفعل بالفعل
            }

            // تعيين وضع Latency للأداء
            GCSettings.LatencyMode = GCLatencyMode.Interactive;
        }

        /// <summary>
        /// مراقبة الذاكرة وإرجاع تحذير إذا كان الاستهلاك عالي
        /// </summary>
        public static bool IsMemoryUsageHigh(long warningThresholdMB = 300)
        {
            return GetCurrentMemoryUsageMB() > warningThresholdMB;
        }

        /// <summary>
        /// تنظيف Cache إذا كان الاستهلاك عالي
        /// </summary>
        public static void CleanupIfNeeded()
        {
            if (IsMemoryUsageHigh())
            {
                // تنظيف Cache
                BLL.CacheManager.Clear();

                // تنظيف الذاكرة
                ForceCleanup();
            }
        }
    }
}
