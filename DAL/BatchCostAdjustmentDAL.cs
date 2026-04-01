using System;
using System.Collections.Generic;
using FirebirdSql.Data.FirebirdClient;
using InventaPro.Models;
using InventaPro.BLL;

namespace InventaPro.DAL
{
    /// <summary>
    /// وصول بيانات تعديلات تكلفة الدفعات (BATCHCOSTADJUSTMENTS) وطبقات FIFO للعرض.
    /// </summary>
    public class BatchCostAdjustmentDAL
    {
        /// <summary>إدراج تعديل جديد (مسودة) مع رقم سند الخصم.</summary>
        public int Insert(BatchCostAdjustment adj, FbConnection conn, FbTransaction transaction)
        {
            // توليد رقم سند داخلي فريد للنظام لكل شركة
            string internalVoucher = GenerateBcaVoucherNumber(adj.SupplierID, conn, transaction);
            
            // رقم السند الذي سيتم حفظه هو رقم سند خصم الشركة المدخل يدوياً (أو الداخلي إذا كان فارغاً)
            string finalVoucher = !string.IsNullOrWhiteSpace(adj.VoucherNumber) ? adj.VoucherNumber : internalVoucher;

            // حساب رقم التعديل (AdjustmentNumber) لهذه الدفعة
            int nextAdjNumber = 1;
            using (var cmdCount = new FbCommand("SELECT COUNT(*) FROM BATCHCOSTADJUSTMENTS WHERE LAYERID = @L AND STATUS = 'Posted'", conn, transaction))
            {
                cmdCount.Parameters.AddWithValue("@L", adj.LayerID);
                nextAdjNumber = Convert.ToInt32(cmdCount.ExecuteScalar()) + 1;
            }

            const string sql = @"
                INSERT INTO BATCHCOSTADJUSTMENTS (LAYERID, SUPPLIERID, OLDCOST, NEWCOST, DIFFERENCE, SOLDQTY, REMAININGQTY, INVENTORYIMPACT, COGSIMPACT,
                                                 OLD_SALE_PRICE, NEW_SALE_PRICE, NEW_WW_PRICE, NEW_W_PRICE, NEW_R_PRICE,
                                                 APPLY_SCOPE, VOUCHERNUMBER, ADJUSTMENT_NUMBER, STATUS, CREATEDBY, CREATEDAT)
                VALUES (@LayerID, @SupplierID, @OldCost, @NewCost, @Difference, @SoldQty, @RemainingQty, @InventoryImpact, @CogsImpact,
                        @OldSalePrice, @NewSalePrice, @NewWWPrice, @NewWPrice, @NewRPrice,
                        @ApplyScope, @VoucherNumber, @AdjNumber, 'Draft', @CreatedBy, CURRENT_TIMESTAMP)
                RETURNING ADJUSTMENTID";
            using (var cmd = new FbCommand(sql, conn, transaction))
            {
                cmd.Parameters.AddWithValue("@LayerID",       adj.LayerID);
                cmd.Parameters.AddWithValue("@SupplierID",    (object)adj.SupplierID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@OldCost",       adj.OldCost);
                cmd.Parameters.AddWithValue("@NewCost",       adj.NewCost);
                cmd.Parameters.AddWithValue("@Difference",    adj.Difference);
                cmd.Parameters.AddWithValue("@SoldQty",       adj.SoldQty);
                cmd.Parameters.AddWithValue("@RemainingQty",  adj.RemainingQty);
                cmd.Parameters.AddWithValue("@InventoryImpact", adj.InventoryImpact);
                cmd.Parameters.AddWithValue("@CogsImpact",    adj.CogsImpact);
                cmd.Parameters.AddWithValue("@OldSalePrice",  adj.OldSalePrice);
                cmd.Parameters.AddWithValue("@NewSalePrice",  (object)adj.NewSalePrice ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@NewWWPrice",    (object)adj.NewWWPrice ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@NewWPrice",     (object)adj.NewWPrice ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@NewRPrice",     (object)adj.NewRPrice ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@ApplyScope",    (object)adj.ApplySalePriceScope ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@VoucherNumber", finalVoucher);
                cmd.Parameters.AddWithValue("@AdjNumber",     nextAdjNumber);
                cmd.Parameters.AddWithValue("@CreatedBy",     (object)adj.CreatedBy ?? DBNull.Value);
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        /// <summary>توليد رقم تسلسلي فريد لعملية الخصم لكل شركة (مثل BCA-5-1).</summary>
        private string GenerateBcaVoucherNumber(int? supplierId, FbConnection conn, FbTransaction transaction)
        {
            if (!supplierId.HasValue || supplierId.Value <= 0)
                return $"BCA-{DateTime.Now:yyyyMMddHHmmss}";
            
            try
            {
                // نعد كم عدد عمليات التعديل (Posted أو غيرها) المسجلة لهذا المورد لضمان التفرد لكل شركة
                int count = 0;
                using (var cmd = new FbCommand("SELECT COUNT(*) FROM BATCHCOSTADJUSTMENTS WHERE SUPPLIERID = @Sid", conn, transaction))
                {
                    cmd.Parameters.AddWithValue("@Sid", supplierId.Value);
                    count = Convert.ToInt32(cmd.ExecuteScalar()) + 1;
                }

                return $"BCA-{supplierId.Value}-{count}";
            }
            catch
            {
                return $"BCA-{DateTime.Now:yyyyMMddHHmmss}";
            }
        }

        /// <summary>جلب تعديل بالمعرّف.</summary>
        public BatchCostAdjustment GetById(int adjustmentId)
        {
            const string sql = @"
                SELECT ADJUSTMENTID, LAYERID, SUPPLIERID, OLDCOST, NEWCOST, DIFFERENCE, SOLDQTY, REMAININGQTY, INVENTORYIMPACT, COGSIMPACT,
                       COALESCE(OLD_SALE_PRICE, 0) AS OLD_SALE_PRICE,
                       COALESCE(NEW_SALE_PRICE, 0) AS NEW_SALE_PRICE, 
                       COALESCE(NEW_WW_PRICE, 0) AS NEW_WW_PRICE,
                       COALESCE(NEW_W_PRICE, 0) AS NEW_W_PRICE,
                       COALESCE(NEW_R_PRICE, 0) AS NEW_R_PRICE,
                       APPLY_SCOPE, STATUS, APPROVEDBY, APPROVEDAT, TRANSACTIONID, CREATEDBY, CREATEDAT, ADJUSTMENT_NUMBER
                FROM BATCHCOSTADJUSTMENTS WHERE ADJUSTMENTID = @Id";
            using (var conn = new FbConnection(FirebirdConnection.GetConnectionString()))
            {
                conn.Open();
                using (var cmd = new FbCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", adjustmentId);
                    using (var r = cmd.ExecuteReader())
                    {
                        if (!r.Read()) return null;
                        return MapReader(r);
                    }
                }
            }
        }

        /// <summary>جلب التعديلات حسب الحالة.</summary>
        public List<BatchCostAdjustment> GetByStatus(string status)
        {
            var list = new List<BatchCostAdjustment>();
            const string sql = @"
                SELECT ADJUSTMENTID, LAYERID, SUPPLIERID, OLDCOST, NEWCOST, DIFFERENCE, SOLDQTY, REMAININGQTY, INVENTORYIMPACT, COGSIMPACT,
                       COALESCE(OLD_SALE_PRICE, 0) AS OLD_SALE_PRICE,
                       COALESCE(NEW_SALE_PRICE, 0) AS NEW_SALE_PRICE, 
                       COALESCE(NEW_WW_PRICE, 0) AS NEW_WW_PRICE,
                       COALESCE(NEW_W_PRICE, 0) AS NEW_W_PRICE,
                       COALESCE(NEW_R_PRICE, 0) AS NEW_R_PRICE,
                       APPLY_SCOPE, STATUS, APPROVEDBY, APPROVEDAT, TRANSACTIONID, CREATEDBY, CREATEDAT, ADJUSTMENT_NUMBER
                FROM BATCHCOSTADJUSTMENTS WHERE STATUS = @Status ORDER BY CREATEDAT DESC";
            using (var conn = new FbConnection(FirebirdConnection.GetConnectionString()))
            {
                conn.Open();
                using (var cmd = new FbCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Status", status ?? "");
                    using (var r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                            list.Add(MapReader(r));
                    }
                }
            }
            return list;
        }

        /// <summary>تحديث الحالة (ومعها الموافقة إن لزم).</summary>
        public void UpdateStatus(int adjustmentId, string status, int? approvedBy, DateTime? approvedAt, FbConnection conn, FbTransaction transaction)
        {
            const string sql = @"
                UPDATE BATCHCOSTADJUSTMENTS SET STATUS = @Status, APPROVEDBY = @ApprovedBy, APPROVEDAT = @ApprovedAt WHERE ADJUSTMENTID = @Id";
            using (var cmd = new FbCommand(sql, conn, transaction))
            {
                cmd.Parameters.AddWithValue("@Status", status);
                cmd.Parameters.AddWithValue("@ApprovedBy", (object)approvedBy ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@ApprovedAt", (object)approvedAt ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Id", adjustmentId);
                cmd.ExecuteNonQuery();
            }
        }

        /// <summary>ربط التعديل بقيد محاسبي بعد الترحيل.</summary>
        public void UpdateTransactionId(int adjustmentId, int transactionId, FbConnection conn, FbTransaction transaction)
        {
            using (var cmd = new FbCommand("UPDATE BATCHCOSTADJUSTMENTS SET TRANSACTIONID = @Tid, STATUS = 'Posted' WHERE ADJUSTMENTID = @Id", conn, transaction))
            {
                cmd.Parameters.AddWithValue("@Tid", transactionId);
                cmd.Parameters.AddWithValue("@Id", adjustmentId);
                cmd.ExecuteNonQuery();
            }
        }

        /// <summary>جلب بيانات طبقة FIFO لعرضها في شاشة التعديل (مع المنتج والمورد إن وُجد).</summary>
        public FifoLayerInfo GetLayerInfo(int layerId)
        {
            const string sql = @"
                SELECT f.LAYERID, f.PRODUCTID, COALESCE(pr.PRODUCTNAME, '') AS PRODUCTNAME,
                       f.QUANTITY, f.REMAININGQTY, f.UNITCOST, f.LAYERDATE,
                       COALESCE(f.REFERENCETYPE, '') AS REFERENCETYPE, COALESCE(f.REFERENCEID, 0) AS REFERENCEID,
                       COALESCE(f.ISARCHIVED, 0) AS ISARCHIVED,
                       COALESCE(f.REFERENCEDETAILID, 0) AS REFERENCEDETAILID,
                       COALESCE(f.BATCHNUMBER, pd.BATCHNUMBER, '') AS BATCHNUMBER,
                       COALESCE(f.EXPIRYDATE, pd.EXPIRYDATE) AS EXPIRYDATE,
                       COALESCE(f.ADJ_COUNT, 0) AS ADJ_COUNT,
                       COALESCE(pu.CONVERSIONFACTOR, 1) AS PURCHASE_FACTOR
                FROM INVENTORYFIFOLAYERS f
                LEFT JOIN PRODUCTS pr ON pr.PRODUCTID = f.PRODUCTID
                LEFT JOIN PURCHASEDETAILS pd ON pd.PURCHASEDETAILID = f.REFERENCEDETAILID AND f.REFERENCETYPE = 'Purchase'
                LEFT JOIN PRODUCTUNITS pu ON pu.UNITID = pd.UNITID
                WHERE f.LAYERID = @LayerId";
            using (var conn = new FbConnection(FirebirdConnection.GetConnectionString()))
            {
                conn.Open();
                using (var cmd = new FbCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@LayerId", layerId);
                    using (var r = cmd.ExecuteReader())
                    {
                        if (!r.Read()) return null;
                        var info = new FifoLayerInfo
                        {
                            LayerID = r.GetInt32(r.GetOrdinal("LAYERID")),
                            ProductID = r.GetInt32(r.GetOrdinal("PRODUCTID")),
                            ProductName = r.IsDBNull(r.GetOrdinal("PRODUCTNAME")) ? "" : r.GetString(r.GetOrdinal("PRODUCTNAME")),
                            Quantity = r.GetDecimal(r.GetOrdinal("QUANTITY")),
                            RemainingQty = r.GetDecimal(r.GetOrdinal("REMAININGQTY")),
                            UnitCost = r.GetDecimal(r.GetOrdinal("UNITCOST")),
                            LayerDate = r.IsDBNull(r.GetOrdinal("LAYERDATE")) ? (DateTime?)null : r.GetDateTime(r.GetOrdinal("LAYERDATE")),
                            ReferenceType = r.IsDBNull(r.GetOrdinal("REFERENCETYPE")) ? "" : r.GetString(r.GetOrdinal("REFERENCETYPE")),
                            ReferenceID = r.GetInt32(r.GetOrdinal("REFERENCEID")),
                            IsArchived = r.IsDBNull(r.GetOrdinal("ISARCHIVED")) ? 0 : r.GetInt16(r.GetOrdinal("ISARCHIVED")),
                            BatchNumber = r.IsDBNull(r.GetOrdinal("BATCHNUMBER")) ? "" : r.GetString(r.GetOrdinal("BATCHNUMBER")),
                            ExpiryDate = r.IsDBNull(r.GetOrdinal("EXPIRYDATE")) ? (DateTime?)null : r.GetDateTime(r.GetOrdinal("EXPIRYDATE")),
                            AdjustmentCount = r.IsDBNull(r.GetOrdinal("ADJ_COUNT")) ? 0 : r.GetInt32(r.GetOrdinal("ADJ_COUNT")),
                            PurchaseUnitFactor = r.GetDecimal(r.GetOrdinal("PURCHASE_FACTOR"))
                        };

                        // جلب معامل التحويل من تفاصيل الشراء (UNITID → ConversionFactor)
                        int refDetailId = r.IsDBNull(r.GetOrdinal("REFERENCEDETAILID")) ? 0 : r.GetInt32(r.GetOrdinal("REFERENCEDETAILID"));
                        if (refDetailId > 0)
                        {
                            const string factorSql = @"
                                SELECT COALESCE(pu.CONVERSIONFACTOR, 1)
                                FROM PURCHASEDETAILS pd
                                INNER JOIN PRODUCTUNITS pu ON pu.UNITID = pd.UNITID AND pu.PRODUCTID = pd.PRODUCTID
                                WHERE pd.PURCHASEDETAILID = @Did";
                            using (var fc = new FbCommand(factorSql, conn))
                            {
                                fc.Parameters.AddWithValue("@Did", refDetailId);
                                object fo = fc.ExecuteScalar();
                                if (fo != null && fo != DBNull.Value)
                                    info.PurchaseUnitFactor = Convert.ToDecimal(fo);
                            }
                        }

                        // fallback: إذا لم يُجلب معامل التحويل من تفاصيل الشراء،
                        // نستخدم أكبر معامل تحويل للمنتج (أكبر وحدة) كتقدير
                        if (info.PurchaseUnitFactor <= 1m)
                        {
                            const string maxFactorSql = @"
                                SELECT FIRST 1 COALESCE(CONVERSIONFACTOR, 1)
                                FROM PRODUCTUNITS
                                WHERE PRODUCTID = @Pid AND ISACTIVE = 1
                                ORDER BY CONVERSIONFACTOR DESC";
                            using (var fc = new FbCommand(maxFactorSql, conn))
                            {
                                fc.Parameters.AddWithValue("@Pid", info.ProductID);
                                object fo = fc.ExecuteScalar();
                                if (fo != null && fo != DBNull.Value)
                                    info.PurchaseUnitFactor = Convert.ToDecimal(fo);
                            }
                        }

                        if (string.Equals(info.ReferenceType, "Purchase", StringComparison.OrdinalIgnoreCase) && info.ReferenceID > 0)
                        {
                            int? sid;
                            string sname;
                            GetSupplierForPurchase(info.ReferenceID, conn, out sid, out sname);
                            info.SupplierID = sid;
                            info.SupplierName = sname ?? "";
                        }
                        return info;
                    }
                }
            }
        }

        private static void GetSupplierForPurchase(int purchaseId, FbConnection conn, out int? supplierId, out string supplierName, FbTransaction transaction = null)
        {
            supplierId = null;
            supplierName = null;
            const string sql = "SELECT SUPPLIERID FROM PURCHASEINVOICES WHERE PURCHASEID = @Pid";
            using (var cmd = new FbCommand(sql, conn, transaction))
            {
                cmd.Parameters.AddWithValue("@Pid", purchaseId);
                object o = cmd.ExecuteScalar();
                if (o == null || o == DBNull.Value) return;
                supplierId = Convert.ToInt32(o);
            }
            const string sql2 = "SELECT SUPPLIERNAME FROM SUPPLIERS WHERE SUPPLIERID = @Sid";
            using (var cmd = new FbCommand(sql2, conn, transaction))
            {
                cmd.Parameters.AddWithValue("@Sid", supplierId.Value);
                object o = cmd.ExecuteScalar();
                if (o != null && o != DBNull.Value) supplierName = o.ToString();
            }
        }

        /// <summary>تحديث تكلفة الطبقة.</summary>
        public void UpdateLayerUnitCost(int layerId, decimal newCost, FbConnection conn, FbTransaction transaction)
        {
            const string sql = "UPDATE INVENTORYFIFOLAYERS SET UNITCOST = @Cost WHERE LAYERID = @Id";
            using (var cmd = new FbCommand(sql, conn, transaction))
            {
                cmd.Parameters.AddWithValue("@Cost", newCost);
                cmd.Parameters.AddWithValue("@Id", layerId);
                cmd.ExecuteNonQuery();
            }
        }

        /// <summary>زيادة عداد التخفيضات للطبقة بمقدار 1.</summary>
        public void IncrementLayerAdjustmentCount(int layerId, FbConnection conn, FbTransaction transaction)
        {
            const string sql = "UPDATE INVENTORYFIFOLAYERS SET ADJ_COUNT = COALESCE(ADJ_COUNT, 0) + 1 WHERE LAYERID = @Id";
            using (var cmd = new FbCommand(sql, conn, transaction))
            {
                cmd.Parameters.AddWithValue("@Id", layerId);
                cmd.ExecuteNonQuery();
            }
        }

        /// <summary>تعليم المنتج بأن عليه خصم مورد (عند ترحيل تعديل تكلفة).</summary>
        public void SetProductHasSupplierDiscount(int productId, int value, FbConnection conn, FbTransaction transaction)
        {
            const string sql = "UPDATE PRODUCTS SET HASSUPPLIERDISCOUNT = @Val WHERE PRODUCTID = @Pid";
            using (var cmd = new FbCommand(sql, conn, transaction))
            {
                cmd.Parameters.AddWithValue("@Val", value);
                cmd.Parameters.AddWithValue("@Pid", productId);
                cmd.ExecuteNonQuery();
            }
        }

        /// <summary>جلب معرف المنتج لطبقة معينة (داخل معاملة).</summary>
        public int GetProductIdByLayerId(int layerId, FbConnection conn, FbTransaction transaction)
        {
            using (var cmd = new FbCommand("SELECT PRODUCTID FROM INVENTORYFIFOLAYERS WHERE LAYERID = @Id", conn, transaction))
            {
                cmd.Parameters.AddWithValue("@Id", layerId);
                object o = cmd.ExecuteScalar();
                return o != null && o != DBNull.Value ? Convert.ToInt32(o) : 0;
            }
        }

        public void UpdateProductSalePrice(int productId, decimal newSalePrice, FbConnection conn, FbTransaction transaction)
        {
            var unitFactors = new List<(int UnitID, decimal Factor)>();
            using (var cmd = new FbCommand("SELECT UNITID, COALESCE(CONVERSIONFACTOR,1) FROM PRODUCTUNITS WHERE PRODUCTID = @P", conn, transaction))
            {
                cmd.Parameters.AddWithValue("@P", productId);
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        int u = r.GetInt32(0);
                        decimal f = r.IsDBNull(1) ? 1m : r.GetDecimal(1);
                        unitFactors.Add((u, f));
                    }
                }
            }
            foreach (var uf in unitFactors)
            {
                decimal price = Math.Round(newSalePrice * uf.Factor, 4);
                decimal minPrice = Math.Round(price * 0.9m, 4);
                using (var up = new FbCommand("UPDATE PRODUCTUNITPRICES SET SALEPRICE = @S, MINSALEPRICE = @M WHERE PRODUCTID = @P AND UNITID = @U", conn, transaction))
                {
                    up.Parameters.AddWithValue("@S", price);
                    up.Parameters.AddWithValue("@M", minPrice);
                    up.Parameters.AddWithValue("@P", productId);
                    up.Parameters.AddWithValue("@U", uf.UnitID);
                    up.ExecuteNonQuery();
                }
            }
        }

        public void UpdateProductCategoryPrice(int productId, string categoryNameArabic, decimal newBaseSalePrice, FbConnection conn, FbTransaction transaction)
        {
            // جلب معرف الفئة بناءً على الاسم العربي
            int categoryId = 0;
            using (var cmd = new FbCommand("SELECT CATEGORYID FROM PRICECATEGORIES WHERE (CATEGORYNAMEARABIC = @Name OR CATEGORYNAME = @Name) AND ISACTIVE = 1", conn, transaction))
            {
                cmd.Parameters.AddWithValue("@Name", categoryNameArabic);
                object o = cmd.ExecuteScalar();
                if (o == null || o == DBNull.Value) return;
                categoryId = Convert.ToInt32(o);
            }

            var unitFactors = new List<(int UnitID, decimal Factor)>();
            using (var cmd = new FbCommand("SELECT UNITID, COALESCE(CONVERSIONFACTOR,1) FROM PRODUCTUNITS WHERE PRODUCTID = @P", conn, transaction))
            {
                cmd.Parameters.AddWithValue("@P", productId);
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        int u = r.GetInt32(0);
                        decimal f = r.IsDBNull(1) ? 1m : r.GetDecimal(1);
                        unitFactors.Add((u, f));
                    }
                }
            }

            foreach (var uf in unitFactors)
            {
                decimal price = Math.Round(newBaseSalePrice * uf.Factor, 4);
                decimal minPrice = Math.Round(price * 0.9m, 4);
                using (var up = new FbCommand("UPDATE PRODUCTUNITPRICES SET SALEPRICE = @S, MINSALEPRICE = @M WHERE PRODUCTID = @P AND UNITID = @U AND PRICECATEGORYID = @C", conn, transaction))
                {
                    up.Parameters.AddWithValue("@S", price);
                    up.Parameters.AddWithValue("@M", minPrice);
                    up.Parameters.AddWithValue("@P", productId);
                    up.Parameters.AddWithValue("@U", uf.UnitID);
                    up.Parameters.AddWithValue("@C", categoryId);
                    up.ExecuteNonQuery();
                }
            }
        }

