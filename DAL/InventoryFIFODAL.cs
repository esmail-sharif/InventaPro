using System;
using System.Collections.Generic;
using FirebirdSql.Data.FirebirdClient;

namespace InventaPro.DAL
{
    public class ConsumedLayerInfo
    {
        public int LayerID { get; set; }
        public decimal Quantity { get; set; }
        public decimal UnitCost { get; set; }
        public string BatchNumber { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public int AdjustmentCount { get; set; }
    }

    public class ConsumeResult
    {
        public decimal TotalCost { get; set; }
        public List<ConsumedLayerInfo> ConsumedLayers { get; set; } = new List<ConsumedLayerInfo>();
    }

    /// <summary>
    /// طبقات FIFO للمخزون: أول وارد أول صادر (تقييم تكلفة البيع).
    /// </summary>
    public class InventoryFIFODAL
    {
        /// <summary>إضافة طبقة (شراء أو مرتجع بيع) مع دعم دمج الكميات المرتجعة وتتبع الدفعات.</summary>
        public void AddLayer(FbConnection conn, FbTransaction transaction, int productId, string referenceType, int referenceId, int? referenceDetailId, DateTime? layerDate, decimal quantity, decimal unitCost, decimal? rOverride = null, decimal? wOverride = null, decimal? wwOverride = null, int? supplierId = null, string batchNumber = null, DateTime? expiryDate = null, int adjCount = 0)
        {
            if (quantity <= 0) return;

            // إذا كانت حركة مرتجع مبيعات، نحاول البحث عن طبقة مطابقة لدمج الكمية فيها
            if (referenceType == "SaleReturn")
            {
                string findSql = @"
                    SELECT FIRST 1 LAYERID, QUANTITY, REMAININGQTY 
                    FROM INVENTORYFIFOLAYERS 
                    WHERE PRODUCTID = @ProductID 
                      AND COALESCE(BATCHNUMBER, '') = @BatchNumber 
                      AND COALESCE(ADJ_COUNT, 0) = @AdjCount 
                    ORDER BY ISARCHIVED ASC, LAYERID DESC"; // نفضل الطبقات غير المؤرشفة أولاً، ثم الأحدث

                using (var cmdFind = new FbCommand(findSql, conn, transaction))
                {
                    cmdFind.Parameters.AddWithValue("@ProductID", productId);
                    cmdFind.Parameters.AddWithValue("@BatchNumber", batchNumber ?? "");
                    cmdFind.Parameters.AddWithValue("@AdjCount", adjCount);
                    
                    using (var reader = cmdFind.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            int layerId = reader.GetInt32(0);
                            decimal oldQty = reader.GetDecimal(1);
                            decimal oldRem = reader.GetDecimal(2);

                            string updateSql = "UPDATE INVENTORYFIFOLAYERS SET QUANTITY = @NewQty, REMAININGQTY = @NewRem, ISARCHIVED = 0 WHERE LAYERID = @Id";
                            using (var cmdUpdate = new FbCommand(updateSql, conn, transaction))
                            {
                                cmdUpdate.Parameters.AddWithValue("@NewQty", oldQty + quantity);
                                cmdUpdate.Parameters.AddWithValue("@NewRem", oldRem + quantity);
                                cmdUpdate.Parameters.AddWithValue("@Id", layerId);
                                cmdUpdate.ExecuteNonQuery();
                                return; // تم الدمج بنجاح، نخرج من الدالة
                            }
                        }
                    }
                }
            }

            // إذا لم يتم الدمج (أو كانت حركة شراء)، ننشئ طبقة جديدة
            decimal? salePriceOverride = (rOverride.HasValue && rOverride.Value > 0) ? rOverride : null;

