using System.Collections.Generic;
using InventaPro.Models;

namespace InventaPro.Core.Interfaces
{
    /// <summary>
    /// واجهة Repository للمنتجات
    /// </summary>
    public interface IProductRepository : IRepository<Product>
    {
        /// <summary>
        /// الحصول على المنتجات ذات المخزون المنخفض
        /// </summary>
        IEnumerable<Product> GetLowStockProducts(int threshold);
        
        /// <summary>
        /// البحث عن منتج بالباركود
        /// </summary>
        Product GetByBarcode(string barcode);
        
        /// <summary>
        /// الحصول على المنتجات حسب الفئة
        /// </summary>
        IEnumerable<Product> GetByCategory(string category);
        
        /// <summary>
        /// تحديث المخزون
        /// </summary>
        bool UpdateStock(int productId, decimal quantity);
    }
}
