using System;
using System.Collections.Generic;
using FirebirdSql.Data.FirebirdClient;
using InventaPro.Models;
using InventaPro.BLL;

namespace InventaPro.DAL
{
    public class ProductDAL : IProductDAL
    {
        private const string CACHE_KEY_ALL_PRODUCTS = "AllProductsWithStock";
        private const int CACHE_DURATION_MINUTES = 5;

        public List<Product> GetAllProductsWithStock()
        {
            // محاولة الحصول على البيانات من Cache
            List<Product> cachedProducts = CacheManager.Get<List<Product>>(CACHE_KEY_ALL_PRODUCTS);
            if (cachedProducts != null)
            {
                return cachedProducts;
            }

            // إذا لم توجد في Cache، جلبها من قاعدة البيانات
            List<Product> products = new List<Product>();
            
            // استعلام معدل لفصل المخزون المخفض عن العادي لنفس المنتج حسب عدد مرات التخفيض
            // نعتمد على INVENTORYFIFOLAYERS لمعرفة الكميات المخفضة (التي لها SALEPRICE_OVERRIDE و ADJ_COUNT)
            string query = @"
                SELECT 
                    p.PRODUCTID, 
                    p.INTERNALCODE, 
                    p.PRODUCTNAME, 
                    p.CATEGORYID, 
                    c.CATEGORYNAME, 
                    p.MINIMUMSTOCK, 
                    p.PROFITMARGIN, 
                    p.ISACTIVE,
                    p.SUPPLIERID,
                    supp.SUPPLIERNAME,
                    s.ADJ_COUNT,
                    s.CURRENTSTOCK,
                    s.MIN_EXPIRY,
                    (SELECT COUNT(DISTINCT pu.UNITID) FROM PRODUCTUNITS pu WHERE pu.PRODUCTID = p.PRODUCTID AND pu.ISACTIVE = 1) AS UNITSCOUNT,
                    (SELECT COUNT(DISTINCT pup.PRICEID) FROM PRODUCTUNITPRICES pup WHERE pup.PRODUCTID = p.PRODUCTID AND pup.ISACTIVE = 1) AS PRICESCOUNT,
                    (SELECT COUNT(*) FROM PRICECATEGORIES WHERE ISACTIVE = 1) AS TOTALCATEGORIES
                FROM PRODUCTS p
                INNER JOIN (
                    -- أولاً: المخزون العادي (بدون خصم دفعة)
                    SELECT 
                        p2.PRODUCTID,
                        0 AS ADJ_COUNT,
                        COALESCE(SUM(f.REMAININGQTY), 0) AS CURRENTSTOCK,
                        MIN(f.EXPIRYDATE) AS MIN_EXPIRY
                    FROM PRODUCTS p2
                    LEFT JOIN INVENTORYFIFOLAYERS f ON p2.PRODUCTID = f.PRODUCTID AND COALESCE(f.SALEPRICE_OVERRIDE, 0) = 0 AND COALESCE(f.ISARCHIVED, 0) = 0
                    WHERE p2.ISACTIVE = 1
                    GROUP BY p2.PRODUCTID, ADJ_COUNT
                    
                    UNION ALL
                    
                    -- ثانياً: المخزون المخفض (له SALEPRICE_OVERRIDE) مصنف حسب عدد مرات التخفيض
                    SELECT 
                        p3.PRODUCTID,
                        COALESCE(f.ADJ_COUNT, 1) AS ADJ_COUNT,
                        SUM(f.REMAININGQTY) AS CURRENTSTOCK,
                        MIN(f.EXPIRYDATE) AS MIN_EXPIRY
                    FROM PRODUCTS p3
                    INNER JOIN INVENTORYFIFOLAYERS f ON p3.PRODUCTID = f.PRODUCTID AND COALESCE(f.SALEPRICE_OVERRIDE, 0) > 0 AND COALESCE(f.ISARCHIVED, 0) = 0
                    WHERE p3.ISACTIVE = 1
                    GROUP BY p3.PRODUCTID, 2 -- Group by ADJ_COUNT (second column)
                ) s ON p.PRODUCTID = s.PRODUCTID
                LEFT JOIN CATEGORIES c ON p.CATEGORYID = c.CATEGORYID
                LEFT JOIN SUPPLIERS supp ON p.SUPPLIERID = supp.SUPPLIERID
                WHERE p.ISACTIVE = 1
                ORDER BY p.PRODUCTNAME, s.ADJ_COUNT";
            
            using (FbConnection conn = new FbConnection(FirebirdConnection.GetConnectionString()))
            {
                conn.Open();
                using (FbCommand cmd = new FbCommand(query, conn))
                using (FbDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int productId = Convert.ToInt32(reader["PRODUCTID"]);
                        decimal currentStock = Convert.ToDecimal(reader["CURRENTSTOCK"]);
                        int unitsCount = Convert.ToInt32(reader["UNITSCOUNT"]);
                        int pricesCount = Convert.ToInt32(reader["PRICESCOUNT"]);
                        int totalCategories = Convert.ToInt32(reader["TOTALCATEGORIES"]);
                        int adjCount = Convert.ToInt32(reader["ADJ_COUNT"]);
                        
                        // حساب المخزون الذكي حسب الوحدات المتاحة
                        var stockBreakdown = CalculateSmartStockBreakdown(productId, currentStock, conn);
                        
                        string productName = reader["PRODUCTNAME"].ToString();
                        if (adjCount == 1) productName += " (مخفّض)";
                        else if (adjCount > 1) productName += $" (مخفّض {adjCount - 1})";

                        products.Add(new Product
                        {
                            ProductID = productId,
                            InternalCode = reader["INTERNALCODE"].ToString(),
                            ProductName = productName,
                            CategoryID = reader["CATEGORYID"] != DBNull.Value ? Convert.ToInt32(reader["CATEGORYID"]) : (int?)null,
                            CategoryName = reader["CATEGORYNAME"] != DBNull.Value ? reader["CATEGORYNAME"].ToString() : "",
                            MinimumStock = Convert.ToDecimal(reader["MINIMUMSTOCK"]),
                            ProfitMargin = Convert.ToDecimal(reader["PROFITMARGIN"]),
                            CurrentStock = currentStock,
                            Cartons = stockBreakdown.Level1,
                            Packs = stockBreakdown.Level2,
                            Pieces = stockBreakdown.Level3,
                            StockDisplay = stockBreakdown.DisplayText,
                            Unit1Name = stockBreakdown.Unit1Name,
                            Unit2Name = stockBreakdown.Unit2Name,
                            Unit3Name = stockBreakdown.Unit3Name,
                            UnitsCount = unitsCount,
                            PricesCount = pricesCount,
                            IsComplete = (unitsCount > 0 && pricesCount >= totalCategories),
                            IsActive = Convert.ToInt32(reader["ISACTIVE"]) == 1,
                            SupplierID = reader["SUPPLIERID"] != DBNull.Value ? Convert.ToInt32(reader["SUPPLIERID"]) : (int?)null,
                            SupplierName = reader["SUPPLIERNAME"] != DBNull.Value ? reader["SUPPLIERNAME"].ToString() : "",
                            HasSupplierDiscount = adjCount > 0,
                            AdjCount = adjCount,
                            ExpiryDate = reader["MIN_EXPIRY"] != DBNull.Value ? (DateTime?)reader.GetDateTime(reader.GetOrdinal("MIN_EXPIRY")) : null
                        });
                    }
                }
            }
            
