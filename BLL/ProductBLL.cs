using System;
using System.Collections.Generic;
using InventaPro.Models;
using InventaPro.DAL;
using InventaPro.Core.Interfaces;
using InventaPro.Core.Repositories;
using InventaPro.Core.Exceptions;
using InventaPro.Core.Logging;

namespace InventaPro.BLL
{
    public class ProductBLL
    {
        private readonly IProductDAL productDAL;
        private IProductRepository productRepository;

        public ProductBLL(IProductRepository repository = null)
        {
            productRepository = repository;
            productDAL = new ProductDAL();
        }

        /// <summary>منشئ للحقن (DI): تمرير IProductDAL.</summary>
        public ProductBLL(IProductDAL dal, IProductRepository repository = null)
        {
            productDAL = dal ?? new ProductDAL();
            productRepository = repository;
        }

        public List<Product> GetAllProductsWithStock()
        {
            return productDAL.GetAllProductsWithStock();
        }

        /// <summary>
        /// مسح Cache المنتجات (يُستدعى عند الإضافة/التعديل/الحذف)
        /// </summary>
        public void ClearProductsCache()
        {
            productDAL.ClearProductsCache();
        }

        public decimal GetCurrentStock(int productId)
        {
            return productDAL.GetCurrentStock(productId);
        }

        public (int Cartons, int Packs) GetStockInUnits(int productId)
        {
            return productDAL.GetStockInUnits(productId);
        }

        public decimal GetUnitConversionFactor(int productId, int unitId)
        {
            return productDAL.GetUnitConversionFactor(productId, unitId);
        }

        public List<Product> GetLowStockProducts()
        {
            return productDAL.GetLowStockProducts();
        }

        public decimal CalculateSalePrice(decimal purchasePrice, decimal profitMargin)
        {
            if (purchasePrice < 0)
                throw new ArgumentException("Purchase price cannot be negative");
            
            if (profitMargin < 0)
                throw new ArgumentException("Profit margin cannot be negative");
            
            return purchasePrice + (purchasePrice * profitMargin / 100);
        }

        public bool ValidateProductCode(string internalCode)
        {
            if (string.IsNullOrWhiteSpace(internalCode))
                return false;
            
            // Add custom validation logic here
            return internalCode.Length >= 1;
        }

        public int AddProduct(Product product)
        {
            try
            {
                // Validation
                if (string.IsNullOrWhiteSpace(product.ProductName))
                    throw new ValidationException("اسم المنتج مطلوب");
                
                if (string.IsNullOrWhiteSpace(product.InternalCode))
                    throw new ValidationException("الكود الداخلي مطلوب");
                
                if (!ValidateProductCode(product.InternalCode))
                    throw new ValidationException("الكود الداخلي يجب أن يكون 3 أحرف على الأقل");
                
                if (product.MinimumStock < 0)
                    throw new ValidationException("الحد الأدنى للمخزون لا يمكن أن يكون سالباً");
                
                if (product.ProfitMargin < 0)
                    throw new ValidationException("هامش الربح لا يمكن أن يكون سالباً");
                
                Logger.LogInfo($"إضافة منتج جديد: {product.ProductName}");
                
                // استخدام Repository إذا كان متاحاً
                if (productRepository != null)
                {
                    productRepository.Add(product);
                    return product.ProductID;
                }
                
                return productDAL.AddProduct(product);
            }
            catch (ValidationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                Logger.LogError("فشل إضافة المنتج", ex);
                throw new BusinessException("فشل إضافة المنتج", "حدث خطأ أثناء إضافة المنتج. يرجى المحاولة مرة أخرى.");
            }
        }

        public bool UpdateProduct(Product product)
        {
            try
            {
                // Validation
                if (product.ProductID <= 0)
                    throw new ValidationException("معرف المنتج غير صحيح");
                
                if (string.IsNullOrWhiteSpace(product.ProductName))
                    throw new ValidationException("اسم المنتج مطلوب");
                
                if (string.IsNullOrWhiteSpace(product.InternalCode))
                    throw new ValidationException("الكود الداخلي مطلوب");
                
                Logger.LogInfo($"تحديث المنتج: {product.ProductName} (ID: {product.ProductID})");
                
                // استخدام Repository إذا كان متاحاً
                if (productRepository != null)
                {
                    productRepository.Update(product);
                    return true;
                }
                
                return productDAL.UpdateProduct(product);
            }
            catch (ValidationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                Logger.LogError("فشل تحديث المنتج", ex);
                throw new BusinessException("فشل تحديث المنتج", "حدث خطأ أثناء تحديث المنتج. يرجى المحاولة مرة أخرى.");
            }
        }