            string sql = @"
                INSERT INTO INVENTORYFIFOLAYERS (PRODUCTID, REFERENCETYPE, REFERENCEID, REFERENCEDETAILID, LAYERDATE, QUANTITY, UNITCOST, REMAININGQTY, R_PRICE_OVERRIDE, W_PRICE_OVERRIDE, WW_PRICE_OVERRIDE, SALEPRICE_OVERRIDE, SUPPLIERID, BATCHNUMBER, EXPIRYDATE, ADJ_COUNT)
                VALUES (@ProductID, @RefType, @RefId, @RefDetailId, @LayerDate, @Qty, @UnitCost, @RemainingQty, @ROverride, @WOverride, @WWOverride, @SalePriceOverride, @SupplierID, @BatchNumber, @ExpiryDate, @AdjCount)";
            using (var cmd = new FbCommand(sql, conn, transaction))
            {
                cmd.Parameters.AddWithValue("@ProductID", productId);
                cmd.Parameters.AddWithValue("@RefType", referenceType ?? "");
                cmd.Parameters.AddWithValue("@RefId", referenceId);
                cmd.Parameters.AddWithValue("@RefDetailId", (object)referenceDetailId ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@LayerDate", layerDate ?? DateTime.Now);
                cmd.Parameters.AddWithValue("@Qty", quantity);
                cmd.Parameters.AddWithValue("@UnitCost", unitCost);
                cmd.Parameters.AddWithValue("@RemainingQty", quantity);
                cmd.Parameters.AddWithValue("@ROverride", (object)rOverride ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@WOverride", (object)wOverride ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@WWOverride", (object)wwOverride ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@SalePriceOverride", (object)salePriceOverride ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@SupplierID", (object)supplierId ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@BatchNumber", (object)batchNumber ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@ExpiryDate", (object)expiryDate ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@AdjCount", adjCount);
                cmd.ExecuteNonQuery();
            }
        }

        /// <summary>استهلاك كمية بأقدم الطبقات (FIFO) وإرجاع النتيجة مع بيانات الدفعات المستهلكة.</summary>
        public ConsumeResult ConsumeFIFO(FbConnection conn, FbTransaction transaction, int productId, decimal quantityRequired)
        {
            var result = new ConsumeResult();
            if (quantityRequired <= 0) return result;

            const string selectSql = @"
                SELECT f.LAYERID, f.REMAININGQTY, f.UNITCOST, f.BATCHNUMBER, f.EXPIRYDATE, COALESCE(f.ADJ_COUNT, 0) AS ADJ_COUNT
                FROM INVENTORYFIFOLAYERS f
                WHERE f.PRODUCTID = @ProductID AND f.REMAININGQTY > 0 AND COALESCE(f.ISARCHIVED, 0) = 0
                ORDER BY f.LAYERDATE, f.LAYERID";

            var rows = new List<ConsumedLayerInfo>();
            using (var selectCmd = new FbCommand(selectSql, conn, transaction))
            {
                selectCmd.Parameters.AddWithValue("@ProductID", productId);
                using (var reader = selectCmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        rows.Add(new ConsumedLayerInfo
                        {
                            LayerID = reader.GetInt32(0),
                            Quantity = reader.GetDecimal(1),
                            UnitCost = reader.GetDecimal(2),
                            BatchNumber = reader.IsDBNull(3) ? "" : reader.GetString(3),
                            ExpiryDate = reader.IsDBNull(4) ? (DateTime?)null : reader.GetDateTime(4),
                            AdjustmentCount = reader.GetInt32(5)
                        });
                    }
                }
            }

            decimal remainingToConsume = quantityRequired;
            foreach (var row in rows)
            {
                if (remainingToConsume <= 0) break;
                decimal take = Math.Min(row.Quantity, remainingToConsume);
                
                result.TotalCost += take * row.UnitCost;
                result.ConsumedLayers.Add(new ConsumedLayerInfo
                {
                    LayerID = row.LayerID,
                    Quantity = take,
                    UnitCost = row.UnitCost,
                    BatchNumber = row.BatchNumber,
                    ExpiryDate = row.ExpiryDate,
                    AdjustmentCount = row.AdjustmentCount
                });

                remainingToConsume -= take;
                decimal newRem = row.Quantity - take;
                
                string updateSql = newRem <= 0
                    ? "UPDATE INVENTORYFIFOLAYERS SET REMAININGQTY = @Rem, ISARCHIVED = 1 WHERE LAYERID = @Id"
                    : "UPDATE INVENTORYFIFOLAYERS SET REMAININGQTY = @Rem WHERE LAYERID = @Id";
                
                using (var updateCmd = new FbCommand(updateSql, conn, transaction))
                {
                    updateCmd.Parameters.AddWithValue("@Rem", newRem);
                    updateCmd.Parameters.AddWithValue("@Id", row.LayerID);
                    updateCmd.ExecuteNonQuery();
                }
            }

            if (remainingToConsume > 0.001m)
                throw new InvalidOperationException($"المخزون غير كافٍ للمنتج {productId} (FIFO). المطلوب: {quantityRequired}, لم يُغطَ: {remainingToConsume}");

            result.TotalCost = Math.Round(result.TotalCost, 4);
            return result;
        }

