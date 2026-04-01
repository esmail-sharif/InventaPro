using System.Collections.Generic;
using InventaPro.Models;

namespace InventaPro.DAL
{
    public interface IProductDAL
    {
        List<Product> GetAllProductsWithStock();
        void ClearProductsCache();
        decimal GetCurrentStock(int productId);
        (int Cartons, int Packs) GetStockInUnits(int productId);
        decimal GetUnitConversionFactor(int productId, int unitId);
        List<Product> GetLowStockProducts();
        int AddProduct(Product product);
        bool UpdateProduct(Product product);
        List<Category> GetAllCategories();
        List<Product> GetProductsByCategory(int categoryId);
        int AddQuickProduct(string productName, string barcode, int? categoryId, decimal purchasePrice, decimal salePrice, decimal minStock);
        ProductDetails GetProductDetails(int productId, int adjCount = 0);
        ProductEditData GetProductForEdit(int productId);
    }
}
