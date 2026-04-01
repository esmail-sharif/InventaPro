using System;
using System.Data;
using System.Collections.Generic;
using FirebirdSql.Data.FirebirdClient;
using InventaPro.DAL;
using InventaPro.Models;

namespace InventaPro.BLL
{
    public class MarketDiscountBLL
    {
        private MarketDiscountDAL dal = new MarketDiscountDAL();

        public int SaveMarketDiscount(MarketDiscount md)
        {
            using (var conn = DatabaseConnection.GetConnection())
            {
                conn.Open();
                using (var trans = conn.BeginTransaction())
                {
                    try
                    {
                        int id;
                        if (md.MarketDiscountID > 0)
                        {
                            dal.Update(md, conn, trans);
                            id = md.MarketDiscountID;
                        }
                        else
                        {
                            id = dal.Insert(md, conn, trans);
                        }

                        // Step 3 — Split SaleDetail إذا كان الخصم جزئياً (سواء خصم سعر بيع أو تكلفة شراء)
                        if (md.SaleDetailID.HasValue && md.Quantity.HasValue && md.Quantity.Value > 0
                            && ((md.NewSalePrice.HasValue && md.OldSalePrice.HasValue && md.NewSalePrice.Value != md.OldSalePrice.Value)
                                || (md.NewPurchasePrice.HasValue && md.OldPurchasePrice.HasValue && md.NewPurchasePrice.Value != md.OldPurchasePrice.Value)))
                        {
                            SplitSaleDetail(md.SaleDetailID.Value, md.Quantity.Value,
                                md.OldSalePrice.Value, md.NewSalePrice.Value,
                                md.NewPurchasePrice, conn, trans, id);
                        }

                        if (md.SaleID.HasValue && (md.CustomerDiscountAmount ?? 0) > 0)
                            dal.ApplyCustomerInvoiceDiscount(md.SaleID.Value, md.CustomerDiscountAmount.Value, conn, trans);

                        // تحديث إجماليات الفاتورة (التكلفة والربح) بعد الخصم
                        if (md.SaleID.HasValue)
                        {
                            UpdateInvoiceTotals(md.SaleID.Value, conn, trans);
                        }

                        // تعليم المنتج بأنه حصل على خصم شركة
                        if (md.ProductID.HasValue)
                        {
                            var batchDAL = new BatchCostAdjustmentDAL();
                            batchDAL.SetProductHasSupplierDiscount(md.ProductID.Value, 1, conn, trans);
                        }

                        // ترحيل قيود محاسبية
                        var accountingBLL = new AccountingBLL();
                        if (md.Amount > 0)
                            accountingBLL.PostSupplierMarketDiscountForSale(id, md.Amount, DateTime.Now, conn, trans);
                        if ((md.CustomerDiscountAmount ?? 0) > 0)
                            accountingBLL.PostCustomerInvoiceDiscountAdjustment(id, md.CustomerDiscountAmount.Value, DateTime.Now, conn, trans);

                        trans.Commit();
                        return id;
                    }
                    catch (Exception)
                    {
                        trans.Rollback();
                        throw;
                    }
                }
            }
        }