        /// <summary>استهلاك كمية مع تحديد النوع: "Regular" (بدون تجاوز سعر) أو "Discounted" (بها تجاوز سعر)، أو برقم تخفيض محدد.</summary>
        public ConsumeResult ConsumeFIFOWithType(FbConnection conn, FbTransaction transaction, int productId, decimal quantityRequired, string stockType)
        {
            var result = new ConsumeResult();
            if (quantityRequired <= 0) return result;

            string selectSql = @"
                SELECT f.LAYERID, f.REMAININGQTY, f.UNITCOST, f.BATCHNUMBER, f.EXPIRYDATE, COALESCE(f.ADJ_COUNT, 0) AS ADJ_COUNT
                FROM INVENTORYFIFOLAYERS f
                WHERE f.PRODUCTID = @ProductID AND f.REMAININGQTY > 0 AND COALESCE(f.ISARCHIVED, 0) = 0";

            if (stockType == "Regular") 
                selectSql += " AND COALESCE(f.SALEPRICE_OVERRIDE, 0) = 0";
            else if (stockType == "Discounted") 
                selectSql += " AND COALESCE(f.SALEPRICE_OVERRIDE, 0) > 0";
            else if (int.TryParse(stockType, out int adjCount))
                selectSql += " AND COALESCE(f.SALEPRICE_OVERRIDE, 0) > 0 AND f.ADJ_COUNT = " + adjCount;

            selectSql += " ORDER BY f.LAYERDATE, f.LAYERID";

            var rows = new List<ConsumedLayerInfo>();
            using (var selectCmd = new FbCommand(selectSql, conn, transaction))
            {
                selectCmd.Parameters.AddWithValue("@ProductID", productId);
                using (var reader = selectCmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        rows.Add(new ConsumedLayerInfo
                        {
                            LayerID = reader.GetInt32(0),
                            Quantity = reader.GetDecimal(1),
                            UnitCost = reader.GetDecimal(2),
                            BatchNumber = reader.IsDBNull(3) ? "" : reader.GetString(3),
                            ExpiryDate = reader.IsDBNull(4) ? (DateTime?)null : reader.GetDateTime(4),
                            AdjustmentCount = reader.GetInt32(5)
                        });
                    }
                }
            }

            decimal remainingToConsume = quantityRequired;
            foreach (var row in rows)
            {
                if (remainingToConsume <= 0) break;
                decimal take = Math.Min(row.Quantity, remainingToConsume);
                
                result.TotalCost += take * row.UnitCost;
                result.ConsumedLayers.Add(new ConsumedLayerInfo
                {
                    LayerID = row.LayerID,
                    Quantity = take,
                    UnitCost = row.UnitCost,
                    BatchNumber = row.BatchNumber,
                    ExpiryDate = row.ExpiryDate,
                    AdjustmentCount = row.AdjustmentCount
                });

                remainingToConsume -= take;
                decimal newRem = row.Quantity - take;
                
                string updateSql = newRem <= 0
                    ? "UPDATE INVENTORYFIFOLAYERS SET REMAININGQTY = @Rem, ISARCHIVED = 1 WHERE LAYERID = @Id"
                    : "UPDATE INVENTORYFIFOLAYERS SET REMAININGQTY = @Rem WHERE LAYERID = @Id";
                
                using (var updateCmd = new FbCommand(updateSql, conn, transaction))
                {
                    updateCmd.Parameters.AddWithValue("@Rem", newRem);
                    updateCmd.Parameters.AddWithValue("@Id", row.LayerID);
                    updateCmd.ExecuteNonQuery();
                }
            }

            if (remainingToConsume > 0.001m)
            {
                string typeName = stockType == "Regular" ? "عادي" : (stockType == "Discounted" ? "مخفض" : "عام");
                throw new InvalidOperationException($"المخزون {typeName} غير كافٍ للمنتج {productId}. المطلوب: {quantityRequired}, المتبقي: {remainingToConsume}");
            }

            result.TotalCost = Math.Round(result.TotalCost, 4);
            return result;
        }

        public static bool FifoLayersTableExists(FbConnection conn, FbTransaction transaction = null)
        {
            FbCommand cmd = transaction != null
                ? new FbCommand(@"SELECT COUNT(*) FROM RDB$RELATIONS WHERE RDB$RELATION_NAME = 'INVENTORYFIFOLAYERS' AND RDB$SYSTEM_FLAG = 0", conn, transaction)
                : new FbCommand(@"SELECT COUNT(*) FROM RDB$RELATIONS WHERE RDB$RELATION_NAME = 'INVENTORYFIFOLAYERS' AND RDB$SYSTEM_FLAG = 0", conn);
            using (cmd)
            {
                object o = cmd.ExecuteScalar();
                return o != null && Convert.ToInt32(o) > 0;
            }
        }
    }
}