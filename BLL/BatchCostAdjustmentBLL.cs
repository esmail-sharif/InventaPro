using System;
using FirebirdSql.Data.FirebirdClient;
using InventaPro.DAL;
using InventaPro.Helpers;
using InventaPro.Models;

namespace InventaPro.BLL
{
    /// <summary>
    /// منطق أعمال تعديل تكلفة الدفعات: مسودة → إرسال للموافقة → موافقة/رفض → ترحيل.
    /// </summary>
    public class BatchCostAdjustmentBLL
    {
        private readonly BatchCostAdjustmentDAL dal = new BatchCostAdjustmentDAL();
        private readonly AccountingBLL accountingBLL = new AccountingBLL();

        /// <summary>إنشاء مسودة تعديل تكلفة لطبقة (يُشترط أن تكون الطبقة من شراء ولها مورد).</summary>
        /// <param name="newSalePrice">سعر البيع الجديد (اختياري) — عند الترحيل يُحدَّث سعر البيع للمنتج إذا كان > 0.</param>
        public int CreateDraft(int layerId, decimal newCost, int? userId, decimal? newSalePrice = null, string applySalePriceScope = null,
            decimal? newWWPrice = null, decimal? newWPrice = null, decimal? newRPrice = null, decimal oldSalePrice = 0, string supplierVoucher = null)
        {
            var layer = dal.GetLayerInfo(layerId);
            if (layer == null)
                throw new InvalidOperationException("الطبقة غير موجودة.");
            if (layer.IsArchived != 0)
                throw new InvalidOperationException("لا يمكن تعديل تكلفة طبقة مؤرشفة (منفذة بالكامل).");
            if (layer.RemainingQty <= 0)
                throw new InvalidOperationException("لا توجد كمية متبقية في هذه الطبقة.");
            if (newCost < 0)
                throw new ArgumentException("التكلفة الجديدة يجب أن تكون غير سالبة.");

            decimal oldCost = layer.UnitCost;  // FIFO.UNITCOST بالوحدة الأساسية
            decimal diff = newCost - oldCost;   // الفرق بالوحدة الأساسية (newCost محوَّل مسبقاً من الفورم)

            // التحقق من وجود أي تغيير في التكلفة أو أي من فئات أسعار البيع
            bool hasCostChange = Math.Abs(diff) >= 0.0001m;
            bool hasPriceChange = (newSalePrice.HasValue && newSalePrice.Value > 0) ||
                                 (newWWPrice.HasValue && newWWPrice.Value > 0) ||
                                 (newWPrice.HasValue && newWPrice.Value > 0) ||
                                 (newRPrice.HasValue && newRPrice.Value > 0);

            if (!hasCostChange && !hasPriceChange)
                throw new InvalidOperationException("لا يوجد تغيير في التكلفة أو أي من فئات أسعار البيع؛ لا حاجة لتعديل.");

            decimal soldQty = layer.Quantity - layer.RemainingQty;

            // diff بالوحدة الأساسية → التأثير المالي = diff × الكمية (كلاهما بالوحدة الأساسية)
            decimal inventoryImpact = Math.Round(layer.RemainingQty * diff, 4);
            decimal cogsImpact      = Math.Round(soldQty            * diff, 4);
            int? supplierId = layer.SupplierID.HasValue && layer.SupplierID.Value > 0
                ? layer.SupplierID
                : (int?)null;

            var adj = new BatchCostAdjustment
            {
                LayerID = layerId,
                SupplierID = supplierId.HasValue ? supplierId.Value : 0,
                OldCost = oldCost,
                NewCost = newCost,
                Difference = diff,
                SoldQty = soldQty,
                RemainingQty = layer.RemainingQty,
                InventoryImpact = inventoryImpact,
                CogsImpact = cogsImpact,
                OldSalePrice = oldSalePrice,
                NewSalePrice = (newSalePrice.HasValue && newSalePrice.Value > 0) ? newSalePrice : null,
                NewWWPrice = newWWPrice,
                NewWPrice = newWPrice,
                NewRPrice = newRPrice,
                ApplySalePriceScope = applySalePriceScope,
                Status = "Draft",
                CreatedBy = userId,
                VoucherNumber = supplierVoucher // تمرير رقم السند اليدوي
            };

            using (var conn = new FbConnection(FirebirdConnection.GetConnectionString()))
            {
                conn.Open();
                var tran = conn.BeginTransaction();
                try
                {
                    int id = dal.Insert(adj, conn, tran);
                    tran.Commit();
                    return id;
                }
                catch
                {
                    tran.Rollback();
                    throw;
                }
            }
        }

