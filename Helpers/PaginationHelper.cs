using System;
using System.Data;
using System.Linq;

namespace InventaPro.Helpers
{
    /// <summary>
    /// مساعد ترقيم الصفحات
    /// يحسن الأداء بعرض عدد محدود من السجلات في كل صفحة
    /// </summary>
    public class PaginationHelper
    {
        private int currentPage = 1;
        private int pageSize = 50;
        private int totalRecords = 0;

        /// <summary>
        /// الصفحة الحالية (تبدأ من 1)
        /// </summary>
        public int CurrentPage
        {
            get { return currentPage; }
            set
            {
                if (value < 1)
                    currentPage = 1;
                else if (value > TotalPages)
                    currentPage = TotalPages;
                else
                    currentPage = value;
            }
        }

        /// <summary>
        /// عدد السجلات في كل صفحة
        /// </summary>
        public int PageSize
        {
            get { return pageSize; }
            set
            {
                if (value < 1)
                    pageSize = 1;
                else if (value > 1000)
                    pageSize = 1000;
                else
                    pageSize = value;
                
                // إعادة حساب الصفحة الحالية
                if (currentPage > TotalPages)
                    currentPage = TotalPages;
            }
        }

        /// <summary>
        /// إجمالي عدد السجلات
        /// </summary>
        public int TotalRecords
        {
            get { return totalRecords; }
            set
            {
                totalRecords = value < 0 ? 0 : value;
                
                // إعادة حساب الصفحة الحالية
                if (currentPage > TotalPages)
                    currentPage = TotalPages;
            }
        }

        /// <summary>
        /// إجمالي عدد الصفحات
        /// </summary>
        public int TotalPages
        {
            get
            {
                if (totalRecords == 0 || pageSize == 0)
                    return 1;
                
                return (int)Math.Ceiling((double)totalRecords / pageSize);
            }
        }

        /// <summary>
        /// هل توجد صفحة سابقة؟
        /// </summary>
        public bool HasPreviousPage
        {
            get { return currentPage > 1; }
        }

        /// <summary>
        /// هل توجد صفحة تالية؟
        /// </summary>
        public bool HasNextPage
        {
            get { return currentPage < TotalPages; }
        }

        /// <summary>
        /// رقم أول سجل في الصفحة الحالية
        /// </summary>
        public int StartRecord
        {
            get
            {
                if (totalRecords == 0)
                    return 0;
                
                return ((currentPage - 1) * pageSize) + 1;
            }
        }

        /// <summary>
        /// رقم آخر سجل في الصفحة الحالية
        /// </summary>
        public int EndRecord
        {
            get
            {
                int end = currentPage * pageSize;
                return end > totalRecords ? totalRecords : end;
            }
        }

        /// <summary>
        /// الحصول على صفحة من DataTable
        /// </summary>
        public DataTable GetPage(DataTable source)
        {
            if (source == null || source.Rows.Count == 0)
                return source;

            TotalRecords = source.Rows.Count;

            int skip = (currentPage - 1) * pageSize;
            int take = pageSize;

            DataTable pagedTable = source.Clone();
            
            var rows = source.AsEnumerable()
                             .Skip(skip)
                             .Take(take);

            foreach (var row in rows)
            {
                pagedTable.ImportRow(row);
            }

            return pagedTable;
        }

        /// <summary>
        /// الانتقال إلى الصفحة التالية
        /// </summary>
        public void NextPage()
        {
            if (HasNextPage)
                currentPage++;
        }

        /// <summary>
        /// الانتقال إلى الصفحة السابقة
        /// </summary>
        public void PreviousPage()
        {
            if (HasPreviousPage)
                currentPage--;
        }

        /// <summary>
        /// الانتقال إلى الصفحة الأولى
        /// </summary>
        public void FirstPage()
        {
            currentPage = 1;
        }

        /// <summary>
        /// الانتقال إلى الصفحة الأخيرة
        /// </summary>
        public void LastPage()
        {
            currentPage = TotalPages;
        }

        /// <summary>
        /// الحصول على معلومات الصفحة كنص
        /// </summary>
        public string GetPageInfo()
        {
            if (totalRecords == 0)
                return "لا توجد سجلات";

            return $"عرض {StartRecord}-{EndRecord} من {totalRecords} | صفحة {currentPage} من {TotalPages}";
        }

        /// <summary>
        /// إعادة تعيين إلى الصفحة الأولى
        /// </summary>
        public void Reset()
        {
            currentPage = 1;
            totalRecords = 0;
        }
    }
}