        public List<Category> GetAllCategories()
        {
            return productDAL.GetAllCategories();
        }

        public List<Product> GetProductsByCategory(int categoryId)
        {
            if (categoryId <= 0)
                throw new ArgumentException("Invalid category ID");
            
            return productDAL.GetProductsByCategory(categoryId);
        }

        public int AddQuickProduct(string productName, string barcode, int? categoryId, decimal purchasePrice, decimal salePrice, decimal minStock)
        {
            if (string.IsNullOrWhiteSpace(productName))
                throw new ArgumentException("اسم المنتج مطلوب");
            
            if (purchasePrice < 0)
                throw new ArgumentException("سعر الشراء لا يمكن أن يكون سالباً");
            
            if (salePrice < 0)
                throw new ArgumentException("سعر البيع لا يمكن أن يكون سالباً");
            
            if (minStock < 0)
                throw new ArgumentException("الحد الأدنى للمخزون لا يمكن أن يكون سالباً");
            
            return productDAL.AddQuickProduct(productName.Trim(), barcode?.Trim(), categoryId, purchasePrice, salePrice, minStock);
        }

        public ProductDetails GetProductDetails(int productId, int adjCount = 0)
        {
            try
            {
                if (productId <= 0)
                    throw new ValidationException("معرف المنتج غير صحيح");

                Logger.LogInfo($"جلب تفاصيل المنتج: {productId} (adjCount={adjCount})");
                
                return productDAL.GetProductDetails(productId, adjCount);
            }
            catch (ValidationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                Logger.LogError("فشل جلب تفاصيل المنتج", ex);
                throw new BusinessException("فشل جلب تفاصيل المنتج", "حدث خطأ أثناء جلب تفاصيل المنتج. يرجى المحاولة مرة أخرى.");
            }
        }

        // دالة جديدة لجلب بيانات المنتج للتعديل
        public ProductEditData GetProductForEdit(int productId)
        {
            try
            {
                if (productId <= 0)
                    throw new ValidationException("معرف المنتج غير صحيح");

                Logger.LogInfo($"جلب بيانات المنتج للتعديل: {productId}");
                
                return productDAL.GetProductForEdit(productId);
            }
            catch (ValidationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                Logger.LogError("فشل جلب بيانات المنتج للتعديل", ex);
                throw new BusinessException("فشل جلب بيانات المنتج للتعديل", "حدث خطأ أثناء جلب بيانات المنتج للتعديل. يرجى المحاولة مرة أخرى.");
            }
        }

        /// <summary>
        /// عرض المخزون بشكل ذكي حسب الوحدات المتاحة (بدون كسور)
        /// </summary>
        /// <param name="productId">معرف المنتج</param>
        /// <param name="isDiscounted">هل المطلوب المخزون المخفض</param>
        /// <returns>نص يعرض المخزون بشكل هرمي (مثال: "2 كرتون + 5 باكت")</returns>
        public string GetSmartStockDisplay(int productId, bool isDiscounted = false)
        {
            try
            {
                var products = productDAL.GetAllProductsWithStock();
                var product = products.Find(p => p.ProductID == productId && p.HasSupplierDiscount == isDiscounted);
                
                if (product != null && !string.IsNullOrEmpty(product.StockDisplay))
                {
                    return product.StockDisplay;
                }
                
                return "0 وحدة";
            }
            catch
            {
                return "غير متوفر";
            }
        }

        /// <summary>
        /// عرض المخزون بوحدة محددة (بدون كسور)
        /// </summary>
        /// <param name="productId">معرف المنتج</param>
        /// <param name="unitId">معرف الوحدة</param>
        /// <param name="unitName">اسم الوحدة</param>
        /// <returns>نص يعرض المخزون بالوحدة المحددة</returns>
        public string GetStockInSpecificUnit(int productId, int unitId, string unitName)
        {
            try
            {
                decimal totalStock = productDAL.GetCurrentStock(productId);
                decimal conversionFactor = productDAL.GetUnitConversionFactor(productId, unitId);
                
                if (conversionFactor > 0)
                {
                    int stockInUnit = (int)(totalStock / conversionFactor);
                    return $"{stockInUnit:N0} {unitName}";
                }
                
                return $"{totalStock:N0} {unitName}";
            }
            catch
            {
                return "غير متوفر";
            }
        }
    }
}