        /// <summary>إرسال التعديل للموافقة (Draft → PendingApproval).</summary>
        public void SubmitForApproval(int adjustmentId)
        {
            var adj = dal.GetById(adjustmentId);
            if (adj == null)
                throw new InvalidOperationException("التعديل غير موجود.");
            if (adj.Status != "Draft")
                throw new InvalidOperationException("يمكن إرسال المسودات فقط للموافقة. الحالة الحالية: " + adj.Status);
            using (var conn = new FbConnection(FirebirdConnection.GetConnectionString()))
            {
                conn.Open();
                var tran = conn.BeginTransaction();
                try
                {
                    dal.UpdateStatus(adjustmentId, "PendingApproval", null, null, conn, tran);
                    tran.Commit();
                }
                catch
                {
                    tran.Rollback();
                    throw;
                }
            }
        }

        /// <summary>الموافقة على التعديل (Draft أو PendingApproval → Approved).</summary>
        public void Approve(int adjustmentId, int? approvedBy)
        {
            var adj = dal.GetById(adjustmentId);
            if (adj == null)
                throw new InvalidOperationException("التعديل غير موجود.");
            if (adj.Status != "PendingApproval" && adj.Status != "Draft")
                throw new InvalidOperationException("يُسمح بالموافقة فقط على التعديلات المعلقة أو المسودات. الحالة الحالية: " + adj.Status);
            using (var conn = new FbConnection(FirebirdConnection.GetConnectionString()))
            {
                conn.Open();
                var tran = conn.BeginTransaction();
                try
                {
                    dal.UpdateStatus(adjustmentId, "Approved", approvedBy, DateTime.Now, conn, tran);
                    tran.Commit();
                }
                catch
                {
                    tran.Rollback();
                    throw;
                }
            }
        }

        /// <summary>رفض التعديل (PendingApproval → Rejected).</summary>
        public void Reject(int adjustmentId)
        {
            var adj = dal.GetById(adjustmentId);
            if (adj == null)
                throw new InvalidOperationException("التعديل غير موجود.");
            if (adj.Status != "PendingApproval")
                throw new InvalidOperationException("يُسمح بالرفض فقط للتعديلات المعلقة. الحالة الحالية: " + adj.Status);
            using (var conn = new FbConnection(FirebirdConnection.GetConnectionString()))
            {
                conn.Open();
                var tran = conn.BeginTransaction();
                try
                {
                    dal.UpdateStatus(adjustmentId, "Rejected", null, null, conn, tran);
                    tran.Commit();
                }
                catch
                {
                    tran.Rollback();
                    throw;
                }
            }
        }

