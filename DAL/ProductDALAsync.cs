using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using InventaPro.Models;

namespace InventaPro.DAL
{
    /// <summary>
    /// نسخة Async من ProductDAL لتحسين الأداء وعدم تجميد الواجهة
    /// </summary>
    public partial class ProductDAL
    {
        public async Task<List<Product>> GetAllProductsWithStockAsync()
        {
            return await Task.Run(() => GetAllProductsWithStock());
        }

        public async Task<decimal> GetCurrentStockAsync(int productId)
        {
            return await Task.Run(() => GetCurrentStock(productId));
        }

        public async Task<(int Cartons, int Packs)> GetStockInUnitsAsync(int productId)
        {
            return await Task.Run(() => GetStockInUnits(productId));
        }

        public async Task<List<Product>> GetLowStockProductsAsync()
        {
            return await Task.Run(() => GetLowStockProducts());
        }

        public async Task<int> AddProductAsync(Product product)
        {
            return await Task.Run(() => AddProduct(product));
        }

        public async Task<bool> UpdateProductAsync(Product product)
        {
            return await Task.Run(() => UpdateProduct(product));
        }

        public async Task<List<Category>> GetAllCategoriesAsync()
        {
            return await Task.Run(() => GetAllCategories());
        }

        public async Task<List<Product>> GetProductsByCategoryAsync(int categoryId)
        {
            return await Task.Run(() => GetProductsByCategory(categoryId));
        }
    }
}