        /// <summary>
        /// Step 3 — Split SaleDetail: تقسيم بند البيع عند تطبيق خصم.
        /// القاعدة الذهبية: لا تعدل السطر القديم (السعر/التكلفة) — فقط قلّص كميته.
        ///
        /// مثال: Qty=30 @ 15، خصم 10 → NewPrice=14
        ///   قبل: [30 @ 15]
        ///   بعد: [20 @ 15] + [10 @ 14, unitCost=newCost]
        ///
        /// إذا تكرر الخصم على السطر الجديد → Split مرة أخرى بنفس المنطق.
        /// </summary>
        private void SplitSaleDetail(int saleDetailID, decimal discountQtyBase,
            decimal oldSalePriceBase, decimal newSalePriceBase,
            decimal? newPurchasePriceBase, FbConnection conn, FbTransaction trans,
            int marketDiscountID = 0)
        {
            // جلب بيانات السطر الأصلي
            decimal origQtyInRowUnit = 0, origUnitPriceInRowUnit = 0, origUnitCostInBase = 0;
            int origSaleID = 0, origProductID = 0;
            int? origUnitID = null, origPriceCatID = null, origLayerID = null;
            string origBatch = "";
            DateTime? origExpiry = null;
            int origAdjCount = 0;

            using (var cmd = new FbCommand(@"
                SELECT SALEID, PRODUCTID, QUANTITY, UNITPRICE, COALESCE(UNITCOST,0),
                       UNITID, PRICECATEGORYID, COALESCE(BATCHNUMBER,''), EXPIRYDATE,
                       COALESCE(ADJ_COUNT,0), LAYERID
                FROM SALEDETAILS WHERE SALEDETAILID = @Id", conn, trans))
            {
                cmd.Parameters.AddWithValue("@Id", saleDetailID);
                using (var r = cmd.ExecuteReader())
                {
                    if (!r.Read()) return;
                    origSaleID           = r.GetInt32(0);
                    origProductID        = r.GetInt32(1);
                    origQtyInRowUnit     = r.GetDecimal(2);
                    origUnitPriceInRowUnit = r.GetDecimal(3);
                    origUnitCostInBase   = r.GetDecimal(4);
                    origUnitID           = r.IsDBNull(5) ? (int?)null : r.GetInt32(5);
                    origPriceCatID       = r.IsDBNull(6) ? (int?)null : r.GetInt32(6);
                    origBatch            = r.IsDBNull(7) ? "" : r.GetString(7);
                    origExpiry           = r.IsDBNull(8) ? (DateTime?)null : r.GetDateTime(8);
                    origAdjCount         = r.GetInt32(9);
                    origLayerID          = r.IsDBNull(10) ? (int?)null : r.GetInt32(10);
                }
            }

            // جلب معامل تحويل الوحدة للسطر المختار
            decimal rowUnitFactor = 1;
            if (origUnitID.HasValue)
            {
                using (var cmdFactor = new FbCommand("SELECT COALESCE(CONVERSIONFACTOR,1) FROM PRODUCTUNITS WHERE UNITID=@U", conn, trans))
                {
                    cmdFactor.Parameters.AddWithValue("@U", origUnitID.Value);
                    object obj = cmdFactor.ExecuteScalar();
                    if (obj != null && obj != DBNull.Value) rowUnitFactor = Convert.ToDecimal(obj);
                }
            }

            // تحويل الكمية الأصلية إلى الوحدة الأساسية
            decimal origQtyInBase = origQtyInRowUnit * rowUnitFactor;

            // جلب الكمية المرتجعة من هذا السطر تحديداً (بالوحدة الأساسية)
            decimal returnedQtyInBase = 0;
            using (var cmdRet = new FbCommand(@"
                SELECT COALESCE(SUM(ri.RETURNQUANTITY * COALESCE(pu.CONVERSIONFACTOR, 1)), 0)
                FROM SALERETURNITEMS ri
                LEFT JOIN PRODUCTUNITS pu ON ri.UNITID = pu.UNITID
                WHERE ri.SALEDETAILID = @Id", conn, trans))
            {
                cmdRet.Parameters.AddWithValue("@Id", saleDetailID);
                object obj = cmdRet.ExecuteScalar();
                if (obj != null && obj != DBNull.Value) returnedQtyInBase = Convert.ToDecimal(obj);
            }

            // الكمية المتاحة للخصم فعلياً (ما لم يتم إرجاعه)
            decimal availableQtyInBase = Math.Max(0, origQtyInBase - returnedQtyInBase);

            // التأكد من أن الكمية المراد خصمها لا تتجاوز الكمية المتاحة فعلياً
            if (discountQtyBase > availableQtyInBase + 0.0001m)
            {
                throw new InvalidOperationException($"الكمية المطلوبة للخصم ({discountQtyBase}) أكبر من الكمية المتاحة حالياً ({availableQtyInBase}) بعد احتساب المرتجعات.");
            }

            decimal actualDiscountQtyInBase = discountQtyBase;
            decimal remainingQtyInBase = origQtyInBase - actualDiscountQtyInBase;

            // تحويل الكميات الناتجة إلى وحدة السطر الأصلية
            decimal remainingQtyInRowUnit = remainingQtyInBase / (rowUnitFactor > 0 ? rowUnitFactor : 1);
            decimal discountQtyInRowUnit = actualDiscountQtyInBase / (rowUnitFactor > 0 ? rowUnitFactor : 1);

            // تكلفة السطر المخفض = newPurchasePrice إذا وُجد، وإلا نحتفظ بالتكلفة الأصلية (التكلفة دائماً بالوحدة الأساسية)
            decimal newUnitCostInBase = newPurchasePriceBase.HasValue && newPurchasePriceBase.Value > 0
                ? newPurchasePriceBase.Value : origUnitCostInBase;

            // تحديث السطر الأصلي بالكمية المتبقية
            using (var upd = new FbCommand(@"
                UPDATE SALEDETAILS SET QUANTITY=@Q, TOTALPRICE=@T
                WHERE SALEDETAILID=@Id", conn, trans))
            {
                upd.Parameters.AddWithValue("@Q", remainingQtyInRowUnit);
                upd.Parameters.AddWithValue("@T", remainingQtyInRowUnit * origUnitPriceInRowUnit);
                upd.Parameters.AddWithValue("@Id", saleDetailID);
                upd.ExecuteNonQuery();
            }

            // إنشاء سطر جديد بالكمية المخفضة والسعر الجديد والتكلفة الجديدة
            // نستخدم نفس وحدة السطر الأصلية للحفاظ على التناسق
            using (var ins = new FbCommand(@"
                INSERT INTO SALEDETAILS (SALEID, PRODUCTID, QUANTITY, UNITPRICE, TOTALPRICE,
                    UNITID, PRICECATEGORYID, UNITCOST, IS_DISCOUNTED, ADJ_COUNT, BATCHNUMBER, EXPIRYDATE, MARKETDISCOUNTID, LAYERID)
                VALUES (@SaleID, @ProductID, @Qty, @Price, @Total,
                    @UnitID, @PriceCatID, @UnitCost, 1, @AdjCount, @Batch, @Expiry, @MdID, @LayerID)", conn, trans))
            {
                ins.Parameters.AddWithValue("@SaleID",     origSaleID);
                ins.Parameters.AddWithValue("@ProductID",  origProductID);
                ins.Parameters.AddWithValue("@Qty",        discountQtyInRowUnit);
                ins.Parameters.AddWithValue("@Price",      newSalePriceBase * rowUnitFactor); // السعر الجديد بالوحدة المختارة
                ins.Parameters.AddWithValue("@Total",      discountQtyInRowUnit * (newSalePriceBase * rowUnitFactor));
                ins.Parameters.AddWithValue("@UnitID",     (object)origUnitID ?? DBNull.Value);
                ins.Parameters.AddWithValue("@PriceCatID", (object)origPriceCatID ?? DBNull.Value);
                ins.Parameters.AddWithValue("@UnitCost",   newUnitCostInBase);
                ins.Parameters.AddWithValue("@AdjCount",   origAdjCount + 1);
                ins.Parameters.AddWithValue("@Batch",      origBatch);
                ins.Parameters.AddWithValue("@Expiry",     (object)origExpiry ?? DBNull.Value);
                ins.Parameters.AddWithValue("@MdID",       marketDiscountID > 0 ? (object)marketDiscountID : DBNull.Value);
                ins.Parameters.AddWithValue("@LayerID",    (object)origLayerID ?? DBNull.Value);
                ins.ExecuteNonQuery();
            }
        }

        private void UpdateInvoiceTotals(int saleID, FbConnection conn, FbTransaction trans)
        {
            decimal totalCost = 0, currentItemsTotal = 0, originalTotalAmount = 0;

            // جلب البيانات الحالية من البنود ومن رأس الفاتورة
            using (var cmd = new FbCommand(@"
                SELECT 
                    SUM(sd.QUANTITY * COALESCE(pu.CONVERSIONFACTOR, 1) * sd.UNITCOST),
                    SUM(sd.TOTALPRICE),
                    (SELECT TOTALAMOUNT FROM SALEINVOICES WHERE SALEID = @Id)
                FROM SALEDETAILS sd
                LEFT JOIN PRODUCTUNITS pu ON sd.UNITID = pu.UNITID
                WHERE sd.SALEID = @Id", conn, trans))
            {
                cmd.Parameters.AddWithValue("@Id", saleID);
                using (var r = cmd.ExecuteReader())
                {
                    if (r.Read())
                    {
                        totalCost           = r.IsDBNull(0) ? 0 : r.GetDecimal(0);
                        currentItemsTotal   = r.IsDBNull(1) ? 0 : r.GetDecimal(1);
                        originalTotalAmount = r.IsDBNull(2) ? 0 : r.GetDecimal(2);
                    }
                }
            }

            // الفرق بين إجمالي البنود الأصلي (المخزن في رأس الفاتورة) وإجمالي البنود الحالي بعد التعديل هو "الخصم"
            // ملاحظة: إذا كان هناك خصم يدوي مسبق، يجب مراعاته. 
            // ولكن الأفضل محاسبياً أن يكون DISCOUNTAMOUNT هو حاصل طرح (TotalAmount - Sum(ItemsPrice))
            decimal newDiscountAmount = Math.Max(0, originalTotalAmount - currentItemsTotal);
            decimal totalProfit = Math.Round((originalTotalAmount - newDiscountAmount) - totalCost, 4);

            using (var upd = new FbCommand(@"
                UPDATE SALEINVOICES SET TOTALCOST = @C, TOTALPROFIT = @P, DISCOUNTAMOUNT = @D
                WHERE SALEID = @Id", conn, trans))
            {
                upd.Parameters.AddWithValue("@C", totalCost);
                upd.Parameters.AddWithValue("@P", totalProfit);
                upd.Parameters.AddWithValue("@D", newDiscountAmount);
                upd.Parameters.AddWithValue("@Id", saleID);
                upd.ExecuteNonQuery();
            }
        }

        public DataTable GetMarketDiscountForPrint(int id)
        {
            return dal.GetMarketDiscountById(id);
        }
    }
}
