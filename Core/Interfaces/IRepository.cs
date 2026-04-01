using System;
using System.Collections.Generic;
using System.Linq.Expressions;

namespace InventaPro.Core.Interfaces
{
    /// <summary>
    /// واجهة Repository العامة لجميع الكيانات
    /// </summary>
    /// <typeparam name="T">نوع الكيان</typeparam>
    public interface IRepository<T> where T : class
    {
        /// <summary>
        /// الحصول على كيان حسب المعرف
        /// </summary>
        T GetById(int id);
        
        /// <summary>
        /// الحصول على جميع الكيانات
        /// </summary>
        IEnumerable<T> GetAll();
        
        /// <summary>
        /// البحث عن كيانات حسب شرط
        /// </summary>
        IEnumerable<T> Find(Expression<Func<T, bool>> predicate);
        
        /// <summary>
        /// إضافة كيان جديد
        /// </summary>
        void Add(T entity);
        
        /// <summary>
        /// تحديث كيان موجود
        /// </summary>
        void Update(T entity);
        
        /// <summary>
        /// حذف كيان حسب المعرف
        /// </summary>
        void Delete(int id);
        
        /// <summary>
        /// حفظ التغييرات
        /// </summary>
        int SaveChanges();
    }
}