        /// <summary>ترحيل التعديل: إنشاء القيد المحاسبي، تحديث تكلفة الطبقة، تحديث حالة التعديل. يُنفَّذ داخل معاملة واحدة.</summary>
        public void Post(int adjustmentId, DateTime? transactionDate = null)
        {
            var adj = dal.GetById(adjustmentId);
            if (adj == null)
                throw new InvalidOperationException("التعديل غير موجود.");
            if (adj.Status != "Approved")
                throw new InvalidOperationException("يُسمح بترحيل التعديلات الموافق عليها فقط. الحالة الحالية: " + adj.Status);

            DbRetryHelper.ExecuteWithRetry(() =>
            {
                TransactionCoordinator.Execute((conn, tran) =>
                {
                    int txnId = accountingBLL.PostBatchCostAdjustmentTransaction(
                        adjustmentId, adj.InventoryImpact, adj.CogsImpact,
                        $"تعديل تكلفة دفعة - تعديل #{adjustmentId}", transactionDate, conn, tran);
                    dal.UpdateLayerUnitCost(adj.LayerID, adj.NewCost, conn, tran);
                    dal.IncrementLayerAdjustmentCount(adj.LayerID, conn, tran);
                    dal.UpdateTransactionId(adjustmentId, txnId, conn, tran);
                    int productId = dal.GetProductIdByLayerId(adj.LayerID, conn, tran);
                    if (productId > 0)
                    {
                        dal.SetProductHasSupplierDiscount(productId, 1, conn, tran);

                        // أسعار التجاوز للطبقة المخفضة فقط (FIFO Override)
                        // هذه الأسعار تُستخدم عند بيع المخزون المخفض دون المساس بأسعار المنتج الأصلي
                        decimal effectiveSalePrice = (adj.NewSalePrice.HasValue && adj.NewSalePrice.Value > 0)
                            ? adj.NewSalePrice.Value
                            : adj.OldSalePrice;

                        dal.UpdateLayerSalePricesOverride(adj.LayerID,
                            (adj.NewRPrice.HasValue  && adj.NewRPrice.Value  > 0) ? adj.NewRPrice.Value  : effectiveSalePrice,
                            (adj.NewWPrice.HasValue  && adj.NewWPrice.Value  > 0) ? adj.NewWPrice.Value  : 0,
                            (adj.NewWWPrice.HasValue && adj.NewWWPrice.Value > 0) ? adj.NewWWPrice.Value : 0,
                            conn, tran);
                        // ملاحظة: لا نُعدّل PRODUCTUNITPRICES لأن الخصم يخص هذه الدفعة فقط
                        // أسعار المنتج الأصلي تبقى كما هي للمخزون العادي
                    }
                }, System.Data.IsolationLevel.ReadCommitted);
            });
        }

        public void Reverse(int adjustmentId, DateTime? reversalDate = null)
        {
            var adj = dal.GetById(adjustmentId);
            if (adj == null)
                throw new InvalidOperationException("التعديل غير موجود.");
            if (adj.Status != "Posted")
                throw new InvalidOperationException("يُسمح بعكس التعديلات المُرحّلة فقط. الحالة الحالية: " + adj.Status);
            if (!adj.TransactionID.HasValue)
                throw new InvalidOperationException("لا يوجد رقم قيد مرتبط بهذا التعديل.");
            DbRetryHelper.ExecuteWithRetry(() =>
            {
                TransactionCoordinator.Execute((conn, tran) =>
                {
                    int revTxnId = accountingBLL.CreateReversingEntry(adj.TransactionID.Value, reversalDate);
                    dal.UpdateLayerUnitCost(adj.LayerID, adj.OldCost, conn, tran);
                    dal.UpdateStatus(adjustmentId, "Reversed", null, null, conn, tran);
                }, System.Data.IsolationLevel.ReadCommitted);
            });
        }

        public BatchCostAdjustment GetById(int adjustmentId) => dal.GetById(adjustmentId);
        public System.Collections.Generic.List<BatchCostAdjustment> GetByStatus(string status) => dal.GetByStatus(status);
        public FifoLayerInfo GetLayerInfo(int layerId) => dal.GetLayerInfo(layerId);
        public System.Collections.Generic.List<(int ProductID, string ProductName)> GetProductsInStock(int? supplierId = null) => dal.GetProductsInStock(supplierId);
        public System.Collections.Generic.List<FifoLayerInfo> GetEditableLayers(int? productId = null, int? supplierId = null) => dal.GetEditableLayers(productId, supplierId);
        public System.Collections.Generic.List<(int SupplierID, string SupplierName)> GetSuppliersWithStock() => dal.GetSuppliersWithStock();
        public System.Collections.Generic.List<ProductUnitPriceInfo> GetProductPrices(int productId) => dal.GetProductPrices(productId);
        public System.Collections.Generic.List<(int UnitID, string UnitName, decimal Factor)> GetProductUnits(int productId) => dal.GetProductUnits(productId);
    }
}