        /// <summary>ضبط أسعار بيع مخصصة لطبقة معينة (دفعة محددة) لكافة الفئات.</summary>
        public void UpdateLayerSalePricesOverride(int layerId, decimal retail, decimal wholesale, decimal wwWholesale, FbConnection conn, FbTransaction transaction)
        {
            const string sql = @"
                UPDATE INVENTORYFIFOLAYERS 
                SET SALEPRICE_OVERRIDE = @Retail, 
                    R_PRICE_OVERRIDE = @Retail,
                    W_PRICE_OVERRIDE = @Wholesale, 
                    WW_PRICE_OVERRIDE = @WW
                WHERE LAYERID = @Id";
            using (var cmd = new FbCommand(sql, conn, transaction))
            {
                cmd.Parameters.AddWithValue("@Retail", retail);
                cmd.Parameters.AddWithValue("@Wholesale", wholesale);
                cmd.Parameters.AddWithValue("@WW", wwWholesale);
                cmd.Parameters.AddWithValue("@Id", layerId);
                cmd.ExecuteNonQuery();
            }
        }

        /// <summary>ضبط سعر بيع مخصص لطبقة معينة (دفعة محددة).</summary>
        public void UpdateLayerSalePriceOverride(int layerId, decimal newSalePrice, FbConnection conn, FbTransaction transaction)
        {
            using (var cmd = new FbCommand("UPDATE INVENTORYFIFOLAYERS SET SALEPRICE_OVERRIDE = @Price, R_PRICE_OVERRIDE = @Price WHERE LAYERID = @Id", conn, transaction))
            {
                cmd.Parameters.AddWithValue("@Price", newSalePrice);
                cmd.Parameters.AddWithValue("@Id", layerId);
                cmd.ExecuteNonQuery();
            }
        }

