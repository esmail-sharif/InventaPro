using System;
using System.Collections.Generic;
using System.Text;
using FirebirdSql.Data.FirebirdClient;
using InventaPro.DAL;

namespace InventaPro.Helpers
{
    /// <summary>
    /// كلاس مساعد للتحويل بين الوحدات
    /// </summary>
    public static class UnitConverter
    {
        /// <summary>
        /// تحويل من أي وحدة إلى الوحدة الأساسية (القطعة)
        /// </summary>
        public static decimal ToBaseUnit(decimal quantity, decimal conversionFactor)
        {
            return quantity * conversionFactor;
        }
        
        /// <summary>
        /// تحويل من الوحدة الأساسية إلى وحدة محددة
        /// </summary>
        public static decimal FromBaseUnit(decimal baseQuantity, decimal conversionFactor)
        {
            if (conversionFactor == 0)
                return 0;
            return baseQuantity / conversionFactor;
        }
        
        /// <summary>
        /// جلب جميع وحدات منتج معين
        /// </summary>
        public static List<ProductUnitItem> GetProductUnits(int productId)
        {
            var units = new List<ProductUnitItem>();
            
            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    string query = @"
                        SELECT UNITID, UNITNAME, UNITNAMEENGLISH, CONVERSIONFACTOR, 
                               ISBASEUNIT, PURCHASEPRICE, SALEPRICE, MINSALEPRICE
                        FROM PRODUCTUNITS
                        WHERE PRODUCTID = @ProductID AND ISACTIVE = 1
                        ORDER BY DISPLAYORDER, CONVERSIONFACTOR DESC";
                    
                    var cmd = new FbCommand(query, conn);
                    cmd.Parameters.AddWithValue("@ProductID", productId);
                    var reader = cmd.ExecuteReader();
                    
                    while (reader.Read())
                    {
                        units.Add(new ProductUnitItem
                        {
                            UnitID = reader.GetInt32(0),
                            UnitName = reader.GetString(1),
                            UnitNameEnglish = reader.IsDBNull(2) ? "" : reader.GetString(2),
                            ConversionFactor = reader.GetDecimal(3),
                            IsBaseUnit = reader.GetInt16(4) == 1,
                            PurchasePrice = reader.GetDecimal(5),
                            SalePrice = reader.GetDecimal(6),
                            MinSalePrice = reader.GetDecimal(7)
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"خطأ في جلب وحدات المنتج: {ex.Message}");
            }
            
            return units;
        }
        
        /// <summary>
        /// جلب الوحدة الأساسية لمنتج معين
        /// </summary>
        public static ProductUnitItem GetBaseUnit(int productId)
        {
            var units = GetProductUnits(productId);
            return units.Find(u => u.IsBaseUnit) ?? (units.Count > 0 ? units[units.Count - 1] : null);
        }
        
        /// <summary>
        /// عرض المخزون بجميع الوحدات المتاحة
        /// </summary>
        public static string FormatStock(int productId, decimal baseStock)
        {
            var units = GetProductUnits(productId);
            if (units.Count == 0)
                return $"{baseStock:N2} قطعة";
            
            var result = new StringBuilder();
            result.AppendLine($"المخزون الكلي: {baseStock:N2} قطعة");
            result.AppendLine("التفاصيل:");
            
            foreach (var unit in units)
            {
                decimal qty = FromBaseUnit(baseStock, unit.ConversionFactor);
                result.AppendLine($"  • {qty:N2} {unit.UnitName}");
            }
            
            return result.ToString();
        }
        
        /// <summary>
        /// حساب المخزون المتبقي بعد عملية بيع/شراء
        /// </summary>
        public static decimal CalculateRemainingStock(decimal currentStock, decimal quantity, 
                                                      decimal conversionFactor, bool isAddition)
        {
            decimal baseQuantity = ToBaseUnit(quantity, conversionFactor);
            return isAddition ? currentStock + baseQuantity : currentStock - baseQuantity;
        }
        
        /// <summary>
        /// التحقق من توفر المخزون الكافي
        /// </summary>
        public static bool IsStockAvailable(int productId, decimal requiredQuantity, 
                                           decimal conversionFactor, out decimal currentStock)
        {
            currentStock = 0;
            
            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();
                    string query = @"
                        SELECT COALESCE(SUM(QUANTITY), 0)
                        FROM STOCKTRANSACTIONS
                        WHERE PRODUCTID = @ProductID";
                    
                    var cmd = new FbCommand(query, conn);
                    cmd.Parameters.AddWithValue("@ProductID", productId);
                    var result = cmd.ExecuteScalar();
                    currentStock = result != null ? Convert.ToDecimal(result) : 0;
                }
                
                decimal requiredBaseQuantity = ToBaseUnit(requiredQuantity, conversionFactor);
                return currentStock >= requiredBaseQuantity;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"خطأ في التحقق من المخزون: {ex.Message}");
                return false;
            }
        }
        
        /// <summary>
        /// تحويل السعر من وحدة إلى أخرى
        /// </summary>
        public static decimal ConvertPrice(decimal price, decimal fromConversionFactor, 
                                          decimal toConversionFactor)
        {
            if (toConversionFactor == 0)
                return 0;
            
            // تحويل السعر إلى سعر الوحدة الأساسية
            decimal basePricePerUnit = price / fromConversionFactor;
            
            // تحويل إلى الوحدة المطلوبة
            return basePricePerUnit * toConversionFactor;
        }
    }
}