            // تخزين النتيجة في Cache
            CacheManager.Set(CACHE_KEY_ALL_PRODUCTS, products, CACHE_DURATION_MINUTES);
            
            return products;
        }

        /// <summary>
        /// مسح Cache المنتجات (يُستدعى عند الإضافة/التعديل/الحذف)
        /// </summary>
        public void ClearProductsCache()
        {
            CacheManager.Remove(CACHE_KEY_ALL_PRODUCTS);
        }

        public decimal GetCurrentStock(int productId)
        {
            string query = @"
                SELECT COALESCE(SUM(QUANTITY), 0) AS CURRENTSTOCK 
                FROM STOCKTRANSACTIONS 
                WHERE PRODUCTID = @ProductID
                AND TRANSACTIONDATE <= CURRENT_TIMESTAMP
                AND (REFERENCETYPE IS NULL OR REFERENCETYPE NOT IN ('TEST', 'DEMO', 'CANCELLED', 'SAMPLE'))";
            
            using (FbConnection conn = new FbConnection(FirebirdConnection.GetConnectionString()))
            using (FbCommand cmd = new FbCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@ProductID", productId);
                conn.Open();
                
                object result = cmd.ExecuteScalar();
                return result != null ? Convert.ToDecimal(result) : 0;
            }
        }