        public List<(int SupplierID, string SupplierName)> GetSuppliersWithStock()
        {
            var list = new List<(int, string)>();
            // استعلام مبسط بدون TRIM لتجنب مشاكل الإصدارات القديمة، ومع استخدام رقم العمود في ORDER BY
            const string sql = @"
                SELECT DISTINCT s.SUPPLIERID, COALESCE(s.SUPPLIERNAME, '') AS SUPPLIERNAME
                FROM SUPPLIERS s
                INNER JOIN PURCHASEINVOICES pi ON s.SUPPLIERID = pi.SUPPLIERID
                INNER JOIN INVENTORYFIFOLAYERS f ON f.REFERENCEID = pi.PURCHASEID
                WHERE UPPER(f.REFERENCETYPE) = 'PURCHASE'
                  AND f.REMAININGQTY > 0
                  AND COALESCE(f.ISARCHIVED, 0) = 0
                ORDER BY 2";
            using (var conn = new FbConnection(FirebirdConnection.GetConnectionString()))
            {
                conn.Open();
                using (var cmd = new FbCommand(sql, conn))
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                        list.Add((r.GetInt32(0), r.IsDBNull(1) ? "" : r.GetString(1)));
                }
            }
            return list;
        }

        /// <summary>جلب قائمة المنتجات التي لها كمية في المخزن (طبقات قابلة للتعديل).</summary>
        public List<(int ProductID, string ProductName)> GetProductsInStock(int? supplierId = null)
        {
            var list = new List<(int, string)>();
            string sql = @"
                SELECT DISTINCT f.PRODUCTID, COALESCE(pr.PRODUCTNAME, '') AS PRODUCTNAME
                FROM INVENTORYFIFOLAYERS f
                LEFT JOIN PRODUCTS pr ON pr.PRODUCTID = f.PRODUCTID";
            
            if (supplierId.HasValue)
            {
                sql += " INNER JOIN PURCHASEINVOICES pi ON f.REFERENCEID = pi.PURCHASEID AND UPPER(f.REFERENCETYPE) = 'PURCHASE' AND pi.SUPPLIERID = @SupplierId";
            }

            sql += " WHERE f.REMAININGQTY > 0 AND COALESCE(f.ISARCHIVED, 0) = 0";
            sql += " ORDER BY 2";

            using (var conn = new FbConnection(FirebirdConnection.GetConnectionString()))
            {
                conn.Open();
                using (var cmd = new FbCommand(sql, conn))
                {
                    if (supplierId.HasValue)
                        cmd.Parameters.AddWithValue("@SupplierId", supplierId.Value);

                    using (var r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                            list.Add((r.GetInt32(0), r.IsDBNull(1) ? "" : r.GetString(1)));
                    }
                }
            }
            return list;
        }

