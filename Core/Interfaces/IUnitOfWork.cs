using System;

namespace InventaPro.Core.Interfaces
{
    /// <summary>
    /// واجهة Unit of Work لإدارة المعاملات
    /// </summary>
    public interface IUnitOfWork : IDisposable
    {
        /// <summary>
        /// Repository المنتجات
        /// </summary>
        IProductRepository Products { get; }
        
        /// <summary>
        /// بدء معاملة جديدة
        /// </summary>
        void BeginTransaction();
        
        /// <summary>
        /// تأكيد المعاملة
        /// </summary>
        void Commit();
        
        /// <summary>
        /// التراجع عن المعاملة
        /// </summary>
        void Rollback();
        
        /// <summary>
        /// حفظ جميع التغييرات
        /// </summary>
        int SaveChanges();
    }
}