        // دالة جديدة لحساب المخزون بالكراتين والباكت
        public (int Cartons, int Packs) GetStockInUnits(int productId)
        {
            try
            {
                using (FbConnection conn = new FbConnection(FirebirdConnection.GetConnectionString()))
                {
                    conn.Open();
                    
                    // الحصول على إجمالي المخزون بالباكت
                    string stockQuery = "SELECT COALESCE(SUM(Quantity), 0) FROM StockTransactions WHERE ProductID = @ProductID";
                    using (FbCommand cmd = new FbCommand(stockQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@ProductID", productId);
                        decimal totalPacks = Convert.ToDecimal(cmd.ExecuteScalar());
                        
                        // الحصول على عدد الباكت في الكرتون
                        string conversionQuery = @"
                            SELECT FIRST 1 ConversionFactor 
                            FROM ProductUnits 
                            WHERE ProductID = @ProductID AND UnitName = 'كرتون' AND IsActive = 1";
                        
                        using (FbCommand convCmd = new FbCommand(conversionQuery, conn))
                        {
                            convCmd.Parameters.AddWithValue("@ProductID", productId);
                            object convResult = convCmd.ExecuteScalar();
                            
                            if (convResult != null && convResult != DBNull.Value)
                            {
                                decimal packsPerCarton = Convert.ToDecimal(convResult);
                                
                                if (packsPerCarton > 0)
                                {
                                    int cartons = (int)(totalPacks / packsPerCarton);
                                    int remainingPacks = (int)(totalPacks % packsPerCarton);
                                    return (cartons, remainingPacks);
                                }
                            }
                        }
                        
                        // إذا لم نجد معامل التحويل، نعرض الباكت فقط
                        return (0, (int)totalPacks);
                    }
                }
            }
            catch
            {
                return (0, 0);
            }
        }

        // دالة للحصول على معامل التحويل للوحدة
        public decimal GetUnitConversionFactor(int productId, int unitId)
        {
            try
            {
                using (FbConnection conn = new FbConnection(FirebirdConnection.GetConnectionString()))
                {
                    conn.Open();
                    
                    string query = @"
                        SELECT ConversionFactor, UnitName, IsBaseUnit 
                        FROM ProductUnits 
                        WHERE ProductID = @ProductID AND UnitID = @UnitID AND IsActive = 1";
                    
                    using (FbCommand cmd = new FbCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@ProductID", productId);
                        cmd.Parameters.AddWithValue("@UnitID", unitId);
                        
                        using (FbDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                decimal conversionFactor = Convert.ToDecimal(reader["ConversionFactor"]);
                                int isBaseUnit = Convert.ToInt32(reader["IsBaseUnit"]);
                                
                                // معامل التحويل يُرجع كما هو من قاعدة البيانات
                                // باكت (الوحدة الأساسية): ConversionFactor = 1.0
                                // كرتون: ConversionFactor = 12.0 (مثلاً)
                                return conversionFactor;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // في حالة الخطأ، نرمي استثناء لمعرفة المشكلة
                throw new Exception($"خطأ في الحصول على معامل التحويل للمنتج {productId} والوحدة {unitId}: {ex.Message}");
            }
            
            // إذا لم نجد الوحدة، نرجع 1 (افتراضياً باكت)
            return 1;
        }

        public List<Product> GetLowStockProducts()
        {
            List<Product> products = new List<Product>();
            
            // استعلام معدل لفصل المخزون المخفض عن العادي في تنبيهات المخزون المنخفض
            string query = @"
                SELECT 
                    p.PRODUCTID, p.InternalCode, p.ProductName, p.MinimumStock,
                    s.CURRENTSTOCK, s.IS_DISCOUNTED
                FROM PRODUCTS p
                INNER JOIN (
                    SELECT 
                        p2.PRODUCTID,
                        0 AS IS_DISCOUNTED,
                        COALESCE(SUM(f.REMAININGQTY), 0) AS CURRENTSTOCK
                    FROM PRODUCTS p2
                    LEFT JOIN INVENTORYFIFOLAYERS f ON p2.PRODUCTID = f.PRODUCTID AND COALESCE(f.SALEPRICE_OVERRIDE, 0) = 0 AND COALESCE(f.ISARCHIVED, 0) = 0
                    WHERE p2.ISACTIVE = 1
                    GROUP BY p2.PRODUCTID, IS_DISCOUNTED
                    
                    UNION ALL
                    
                    SELECT 
                        p3.PRODUCTID,
                        1 AS IS_DISCOUNTED,
                        SUM(f.REMAININGQTY) AS CURRENTSTOCK
                    FROM PRODUCTS p3
                    INNER JOIN INVENTORYFIFOLAYERS f ON p3.PRODUCTID = f.PRODUCTID AND COALESCE(f.SALEPRICE_OVERRIDE, 0) > 0 AND COALESCE(f.ISARCHIVED, 0) = 0
                    WHERE p3.ISACTIVE = 1
                    GROUP BY p3.PRODUCTID, IS_DISCOUNTED
                ) s ON p.PRODUCTID = s.PRODUCTID
                WHERE p.IsActive = 1
                  AND s.CURRENTSTOCK <= p.MinimumStock
                ORDER BY s.CURRENTSTOCK";
            
            using (FbConnection conn = new FbConnection(FirebirdConnection.GetConnectionString()))
            using (FbCommand cmd = new FbCommand(query, conn))
            {
                conn.Open();
                using (FbDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        bool isDiscounted = Convert.ToInt32(reader["IS_DISCOUNTED"]) == 1;
                        string productName = reader["PRODUCTNAME"].ToString();
                        if (isDiscounted) productName += " (مخفّض)";

                        products.Add(new Product
                        {
                            ProductID = Convert.ToInt32(reader["PRODUCTID"]),
                            InternalCode = reader["InternalCode"].ToString(),
                            ProductName = productName,
                            MinimumStock = Convert.ToDecimal(reader["MinimumStock"]),
                            CurrentStock = Convert.ToDecimal(reader["CURRENTSTOCK"]),
                            HasSupplierDiscount = isDiscounted
                        });
                    }
                }
            }
            
            return products;
        }

        public int AddProduct(Product product)
        {
            string query = @"INSERT INTO Products (InternalCode, SupplierCode, Barcode, ProductName, GenericName, 
                            CategoryID, SupplierID, UnitOfMeasure, MinimumStock, ProfitMargin, IsActive, CreatedBy)
                            VALUES (@InternalCode, @SupplierCode, @Barcode, @ProductName, @GenericName, 
                            @CategoryID, @SupplierID, @UnitOfMeasure, @MinimumStock, @ProfitMargin, @IsActive, @CreatedBy)
                            RETURNING ProductID";
            
            using (FbConnection conn = new FbConnection(FirebirdConnection.GetConnectionString()))
            using (FbCommand cmd = new FbCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@InternalCode", product.InternalCode);
                cmd.Parameters.AddWithValue("@SupplierCode", (object)product.SupplierCode ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Barcode", (object)product.Barcode ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@ProductName", product.ProductName);
                cmd.Parameters.AddWithValue("@GenericName", (object)product.GenericName ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@CategoryID", (object)product.CategoryID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@SupplierID", (object)product.SupplierID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@UnitOfMeasure", (object)product.UnitOfMeasure ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@MinimumStock", product.MinimumStock);
                cmd.Parameters.AddWithValue("@ProfitMargin", product.ProfitMargin);
                cmd.Parameters.AddWithValue("@IsActive", product.IsActive ? 1 : 0);
                cmd.Parameters.AddWithValue("@CreatedBy", (object)product.CreatedBy ?? DBNull.Value);
                
                conn.Open();
                int productId = Convert.ToInt32(cmd.ExecuteScalar());
                
                // مسح Cache بعد الإضافة
                ClearProductsCache();
                
                return productId;
            }
        }

        public bool UpdateProduct(Product product)
        {
            string query = @"UPDATE Products SET 
                            InternalCode = @InternalCode,
                            SupplierCode = @SupplierCode,
                            Barcode = @Barcode,
                            ProductName = @ProductName,
                            GenericName = @GenericName,
                            CategoryID = @CategoryID,
                            SupplierID = @SupplierID,
                            UnitOfMeasure = @UnitOfMeasure,
                            MinimumStock = @MinimumStock,
                            ProfitMargin = @ProfitMargin,
                            IsActive = @IsActive
                            WHERE ProductID = @ProductID";
            
            using (FbConnection conn = new FbConnection(FirebirdConnection.GetConnectionString()))
            using (FbCommand cmd = new FbCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@ProductID", product.ProductID);
                cmd.Parameters.AddWithValue("@InternalCode", product.InternalCode);
                cmd.Parameters.AddWithValue("@SupplierCode", (object)product.SupplierCode ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Barcode", (object)product.Barcode ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@ProductName", product.ProductName);
                cmd.Parameters.AddWithValue("@GenericName", (object)product.GenericName ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@CategoryID", (object)product.CategoryID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@SupplierID", (object)product.SupplierID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@UnitOfMeasure", (object)product.UnitOfMeasure ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@MinimumStock", product.MinimumStock);
                cmd.Parameters.AddWithValue("@ProfitMargin", product.ProfitMargin);
                cmd.Parameters.AddWithValue("@IsActive", product.IsActive ? 1 : 0);
                
                conn.Open();
                bool result = cmd.ExecuteNonQuery() > 0;
                
                // مسح Cache بعد التحديث
                if (result)
                {
                    ClearProductsCache();
                }
                
                return result;
            }
        }

        public List<Category> GetAllCategories()
        {
            List<Category> categories = new List<Category>();
            
            string query = "SELECT * FROM Categories WHERE IsActive = 1 ORDER BY CategoryName";
            
            using (FbConnection conn = new FbConnection(FirebirdConnection.GetConnectionString()))
            using (FbCommand cmd = new FbCommand(query, conn))
            {
                conn.Open();
                using (FbDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        categories.Add(new Category
                        {
                            CategoryID = Convert.ToInt32(reader["CategoryID"]),
                            CategoryName = reader["CategoryName"].ToString(),
                            Description = reader["Description"] != DBNull.Value ? reader["Description"].ToString() : "",
                            IsActive = Convert.ToInt32(reader["IsActive"]) == 1
                        });
                    }
                }
            }
            
            return categories;
        }

        public List<Product> GetProductsByCategory(int categoryId)
        {
            List<Product> products = new List<Product>();
            
            // استعلام معدل لفصل المخزون المخفض عن العادي حسب الفئة
            string query = @"
                SELECT 
                    p.*, c.CATEGORYNAME,
                    supp.SUPPLIERNAME,
                    s.CURRENTSTOCK, s.IS_DISCOUNTED
                FROM PRODUCTS p
                INNER JOIN (
                    SELECT 
                        p2.PRODUCTID,
                        0 AS IS_DISCOUNTED,
                        COALESCE(SUM(f.REMAININGQTY), 0) AS CURRENTSTOCK
                    FROM PRODUCTS p2
                    LEFT JOIN INVENTORYFIFOLAYERS f ON p2.PRODUCTID = f.PRODUCTID AND COALESCE(f.SALEPRICE_OVERRIDE, 0) = 0 AND COALESCE(f.ISARCHIVED, 0) = 0
                    WHERE p2.ISACTIVE = 1 AND p2.CATEGORYID = @CategoryID
                    GROUP BY p2.PRODUCTID, IS_DISCOUNTED
                    
                    UNION ALL
                    
                    SELECT 
                        p3.PRODUCTID,
                        1 AS IS_DISCOUNTED,
                        SUM(f.REMAININGQTY) AS CURRENTSTOCK
                    FROM PRODUCTS p3
                    INNER JOIN INVENTORYFIFOLAYERS f ON p3.PRODUCTID = f.PRODUCTID AND COALESCE(f.SALEPRICE_OVERRIDE, 0) > 0 AND COALESCE(f.ISARCHIVED, 0) = 0
                    WHERE p3.ISACTIVE = 1 AND p3.CATEGORYID = @CategoryID
                    GROUP BY p3.PRODUCTID, IS_DISCOUNTED
                ) s ON p.PRODUCTID = s.PRODUCTID
                LEFT JOIN CATEGORIES c ON p.CATEGORYID = c.CATEGORYID
                LEFT JOIN SUPPLIERS supp ON p.SUPPLIERID = supp.SUPPLIERID
                WHERE p.CATEGORYID = @CategoryID AND p.ISACTIVE = 1
                ORDER BY p.PRODUCTNAME, s.IS_DISCOUNTED";
            
            using (FbConnection conn = new FbConnection(FirebirdConnection.GetConnectionString()))
            using (FbCommand cmd = new FbCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@CategoryID", categoryId);
                conn.Open();
                
                using (FbDataReader reader = cmd.ExecuteReader())
                {                    while (reader.Read())
                    {
                        bool isDiscounted = Convert.ToInt32(reader["IS_DISCOUNTED"]) == 1;
                        string productName = reader["PRODUCTNAME"].ToString();
                        if (isDiscounted) productName += " (مخفّض)";

                        products.Add(new Product
                        {
                            ProductID = Convert.ToInt32(reader["PRODUCTID"]),
                            InternalCode = reader["INTERNALCODE"].ToString(),
                            ProductName = productName,
                            CategoryID = reader["CATEGORYID"] != DBNull.Value ? (int?)Convert.ToInt32(reader["CATEGORYID"]) : null,
                            CategoryName = reader["CATEGORYNAME"] != DBNull.Value ? reader["CATEGORYNAME"].ToString() : "",
                            SupplierID = reader["SUPPLIERID"] != DBNull.Value ? (int?)Convert.ToInt32(reader["SUPPLIERID"]) : null,
                            SupplierName = reader["SUPPLIERNAME"] != DBNull.Value ? reader["SUPPLIERNAME"].ToString() : "",
                            MinimumStock = Convert.ToDecimal(reader["MINIMUMSTOCK"]),
                            ProfitMargin = Convert.ToDecimal(reader["PROFITMARGIN"]),
                            IsActive = Convert.ToInt32(reader["ISACTIVE"]) == 1,
                            CurrentStock = Convert.ToDecimal(reader["CURRENTSTOCK"]),
                            HasSupplierDiscount = isDiscounted
                        });
                    }
                }
            }
            
            return products;
        }

        public int AddQuickProduct(string productName, string barcode, int? categoryId, decimal purchasePrice, decimal salePrice, decimal minStock)
        {
            // إنشاء كود داخلي تلقائي
            string internalCode = "PRD" + DateTime.Now.Ticks.ToString().Substring(8);
            
            string insertProductQuery = @"INSERT INTO Products (InternalCode, Barcode, ProductName, CategoryID, MinimumStock, IsActive)
                                         VALUES (@InternalCode, @Barcode, @ProductName, @CategoryID, @MinStockLevel, 1)
                                         RETURNING ProductID";
            
            string insertUnitQuery = @"INSERT INTO ProductUnits (ProductID, UnitName, UnitNameEnglish, ConversionFactor, IsBaseUnit, PurchasePrice, SalePrice, MinSalePrice, IsActive)
                                      VALUES (@ProductID, 'قطعة', 'Piece', 1.0, 1, @PurchasePrice, @SalePrice, @MinSalePrice, 1)";
            
            using (FbConnection conn = new FbConnection(FirebirdConnection.GetConnectionString()))
            {
                conn.Open();
                using (FbTransaction transaction = conn.BeginTransaction())
                {
                    try
                    {
                        int productId;
                        
                        // إضافة المنتج
                        using (FbCommand cmd = new FbCommand(insertProductQuery, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@InternalCode", internalCode);
                            cmd.Parameters.AddWithValue("@Barcode", (object)barcode ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@ProductName", productName);
                            cmd.Parameters.AddWithValue("@CategoryID", (object)categoryId ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@MinStockLevel", minStock);
                            
                            productId = Convert.ToInt32(cmd.ExecuteScalar());
                        }
                        
                        // إضافة وحدة أساسية
                        using (FbCommand cmd = new FbCommand(insertUnitQuery, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@ProductID", productId);
                            cmd.Parameters.AddWithValue("@PurchasePrice", purchasePrice);
                            cmd.Parameters.AddWithValue("@SalePrice", salePrice);
                            cmd.Parameters.AddWithValue("@MinSalePrice", salePrice * 0.9m);
                            
                            cmd.ExecuteNonQuery();
                        }
                        
                        transaction.Commit();
                        return productId;
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        public ProductDetails GetProductDetails(int productId, int adjCount = 0)
        {
            try
            {
                ProductDetails details = new ProductDetails();
                
                using (FbConnection conn = new FbConnection(FirebirdConnection.GetConnectionString()))
                {
                    conn.Open();
                    
                    // ── 1. بيانات المنتج الأساسية + الكمية حسب adjCount ──────────
                    // adjCount=0 → عادي (طبقات بدون SALEPRICE_OVERRIDE)
                    // adjCount>0 → مخفض (طبقات ADJ_COUNT = adjCount)
                    string stockSubquery = adjCount == 0
                        ? @"(SELECT COALESCE(SUM(f.REMAININGQTY),0)
                             FROM INVENTORYFIFOLAYERS f
                             WHERE f.PRODUCTID = p.PRODUCTID
                               AND COALESCE(f.ISARCHIVED,0) = 0
                               AND COALESCE(f.ADJ_COUNT,0) = 0
                               AND COALESCE(f.SALEPRICE_OVERRIDE,0) = 0)"
                        : $@"(SELECT COALESCE(SUM(f.REMAININGQTY),0)
                              FROM INVENTORYFIFOLAYERS f
                              WHERE f.PRODUCTID = p.PRODUCTID
                                AND COALESCE(f.ISARCHIVED,0) = 0
                                AND f.ADJ_COUNT = {adjCount})";

                    string productQuery = $@"
                        SELECT p.PRODUCTID, p.INTERNALCODE, p.PRODUCTNAME, p.CATEGORYID, p.SUPPLIERID,
                               p.MINIMUMSTOCK, p.PROFITMARGIN, p.ISACTIVE,
                               c.CATEGORYNAME, s.SUPPLIERNAME,
                               {stockSubquery} AS CURRENTSTOCK
                        FROM PRODUCTS p
                        LEFT JOIN CATEGORIES c ON p.CATEGORYID = c.CATEGORYID
                        LEFT JOIN SUPPLIERS s ON p.SUPPLIERID = s.SUPPLIERID
                        WHERE p.PRODUCTID = @ProductID";
                    
                    using (FbCommand cmd = new FbCommand(productQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@ProductID", productId);
                        using (FbDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                details.Product = new Product
                                {
                                    ProductID    = Convert.ToInt32(reader["PRODUCTID"]),
                                    InternalCode = reader["INTERNALCODE"].ToString(),
                                    ProductName  = reader["PRODUCTNAME"].ToString(),
                                    CategoryID   = reader["CATEGORYID"]   != DBNull.Value ? Convert.ToInt32(reader["CATEGORYID"])   : (int?)null,
                                    CategoryName = reader["CATEGORYNAME"] != DBNull.Value ? reader["CATEGORYNAME"].ToString()       : "",
                                    SupplierID   = reader["SUPPLIERID"]   != DBNull.Value ? Convert.ToInt32(reader["SUPPLIERID"])   : (int?)null,
                                    SupplierName = reader["SUPPLIERNAME"] != DBNull.Value ? reader["SUPPLIERNAME"].ToString()       : "",
                                    MinimumStock = Convert.ToDecimal(reader["MINIMUMSTOCK"]),
                                    ProfitMargin = Convert.ToDecimal(reader["PROFITMARGIN"]),
                                    CurrentStock = Convert.ToDecimal(reader["CURRENTSTOCK"]),
                                    IsActive     = Convert.ToInt32(reader["ISACTIVE"]) == 1,
                                    AdjCount     = adjCount
                                };
                            }
                            else
                            {
                                throw new Exception($"لم يتم العثور على منتج بالمعرف: {productId}");
                            }
                        }
                    }
                    
                    // ── 2. الوحدات ────────────────────────────────────────────
                    string unitsQuery = @"
                        SELECT pu.UNITID, pu.UNITNAME, pu.CONVERSIONFACTOR, pu.ISBASEUNIT, pu.DISPLAYORDER,
                               COUNT(pup.PRICEID) AS PRICESCOUNT
                        FROM PRODUCTUNITS pu
                        LEFT JOIN PRODUCTUNITPRICES pup ON pu.UNITID = pup.UNITID AND pup.ISACTIVE = 1
                        WHERE pu.PRODUCTID = @ProductID AND pu.ISACTIVE = 1
                        GROUP BY pu.UNITID, pu.UNITNAME, pu.CONVERSIONFACTOR, pu.ISBASEUNIT, pu.DISPLAYORDER
                        ORDER BY pu.DISPLAYORDER, pu.CONVERSIONFACTOR DESC";
                    
                    using (FbCommand cmd = new FbCommand(unitsQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@ProductID", productId);
                        using (FbDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                decimal factor = Convert.ToDecimal(reader["CONVERSIONFACTOR"]);
                                details.Units.Add(new ProductUnitDetails
                                {
                                    UnitID           = Convert.ToInt32(reader["UNITID"]),
                                    UnitName         = reader["UNITNAME"].ToString(),
                                    ConversionFactor = factor,
                                    IsBaseUnit       = Convert.ToInt32(reader["ISBASEUNIT"]) == 1,
                                    PricesCount      = Convert.ToInt32(reader["PRICESCOUNT"]),
                                    StockInUnit      = factor > 0 ? details.Product.CurrentStock / factor : 0
                                });
                            }
                        }
                    }
                    
                    // ── 3. الأسعار حسب adjCount ───────────────────────────────
                    // adjCount=0 → أسعار عادية من PRODUCTUNITPRICES
                    // adjCount>0 → أسعار مخفضة من INVENTORYFIFOLAYERS (SALEPRICE_OVERRIDE / W / WW / R)
                    if (adjCount == 0)
                    {
                        // أسعار عادية
                        string pricesQuery = @"
                            SELECT pup.PURCHASEPRICE, pup.SALEPRICE, pup.MINSALEPRICE,
                                   pup.PROFITAMOUNT, pup.PROFITPERCENTAGE,
                                   COALESCE(pc.CATEGORYNAMEARABIC, pc.CATEGORYNAME) AS CATEGORYNAME,
                                   pu.UNITNAME
                            FROM PRODUCTUNITPRICES pup
                            INNER JOIN PRICECATEGORIES pc ON pup.PRICECATEGORYID = pc.CATEGORYID
                            INNER JOIN PRODUCTUNITS pu ON pup.UNITID = pu.UNITID
                            WHERE pup.PRODUCTID = @ProductID AND pup.ISACTIVE = 1
                            ORDER BY pu.DISPLAYORDER, pc.DISPLAYORDER";
                        
                        using (FbCommand cmd = new FbCommand(pricesQuery, conn))
                        {
                            cmd.Parameters.AddWithValue("@ProductID", productId);
                            using (FbDataReader reader = cmd.ExecuteReader())
                            {
                                while (reader.Read())
                                {
                                    details.Prices.Add(new ProductPriceDetails
                                    {
                                        UnitName         = reader["UNITNAME"].ToString(),
                                        CategoryName     = reader["CATEGORYNAME"].ToString(),
                                        PurchasePrice    = Convert.ToDecimal(reader["PURCHASEPRICE"]),
                                        SalePrice        = Convert.ToDecimal(reader["SALEPRICE"]),
                                        MinSalePrice     = Convert.ToDecimal(reader["MINSALEPRICE"]),
                                        ProfitAmount     = Convert.ToDecimal(reader["PROFITAMOUNT"]),
                                        ProfitPercentage = Convert.ToDecimal(reader["PROFITPERCENTAGE"])
                                    });
                                }
                            }
                        }
                    }
                    else
                    {
                        // أسعار مخفضة من INVENTORYFIFOLAYERS
                        string discPricesQuery = $@"
                            SELECT FIRST 1
                                f.UNITCOST,
                                COALESCE(f.SALEPRICE_OVERRIDE, 0) AS SALEPRICE_R,
                                COALESCE(f.W_PRICE_OVERRIDE,   0) AS SALEPRICE_W,
                                COALESCE(f.WW_PRICE_OVERRIDE,  0) AS SALEPRICE_WW
                            FROM INVENTORYFIFOLAYERS f
                            WHERE f.PRODUCTID = @ProductID
                              AND f.ADJ_COUNT = {adjCount}
                              AND COALESCE(f.ISARCHIVED,0) = 0
                              AND COALESCE(f.REMAININGQTY,0) > 0
                            ORDER BY f.LAYERDATE DESC";

                        decimal unitCost = 0, priceR = 0, priceW = 0, priceWW = 0;
                        using (FbCommand cmd = new FbCommand(discPricesQuery, conn))
                        {
                            cmd.Parameters.AddWithValue("@ProductID", productId);
                            using (FbDataReader reader = cmd.ExecuteReader())
                            {
                                if (reader.Read())
                                {
                                    unitCost = Convert.ToDecimal(reader["UNITCOST"]);
                                    priceR   = Convert.ToDecimal(reader["SALEPRICE_R"]);
                                    priceW   = Convert.ToDecimal(reader["SALEPRICE_W"]);
                                    priceWW  = Convert.ToDecimal(reader["SALEPRICE_WW"]);
                                }
                            }
                        }

                        // جلب الوحدات لبناء الأسعار لكل وحدة
                        foreach (var unit in details.Units)
                        {
                            decimal ratio = unit.ConversionFactor > 0 ? unit.ConversionFactor : 1m;
                            // تجزئة
                            if (priceR > 0)
                                details.Prices.Add(new ProductPriceDetails
                                {
                                    UnitName         = unit.UnitName,
                                    CategoryName     = "تجزئة",
                                    PurchasePrice    = Math.Round(unitCost * ratio, 2),
                                    SalePrice        = Math.Round(priceR   * ratio, 2),
                                    MinSalePrice     = Math.Round(priceR   * ratio * 0.9m, 2),
                                    ProfitAmount     = Math.Round((priceR - unitCost) * ratio, 2),
                                    ProfitPercentage = unitCost > 0 ? Math.Round((priceR - unitCost) / unitCost * 100, 2) : 0
                                });
                            // جملة
                            if (priceW > 0)
                                details.Prices.Add(new ProductPriceDetails
                                {
                                    UnitName         = unit.UnitName,
                                    CategoryName     = "جملة",
                                    PurchasePrice    = Math.Round(unitCost * ratio, 2),
                                    SalePrice        = Math.Round(priceW   * ratio, 2),
                                    MinSalePrice     = Math.Round(priceW   * ratio * 0.9m, 2),
                                    ProfitAmount     = Math.Round((priceW - unitCost) * ratio, 2),
                                    ProfitPercentage = unitCost > 0 ? Math.Round((priceW - unitCost) / unitCost * 100, 2) : 0
                                });
                            // جملة الجملة
                            if (priceWW > 0)
                                details.Prices.Add(new ProductPriceDetails
                                {
                                    UnitName         = unit.UnitName,
                                    CategoryName     = "جملة الجملة",
                                    PurchasePrice    = Math.Round(unitCost * ratio, 2),
                                    SalePrice        = Math.Round(priceWW  * ratio, 2),
                                    MinSalePrice     = Math.Round(priceWW  * ratio * 0.9m, 2),
                                    ProfitAmount     = Math.Round((priceWW - unitCost) * ratio, 2),
                                    ProfitPercentage = unitCost > 0 ? Math.Round((priceWW - unitCost) / unitCost * 100, 2) : 0
                                });
                        }
                    }
                }
                
                return details;
            }
            catch (Exception ex)
            {
                throw new Exception($"خطأ في جلب تفاصيل المنتج: {ex.Message}", ex);
            }
        }

        // دالة جديدة لجلب بيانات المنتج للتعديل
        public ProductEditData GetProductForEdit(int productId)
        {
            try
            {
                ProductEditData editData = new ProductEditData();
                
                using (FbConnection conn = new FbConnection(FirebirdConnection.GetConnectionString()))
                {
                    conn.Open();
                    
                    // جلب معلومات المنتج الأساسية
                    string productQuery = @"
                        SELECT p.PRODUCTID, p.INTERNALCODE, p.PRODUCTNAME, p.CATEGORYID, 
                               p.MINIMUMSTOCK, p.PROFITMARGIN, p.ISACTIVE
                        FROM PRODUCTS p
                        WHERE p.PRODUCTID = @ProductID";
                    
                    using (FbCommand cmd = new FbCommand(productQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@ProductID", productId);
                        using (FbDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                editData.ProductID = Convert.ToInt32(reader["PRODUCTID"]);
                                editData.InternalCode = reader["INTERNALCODE"].ToString();
                                editData.ProductName = reader["PRODUCTNAME"].ToString();
                                editData.CategoryID = reader["CATEGORYID"] != DBNull.Value ? Convert.ToInt32(reader["CATEGORYID"]) : (int?)null;
                                editData.MinimumStock = Convert.ToDecimal(reader["MINIMUMSTOCK"]);
                                editData.ProfitMargin = Convert.ToDecimal(reader["PROFITMARGIN"]);
                                editData.IsActive = Convert.ToInt32(reader["ISACTIVE"]) == 1;
                            }
                            else
                            {
                                throw new Exception($"لم يتم العثور على منتج بالمعرف: {productId}");
                            }
                        }
                    }
                    
                    // جلب الوحدات مع معاملات التحويل
                    string unitsQuery = @"
                        SELECT pu.UNITID, pu.UNITNAME, pu.CONVERSIONFACTOR, pu.ISBASEUNIT, pu.DISPLAYORDER
                        FROM PRODUCTUNITS pu
                        WHERE pu.PRODUCTID = @ProductID AND pu.ISACTIVE = 1
                        ORDER BY pu.DISPLAYORDER";
                    
                    using (FbCommand cmd = new FbCommand(unitsQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@ProductID", productId);
                        using (FbDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                editData.Units.Add(new ProductUnitEditData
                                {
                                    UnitID = Convert.ToInt32(reader["UNITID"]),
                                    UnitName = reader["UNITNAME"].ToString(),
                                    ConversionFactor = Convert.ToDecimal(reader["CONVERSIONFACTOR"]),
                                    IsBaseUnit = Convert.ToInt32(reader["ISBASEUNIT"]) == 1,
                                    DisplayOrder = Convert.ToInt32(reader["DISPLAYORDER"])
                                });
                            }
                        }
                    }
                    
                    // جلب الأسعار
                    string pricesQuery = @"
                        SELECT pup.UNITID, pup.PRICECATEGORYID, pup.PURCHASEPRICE, pup.SALEPRICE,
                               pu.UNITNAME, pc.CATEGORYNAME, pc.CATEGORYNAMEARABIC
                        FROM PRODUCTUNITPRICES pup
                        INNER JOIN PRODUCTUNITS pu ON pup.UNITID = pu.UNITID
                        INNER JOIN PRICECATEGORIES pc ON pup.PRICECATEGORYID = pc.CATEGORYID
                        WHERE pup.PRODUCTID = @ProductID AND pup.ISACTIVE = 1
                        ORDER BY pu.DISPLAYORDER, pc.DISPLAYORDER";
                    
                    using (FbCommand cmd = new FbCommand(pricesQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@ProductID", productId);
                        using (FbDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                editData.Prices.Add(new ProductPriceEditData
                                {
                                    UnitID = Convert.ToInt32(reader["UNITID"]),
                                    UnitName = reader["UNITNAME"].ToString(),
                                    PriceCategoryID = Convert.ToInt32(reader["PRICECATEGORYID"]),
                                    CategoryName = reader["CATEGORYNAME"].ToString(),
                                    CategoryNameArabic = reader["CATEGORYNAMEARABIC"] != DBNull.Value ? reader["CATEGORYNAMEARABIC"].ToString() : reader["CATEGORYNAME"].ToString(),
                                    PurchasePrice = Convert.ToDecimal(reader["PURCHASEPRICE"]),
                                    SalePrice = Convert.ToDecimal(reader["SALEPRICE"])
                                });
                            }
                        }
                    }
                }
                
                return editData;
            }
            catch (Exception ex)
            {
                throw new Exception($"خطأ في جلب بيانات المنتج للتعديل: {ex.Message}", ex);
            }
        }

        // دالة ذكية لحساب المخزون حسب الوحدات المتاحة
        // ملاحظة: totalStock هو الكمية بالوحدة الأساسية (IsBaseUnit = 1)
        // ConversionFactor يمثل: كم وحدة أساسية في هذه الوحدة
        // مثال: كرتون ConversionFactor=20 يعني كل كرتون = 20 باكت (الوحدة الأساسية)
        // مثال: 1 كرتون + 10 باكت = 30 باكت (لا نعرض 1.5 كرتون)
        private (int Level1, int Level2, int Level3, string DisplayText, string Unit1Name, string Unit2Name, string Unit3Name) CalculateSmartStockBreakdown(int productId, decimal totalStock, FbConnection conn)
        {
            try
            {
                // جلب جميع الوحدات مرتبة حسب DISPLAYORDER ثم CONVERSIONFACTOR (للحفاظ على الترتيب المنطقي)
                string unitsQuery = @"
                    SELECT UNITID, UNITNAME, CONVERSIONFACTOR, ISBASEUNIT, DISPLAYORDER
                    FROM PRODUCTUNITS
                    WHERE PRODUCTID = @ProductID AND ISACTIVE = 1
                    ORDER BY DISPLAYORDER, CONVERSIONFACTOR DESC";
                
                List<(string UnitName, decimal Factor, bool IsBase, int DisplayOrder)> units = new List<(string, decimal, bool, int)>();
                
                using (FbCommand cmd = new FbCommand(unitsQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@ProductID", productId);
                    using (FbDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            units.Add((
                                reader["UNITNAME"].ToString(),
                                Convert.ToDecimal(reader["CONVERSIONFACTOR"]),
                                Convert.ToInt32(reader["ISBASEUNIT"]) == 1,
                                Convert.ToInt32(reader["DISPLAYORDER"])
                            ));
                        }
                    }
                }
                
                // إذا لم توجد وحدات، نعرض الرقم كما هو بالوحدة الأساسية
                if (units.Count == 0)
                {
                    return (0, 0, (int)totalStock, $"{totalStock:N0} قطعة", "", "", "قطعة");
                }
                
                // إذا كانت وحدة واحدة فقط - نعرض بالوحدة الأساسية فقط
                if (units.Count == 1)
                {
                    int displayStock = (int)totalStock;
                    return (displayStock, 0, 0, $"{displayStock:N0} {units[0].UnitName}", units[0].UnitName, "", "");
                }
                
                // حساب هرمي للوحدات (من الأكبر إلى الأصغر) - totalStock بالوحدة الأساسية (قطعة)
                // CONVERSIONFACTOR: عدد الوحدات الأساسية في هذه الوحدة
                // مثال: كرتون CONVERSIONFACTOR=120 يعني كل كرتون = 120 قطعة
                decimal remaining = totalStock;
                int level1 = 0, level2 = 0, level3 = 0;
                string unit1Name = "", unit2Name = "", unit3Name = "";
                List<string> displayParts = new List<string>();
                
                // المستوى الأول (الوحدة الأكبر) - عدد صحيح فقط
                if (units.Count >= 1)
                {
                    unit1Name = units[0].UnitName;
                    if (units[0].Factor > 1 && !units[0].IsBase)
                    {
                        // كم وحدة كبيرة كاملة في المخزون؟ (بدون كسور)
                        level1 = (int)(remaining / units[0].Factor);
                        // الباقي بالوحدة الأساسية
                        remaining = remaining - (level1 * units[0].Factor);
                        if (level1 > 0)
                            displayParts.Add($"{level1} {unit1Name}");
                    }
                    else
                    {
                        // إذا كان معامل التحويل = 1 أو هو الوحدة الأساسية
                        level1 = (int)remaining;
                        if (level1 > 0)
                            displayParts.Add($"{level1} {unit1Name}");
                        remaining = 0;
                    }
                }
                
                // المستوى الثاني - عدد صحيح فقط
                if (units.Count >= 2 && remaining > 0)
                {
                    unit2Name = units[1].UnitName;
                    if (units[1].Factor > 1 && !units[1].IsBase)
                    {
                        level2 = (int)(remaining / units[1].Factor);
                        remaining = remaining - (level2 * units[1].Factor);
                        if (level2 > 0)
                            displayParts.Add($"{level2} {unit2Name}");
                    }
                    else
                    {
                        // الوحدة الأساسية
                        level2 = (int)remaining;
                        if (level2 > 0)
                            displayParts.Add($"{level2} {unit2Name}");
                        remaining = 0;
                    }
                }
                
                // المستوى الثالث - عدد صحيح فقط (عادة الوحدة الأساسية)
                if (units.Count >= 3 && remaining > 0)
                {
                    unit3Name = units[2].UnitName;
                    level3 = (int)remaining;
                    if (level3 > 0)
                        displayParts.Add($"{level3} {unit3Name}");
                }
                else if (remaining > 0 && units.Count >= 1)
                {
                    // إذا بقي شيء ولم نصل للوحدة الأساسية بعد
                    string baseUnitNameForRemaining = "";
                    foreach (var unit in units)
                    {
                        if (unit.IsBase)
                        {
                            baseUnitNameForRemaining = unit.UnitName;
                            break;
                        }
                    }
                    if (string.IsNullOrEmpty(baseUnitNameForRemaining))
                        baseUnitNameForRemaining = "قطعة";
                    
                    level3 = (int)remaining;
                    if (level3 > 0)
                        displayParts.Add($"{level3} {baseUnitNameForRemaining}");
                }
                
                // إذا لم يكن هناك أي عرض، نعرض صفر بالوحدة الأساسية
                string baseUnitNameForDisplay = "";
                foreach (var unit in units)
                {
                    if (unit.IsBase)
                    {
                        baseUnitNameForDisplay = unit.UnitName;
                        break;
                    }
                }
                if (string.IsNullOrEmpty(baseUnitNameForDisplay))
                    baseUnitNameForDisplay = units[units.Count - 1].UnitName;
                string displayText = displayParts.Count > 0 ? string.Join(" + ", displayParts) : $"0 {baseUnitNameForDisplay}";
                
                return (level1, level2, level3, displayText, unit1Name, unit2Name, unit3Name);
            }
            catch (Exception ex)
            {
                // في حالة الخطأ، نعرض الرقم الإجمالي بالوحدة الأساسية
                return (0, 0, (int)totalStock, $"{totalStock:N0} قطعة (خطأ: {ex.Message})", "", "", "قطعة");
            }
        }
    }
}