        /// <summary>جلب قائمة طبقات FIFO القابلة للتعديل (لها كمية متبقية وغير مؤرشفة) مع المنتج والمورد.</summary>
        public List<FifoLayerInfo> GetEditableLayers(int? productId = null, int? supplierId = null, FbConnection conn = null, FbTransaction transaction = null)
        {
            var list = new List<FifoLayerInfo>();
            string sql = @"
                SELECT f.LAYERID, f.PRODUCTID, COALESCE(pr.PRODUCTNAME, '') AS PRODUCTNAME,
                       f.QUANTITY, f.REMAININGQTY, f.UNITCOST, f.LAYERDATE,
                       COALESCE(f.REFERENCETYPE, '') AS REFERENCETYPE, COALESCE(f.REFERENCEID, 0) AS REFERENCEID,
                       COALESCE(f.ISARCHIVED, 0) AS ISARCHIVED, COALESCE(f.SALEPRICE_OVERRIDE, 0) AS SALEPRICE_OVERRIDE,
                       f.SUPPLIERID, f.R_PRICE_OVERRIDE, f.W_PRICE_OVERRIDE, f.WW_PRICE_OVERRIDE,
                       COALESCE(f.BATCHNUMBER, pd.BATCHNUMBER, '') AS BATCHNUMBER,
                       COALESCE(f.EXPIRYDATE, pd.EXPIRYDATE) AS EXPIRYDATE,
                       COALESCE(f.ADJ_COUNT, 0) AS ADJ_COUNT,
                       COALESCE(pu.CONVERSIONFACTOR, 1) AS PURCHASE_FACTOR
                FROM INVENTORYFIFOLAYERS f
                LEFT JOIN PRODUCTS pr ON pr.PRODUCTID = f.PRODUCTID
                LEFT JOIN PURCHASEDETAILS pd ON pd.PURCHASEDETAILID = f.REFERENCEDETAILID AND f.REFERENCETYPE = 'Purchase'
                LEFT JOIN PRODUCTUNITS pu ON pu.UNITID = pd.UNITID
                WHERE f.REMAININGQTY > 0 AND COALESCE(f.ISARCHIVED, 0) = 0";

            if (productId.HasValue)
            {
                sql += " AND f.PRODUCTID = @ProductId";
            }
            
            if (supplierId.HasValue)
            {
                // إذا كان المورد محدداً، نربط الطبقات التي جاءت من فواتير هذا المورد أو مرتجعاته
                sql += @" AND (
                    (f.REFERENCETYPE = 'Purchase' AND EXISTS (SELECT 1 FROM PURCHASEINVOICES pi WHERE pi.PURCHASEID = f.REFERENCEID AND pi.SUPPLIERID = @SupplierId))
                    OR (f.REFERENCETYPE = 'SaleReturn' AND f.SUPPLIERID = @SupplierId)
                )";
            }

            sql += " ORDER BY f.LAYERID";

            bool ownConn = (conn == null);
            if (ownConn)
            {
                conn = new FbConnection(FirebirdConnection.GetConnectionString());
                conn.Open();
            }

            try
            {
                using (var cmd = new FbCommand(sql, conn, transaction))
                {
                    if (productId.HasValue)
                        cmd.Parameters.AddWithValue("@ProductId", productId.Value);
                    if (supplierId.HasValue)
                        cmd.Parameters.AddWithValue("@SupplierId", supplierId.Value);

                    using (var r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            var info = new FifoLayerInfo
                            {
                                LayerID = r.GetInt32(r.GetOrdinal("LAYERID")),
                                ProductID = r.GetInt32(r.GetOrdinal("PRODUCTID")),
                                ProductName = r.IsDBNull(r.GetOrdinal("PRODUCTNAME")) ? "" : r.GetString(r.GetOrdinal("PRODUCTNAME")),
                                Quantity = r.GetDecimal(r.GetOrdinal("QUANTITY")),
                                RemainingQty = r.GetDecimal(r.GetOrdinal("REMAININGQTY")),
                                UnitCost = r.GetDecimal(r.GetOrdinal("UNITCOST")),
                                LayerDate = r.IsDBNull(r.GetOrdinal("LAYERDATE")) ? (DateTime?)null : r.GetDateTime(r.GetOrdinal("LAYERDATE")),
                                ReferenceType = r.IsDBNull(r.GetOrdinal("REFERENCETYPE")) ? "" : r.GetString(r.GetOrdinal("REFERENCETYPE")),
                                ReferenceID = r.GetInt32(r.GetOrdinal("REFERENCEID")),
                                IsArchived = r.IsDBNull(r.GetOrdinal("ISARCHIVED")) ? 0 : r.GetInt16(r.GetOrdinal("ISARCHIVED")),
                                SalePriceOverride = r.GetDecimal(r.GetOrdinal("SALEPRICE_OVERRIDE")),
                                RPriceOverride = r.IsDBNull(r.GetOrdinal("R_PRICE_OVERRIDE")) ? 0 : r.GetDecimal(r.GetOrdinal("R_PRICE_OVERRIDE")),
                                WPriceOverride = r.IsDBNull(r.GetOrdinal("W_PRICE_OVERRIDE")) ? 0 : r.GetDecimal(r.GetOrdinal("W_PRICE_OVERRIDE")),
                                WWPriceOverride = r.IsDBNull(r.GetOrdinal("WW_PRICE_OVERRIDE")) ? 0 : r.GetDecimal(r.GetOrdinal("WW_PRICE_OVERRIDE")),
                                SupplierID = r.IsDBNull(r.GetOrdinal("SUPPLIERID")) ? (int?)null : r.GetInt32(r.GetOrdinal("SUPPLIERID")),
                                BatchNumber = r.IsDBNull(r.GetOrdinal("BATCHNUMBER")) ? "" : r.GetString(r.GetOrdinal("BATCHNUMBER")),
                                ExpiryDate = r.IsDBNull(r.GetOrdinal("EXPIRYDATE")) ? (DateTime?)null : r.GetDateTime(r.GetOrdinal("EXPIRYDATE")),
                                AdjustmentCount = r.IsDBNull(r.GetOrdinal("ADJ_COUNT")) ? 0 : r.GetInt32(r.GetOrdinal("ADJ_COUNT")),
                                PurchaseUnitFactor = r.GetDecimal(r.GetOrdinal("PURCHASE_FACTOR"))
                            };
                            
                            // جلب المورد لأغراض العرض فقط إذا لم يكن مخزناً مباشرة في الطبقة
                            if (!info.SupplierID.HasValue && string.Equals(info.ReferenceType, "Purchase", StringComparison.OrdinalIgnoreCase) && info.ReferenceID > 0)
                            {
                                int? sid;
                                string sname;
                                GetSupplierForPurchase(info.ReferenceID, conn, out sid, out sname, transaction);
                                info.SupplierID = sid;
                                info.SupplierName = sname ?? "";
                            }
                            else if (info.SupplierID.HasValue)
                            {
                                info.SupplierName = GetSupplierName(info.SupplierID.Value, conn, transaction);
                            }
                            list.Add(info);
                        }
                    }
                }
            }
            finally
            {
                if (ownConn) conn.Dispose();
            }
            return list;
        }

        private string GetSupplierName(int supplierId, FbConnection conn, FbTransaction transaction)
        {
            using (var cmd = new FbCommand("SELECT SUPPLIERNAME FROM SUPPLIERS WHERE SUPPLIERID = @Id", conn, transaction))
            {
                cmd.Parameters.AddWithValue("@Id", supplierId);
                object o = cmd.ExecuteScalar();
                return o != null && o != DBNull.Value ? o.ToString() : "";
            }
        }

        /// <summary>آخر تعديل تكلفة مُرحَّل لنفس المنتج والمورد (خصم مورد على الدفعة) لنسخ التسعير في خصم السوق.</summary>
        public SupplierDiscountPricingMirror TryGetLatestPostedSupplierDiscountMirror(int productId, int supplierId)
        {
            if (productId <= 0 || supplierId <= 0) return null;
            const string sql = @"
                SELECT FIRST 1 b.OLDCOST, b.NEWCOST,
                    COALESCE(b.OLD_SALE_PRICE, 0) AS OLD_SALE_PRICE,
                    b.NEW_SALE_PRICE, b.NEW_R_PRICE, b.NEW_W_PRICE, b.NEW_WW_PRICE
                FROM BATCHCOSTADJUSTMENTS b
                INNER JOIN INVENTORYFIFOLAYERS f ON f.LAYERID = b.LAYERID
                WHERE UPPER(b.STATUS) = 'POSTED' AND f.PRODUCTID = @ProductId AND b.SUPPLIERID = @SupplierId
                ORDER BY COALESCE(b.APPROVEDAT, b.CREATEDAT) DESC";
            using (var conn = new FbConnection(FirebirdConnection.GetConnectionString()))
            {
                conn.Open();
                using (var cmd = new FbCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@ProductId", productId);
                    cmd.Parameters.AddWithValue("@SupplierId", supplierId);
                    using (var r = cmd.ExecuteReader())
                    {
                        if (!r.Read()) return null;
                        var m = new SupplierDiscountPricingMirror
                        {
                            OldCost = r.GetDecimal(r.GetOrdinal("OLDCOST")),
                            NewCost = r.GetDecimal(r.GetOrdinal("NEWCOST")),
                            OldSalePrice = r.GetDecimal(r.GetOrdinal("OLD_SALE_PRICE"))
                        };
                        int idx;
                        try
                        {
                            idx = r.GetOrdinal("NEW_SALE_PRICE");
                            if (!r.IsDBNull(idx))
                            {
                                decimal v = r.GetDecimal(idx);
                                if (v > 0) m.NewSalePrice = v;
                            }
                        }
                        catch { }
                        try
                        {
                            idx = r.GetOrdinal("NEW_R_PRICE");
                            if (!r.IsDBNull(idx) && r.GetDecimal(idx) > 0) m.NewRPrice = r.GetDecimal(idx);
                        }
                        catch { }
                        try
                        {
                            idx = r.GetOrdinal("NEW_W_PRICE");
                            if (!r.IsDBNull(idx) && r.GetDecimal(idx) > 0) m.NewWPrice = r.GetDecimal(idx);
                        }
                        catch { }
                        try
                        {
                            idx = r.GetOrdinal("NEW_WW_PRICE");
                            if (!r.IsDBNull(idx) && r.GetDecimal(idx) > 0) m.NewWWPrice = r.GetDecimal(idx);
                        }
                        catch { }
                        return m;
                    }
                }
            }
        }

        /// <summary>طبقة FIFO لا تزال فيها أسعار تجاوز (بعد خصم مورد) عند عدم وجود سجل BCA مناسب.</summary>
        public SupplierDiscountPricingMirror TryGetFifoDiscountedLayerMirror(int productId, int supplierId)
        {
            var list = GetEditableLayers(productId, supplierId);
            FifoLayerInfo pick = null;
            foreach (var L in list)
            {
                if (L.RPriceOverride > 0 || L.WPriceOverride > 0 || L.WWPriceOverride > 0 || L.SalePriceOverride > 0)
                {
                    if (pick == null || L.LayerID > pick.LayerID) pick = L;
                }
            }
            if (pick == null) return null;
            decimal? ns = null;
            if (pick.SalePriceOverride > 0) ns = pick.SalePriceOverride;
            else if (pick.RPriceOverride > 0) ns = pick.RPriceOverride;
            return new SupplierDiscountPricingMirror
            {
                OldCost = 0,
                NewCost = pick.UnitCost,
                OldSalePrice = 0,
                NewSalePrice = ns,
                NewRPrice = pick.RPriceOverride > 0 ? pick.RPriceOverride : (decimal?)null,
                NewWPrice = pick.WPriceOverride > 0 ? pick.WPriceOverride : (decimal?)null,
                NewWWPrice = pick.WWPriceOverride > 0 ? pick.WWPriceOverride : (decimal?)null
            };
        }

        private static BatchCostAdjustment MapReader(FbDataReader r)
        {
            decimal? newSalePrice = null;
            try
            {
                int idx = r.GetOrdinal("NEW_SALE_PRICE");
                if (!r.IsDBNull(idx))
                {
                    decimal v = r.GetDecimal(idx);
                    if (v > 0) newSalePrice = v;
                }
            }
            catch { }

            decimal? newWWPrice = null;
            try { int idx = r.GetOrdinal("NEW_WW_PRICE"); if (!r.IsDBNull(idx)) newWWPrice = r.GetDecimal(idx); } catch { }

            decimal? newWPrice = null;
            try { int idx = r.GetOrdinal("NEW_W_PRICE"); if (!r.IsDBNull(idx)) newWPrice = r.GetDecimal(idx); } catch { }

            decimal? newRPrice = null;
            try { int idx = r.GetOrdinal("NEW_R_PRICE"); if (!r.IsDBNull(idx)) newRPrice = r.GetDecimal(idx); } catch { }

            int adjNumber = 0;
            try { int idx = r.GetOrdinal("ADJUSTMENT_NUMBER"); if (!r.IsDBNull(idx)) adjNumber = r.GetInt32(idx); } catch { }

            return new BatchCostAdjustment
            {
                AdjustmentID = r.GetInt32(r.GetOrdinal("ADJUSTMENTID")),
                LayerID = r.GetInt32(r.GetOrdinal("LAYERID")),
                SupplierID = r.GetInt32(r.GetOrdinal("SUPPLIERID")),
                OldCost = r.GetDecimal(r.GetOrdinal("OLDCOST")),
                NewCost = r.GetDecimal(r.GetOrdinal("NEWCOST")),
                Difference = r.GetDecimal(r.GetOrdinal("DIFFERENCE")),
                SoldQty = r.GetDecimal(r.GetOrdinal("SOLDQTY")),
                RemainingQty = r.GetDecimal(r.GetOrdinal("REMAININGQTY")),
                InventoryImpact = r.GetDecimal(r.GetOrdinal("INVENTORYIMPACT")),
                CogsImpact = r.GetDecimal(r.GetOrdinal("COGSIMPACT")),
                OldSalePrice = r.GetDecimal(r.GetOrdinal("OLD_SALE_PRICE")),
                NewSalePrice = newSalePrice,
                NewWWPrice = newWWPrice,
                NewWPrice = newWPrice,
                NewRPrice = newRPrice,
                ApplySalePriceScope = SafeGetString(r, "APPLY_SCOPE"),
                Status = r.IsDBNull(r.GetOrdinal("STATUS")) ? "" : r.GetString(r.GetOrdinal("STATUS")),
                ApprovedBy = r.IsDBNull(r.GetOrdinal("APPROVEDBY")) ? (int?)null : r.GetInt32(r.GetOrdinal("APPROVEDBY")),
                ApprovedAt = r.IsDBNull(r.GetOrdinal("APPROVEDAT")) ? (DateTime?)null : r.GetDateTime(r.GetOrdinal("APPROVEDAT")),
                TransactionID = r.IsDBNull(r.GetOrdinal("TRANSACTIONID")) ? (int?)null : r.GetInt32(r.GetOrdinal("TRANSACTIONID")),
                CreatedBy = r.IsDBNull(r.GetOrdinal("CREATEDBY")) ? (int?)null : r.GetInt32(r.GetOrdinal("CREATEDBY")),
                CreatedAt = r.GetDateTime(r.GetOrdinal("CREATEDAT")),
                AdjustmentNumber = adjNumber
            };
        }

        private static string SafeGetString(FbDataReader r, string column)
        {
            try
            {
                int idx = r.GetOrdinal(column);
                return r.IsDBNull(idx) ? null : r.GetString(idx);
            }
            catch { return null; }
        }
        public List<ProductUnitPriceInfo> GetProductPrices(int productId)
        {
            var list = new List<ProductUnitPriceInfo>();
            const string sql = @"
                SELECT pu.UNITID, pu.UNITNAME, pc.CATEGORYID, pc.CATEGORYNAMEARABIC, 
                       COALESCE(pup.SALEPRICE, 0) AS SALEPRICE
                FROM PRODUCTUNITS pu
                LEFT JOIN PRODUCTUNITPRICES pup ON pup.UNITID = pu.UNITID AND pup.PRODUCTID = @Pid
                LEFT JOIN PRICECATEGORIES pc ON pup.PRICECATEGORYID = pc.CATEGORYID
                WHERE pu.PRODUCTID = @Pid AND pu.ISACTIVE = 1
                ORDER BY pu.DISPLAYORDER, pu.UNITNAME, pc.CATEGORYID";
            using (var conn = new FbConnection(FirebirdConnection.GetConnectionString()))
            {
                conn.Open();
                using (var cmd = new FbCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Pid", productId);
                    using (var r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            list.Add(new ProductUnitPriceInfo
                            {
                                UnitID = r.GetInt32(0),
                                UnitName = r.IsDBNull(1) ? "" : r.GetString(1).Trim(),
                                CategoryID = r.IsDBNull(2) ? 0 : r.GetInt32(2),
                                CategoryNameArabic = r.IsDBNull(3) ? "" : r.GetString(3).Trim(),
                                SalePrice = r.IsDBNull(4) ? 0 : r.GetDecimal(4),
                                NewSalePrice = 0
                            });
                        }
                    }
                }
            }
            return list;
        }

        public List<(int UnitID, string UnitName, decimal Factor)> GetProductUnits(int productId)
        {
            var list = new List<(int, string, decimal)>();
            const string sql = "SELECT UNITID, UNITNAME, CONVERSIONFACTOR FROM PRODUCTUNITS WHERE PRODUCTID = @Pid AND ISACTIVE = 1 ORDER BY CONVERSIONFACTOR DESC";
            using (var conn = new FbConnection(FirebirdConnection.GetConnectionString()))
            {
                conn.Open();
                using (var cmd = new FbCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Pid", productId);
                    using (var r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                            list.Add((r.GetInt32(0), r.IsDBNull(1) ? "" : r.GetString(1), r.GetDecimal(2)));
                    }
                }
            }
            return list;
        }
    }
}
