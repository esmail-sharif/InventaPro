using System;
using System.Collections.Generic;
using FirebirdSql.Data.FirebirdClient;
using InventaPro.DAL;
using InventaPro.Helpers;



namespace InventaPro.BLL
{
    public class AccountingBLL
    {
        private readonly IAccountingDAL accountingDAL;
        private readonly AccountingPeriodDAL periodDAL = new AccountingPeriodDAL();

        public AccountingBLL(IAccountingDAL dal = null)
        {
            accountingDAL = dal ?? new AccountingDAL();
        }

        /// <summary>التحقق من أن تاريخ المعاملة يقع ضمن فترة مفتوحة (قفل الفترات المحاسبية).</summary>
        private void ValidatePeriod(DateTime transactionDate)
        {
            var period = periodDAL.GetPeriodByDate(transactionDate);
            if (period == null)
            {
                int y = transactionDate.Year;
                DateTime start = new DateTime(y, 1, 1);
                DateTime end = new DateTime(y, 12, 31);
                try
                {
                    periodDAL.Create($"السنة المالية {y}", start, end);
                    period = periodDAL.GetPeriodByDate(transactionDate);
                }
                catch
                {
                    // تجاهل وإنهاء برسالة واضحة
                }
                if (period == null)
                    throw new InvalidOperationException("لا توجد فترة محاسبية معرفة لهذا التاريخ. الرجاء إنشاء فترة من شاشة إدارة الفترات.");
            }
            if (period.Status == "Closed")
                throw new InvalidOperationException($"الفترة المحاسبية «{period.PeriodName}» مغلقة. لا يمكن ترحيل قيود في فترة مغلقة.");
            if (period.Status == "Archived")
                throw new InvalidOperationException("هذه الفترة مؤرشفة ومقفلة نهائياً.");
        }

        /// <summary>
        /// قيد فاتورة بيع: قيدان إلزاميان.
        /// قيد 1: مدين (1110 أو 1140) ← دائن 4100 (الإيراد).
        /// قيد 2: مدين 5100 (تكلفة المبيعات) ← دائن 1130 (المخزون) عند وجود تكلفة.
        /// ملاحظة: totalAmount = صافي الفاتورة بعد الخصم (netAmount).
        /// </summary>
        public int PostSaleTransaction(int saleID, string invoiceNumber, decimal totalAmount,
            decimal paidAmount, string paymentType, int? customerID, decimal totalCost, DateTime? transactionDate = null,
            FbConnection externalConn = null, FbTransaction externalTran = null)
        {
            if (accountingDAL.HasTransactionByReference("SaleInvoice", saleID))
                throw new InvalidOperationException("تم ترحيل قيد لهذه الفاتورة مسبقاً؛ لا يُسمح بالترحيل المزدوج.");
            DateTime txDate = transactionDate ?? DateTime.Now;
            ValidatePeriod(txDate);
            try
            {
                List<JournalEntryData> entries = new List<JournalEntryData>();
                int customersAccountID = accountingDAL.GetAccountIDByCode("1140");
                int revenueAccountID = accountingDAL.GetAccountIDByCode("4100");
                int cashAccountID = accountingDAL.GetAccountIDByCode("1110");

                if (paymentType == "نقدي")
                {
                    // نقدي كامل: مدين الصندوق بالمبلغ الكامل
                    entries.Add(new JournalEntryData
                    {
                        AccountID = cashAccountID,
                        DebitAmount = totalAmount,
                        CreditAmount = 0,
                        Description = $"قيد بيع نقدي - فاتورة {invoiceNumber} - مدين النقدية"
                    });
                }
                else if (paymentType == "جزئي" && paidAmount > 0 && paidAmount < totalAmount)
                {
                    // جزئي: مدين الصندوق بالمدفوع + مدين العملاء بالمتبقي
                    decimal remaining = totalAmount - paidAmount;
                    entries.Add(new JournalEntryData
                    {
                        AccountID = cashAccountID,
                        DebitAmount = paidAmount,
                        CreditAmount = 0,
                        Description = $"قيد بيع جزئي - فاتورة {invoiceNumber} - مدين النقدية ({paidAmount:N2})"
                    });
                    entries.Add(new JournalEntryData
                    {
                        AccountID = customersAccountID,
                        DebitAmount = remaining,
                        CreditAmount = 0,
                        Description = $"قيد بيع جزئي - فاتورة {invoiceNumber} - مدين العملاء ({remaining:N2})"
                    });
                }
                else
                {
                    // آجل: مدين العملاء بالمبلغ الكامل
                    entries.Add(new JournalEntryData
                    {
                        AccountID = customersAccountID,
                        DebitAmount = totalAmount,
                        CreditAmount = 0,
                        Description = $"قيد بيع آجل - فاتورة {invoiceNumber} - مدين العملاء"
                    });
                }

                entries.Add(new JournalEntryData
                {
                    AccountID = revenueAccountID,
                    DebitAmount = 0,
                    CreditAmount = totalAmount,
                    Description = $"قيد بيع - فاتورة {invoiceNumber} - دائن إيرادات المبيعات"
                });

                if (totalCost > 0)
                {
                    int cogsAccountID = accountingDAL.GetAccountIDByCode("5100");
                    int inventoryAccountID = accountingDAL.GetAccountIDByCode("1130");
                    entries.Add(new JournalEntryData
                    {
                        AccountID = cogsAccountID,
                        DebitAmount = totalCost,
                        CreditAmount = 0,
                        Description = $"قيد تكلفة مبيعات - فاتورة {invoiceNumber}"
                    });
                    entries.Add(new JournalEntryData
                    {
                        AccountID = inventoryAccountID,
                        DebitAmount = 0,
                        CreditAmount = totalCost,
                        Description = $"قيد تكلفة مبيعات - فاتورة {invoiceNumber} - دائن المخزون"
                    });
                }

                int txnId = accountingDAL.CreateAccountingTransaction(
                    "Sale", "SaleInvoice", saleID, entries,
                    $"قيد فاتورة بيع {invoiceNumber}", txDate,
                    externalConn, externalTran);
                AuditLogHelper.Log("ترحيل", "قيد", txnId, $"SaleInvoice {invoiceNumber} (ID:{saleID})");
                return txnId;
            }
            catch (Exception ex)
            {
                throw new Exception($"فشل إنشاء القيد المحاسبي: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// قيد فاتورة شراء (دورة المشتريات).
        /// شراء نقدي: من ح/ المخزون (1130) إلى ح/ الصندوق (1110) — مع إضافة QTYIN في INVENTORYLEDGER (ضمن PurchaseDAL).
        /// شراء آجل: من ح/ المخزون (1130) إلى ح/ الموردين (2110).
        /// </summary>
        public int PostPurchaseTransaction(int purchaseID, string invoiceNumber, decimal totalAmount,
            decimal paidAmount, string paymentType, int? supplierID, DateTime? transactionDate = null)
        {
            if (accountingDAL.HasTransactionByReference("PurchaseInvoice", purchaseID))
                throw new InvalidOperationException("تم ترحيل قيد لهذه الفاتورة مسبقاً؛ لا يُسمح بالترحيل المزدوج.");
            DateTime txDate = transactionDate ?? DateTime.Now;
            ValidatePeriod(txDate);
            try
            {
                List<JournalEntryData> entries = new List<JournalEntryData>();
                int inventoryAccountID = accountingDAL.GetAccountIDByCode("1130");
                int suppliersAccountID = accountingDAL.GetAccountIDByCode("2110");
                int cashAccountID = accountingDAL.GetAccountIDByCode("1110");

                // —— الطرف المدين: ح/ المخزون ——
                entries.Add(new JournalEntryData
                {
                    AccountID = inventoryAccountID,
                    DebitAmount = totalAmount,
                    CreditAmount = 0,
                    Description = $"قيد شراء - فاتورة {invoiceNumber} - مدين المخزون"
                });

                // —— الطرف الدائن: شراء نقدي → دائن الصندوق؛ شراء آجل → دائن الموردين
                if (paymentType == "نقدي")
                {
                    entries.Add(new JournalEntryData
                    {
                        AccountID = cashAccountID,
                        DebitAmount = 0,
                        CreditAmount = totalAmount,
                        Description = $"قيد شراء نقدي - فاتورة {invoiceNumber} - دائن الصندوق"
                    });
                }
                else
                {
                    entries.Add(new JournalEntryData
                    {
                        AccountID = suppliersAccountID,
                        DebitAmount = 0,
                        CreditAmount = totalAmount,
                        Description = $"قيد شراء آجل - فاتورة {invoiceNumber} - دائن الموردين"
                    });
                }

                int txnId = accountingDAL.CreateAccountingTransaction(
                    "Purchase", "PurchaseInvoice", purchaseID, entries,
                    $"قيد فاتورة شراء {invoiceNumber}", txDate);
                AuditLogHelper.Log("ترحيل", "قيد", txnId, $"PurchaseInvoice {invoiceNumber} (ID:{purchaseID})");
                return txnId;
            }
            catch (Exception ex)
            {
                throw new Exception($"فشل إنشاء القيد المحاسبي: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// قيد مرتجع بيع: قيدان محاسبيان (مثل البيع تماماً).
        /// قيد 1: مدين مردود المبيعات (405) ← دائن 1140 أو 1110 (عكس الإيراد).
        /// قيد 2: مدين 1130 (المخزون) ← دائن 5100 (عكس تكلفة المبيعات).
        /// </summary>
        public int PostSaleReturnTransaction(int returnID, string returnNumber, decimal returnAmount, decimal returnCost, int? customerID, string paymentType = "نقدي", DateTime? transactionDate = null,
            FbConnection externalConn = null, FbTransaction externalTran = null)
        {
            if (accountingDAL.HasTransactionByReference("SaleReturn", returnID))
                throw new InvalidOperationException("تم ترحيل قيد لهذا المرتجع مسبقاً؛ لا يُسمح بالترحيل المزدوج.");
            DateTime txDate = transactionDate ?? DateTime.Now;
            ValidatePeriod(txDate);
            try
            {
                List<JournalEntryData> entries = new List<JournalEntryData>();
                int returnsRevenueAccountID;
                try { returnsRevenueAccountID = accountingDAL.GetAccountIDByCode("405"); }
                catch { returnsRevenueAccountID = accountingDAL.GetAccountIDByCode("4100"); }

                int creditAccountID = (paymentType == "آجل" || paymentType == "جزئي")
                    ? accountingDAL.GetAccountIDByCode("1140")
                    : accountingDAL.GetAccountIDByCode("1110");

                // —— قيد 1: عكس الإيراد (مدين مردود المبيعات ← دائن العملاء/الصندوق) ——
                entries.Add(new JournalEntryData
                {
                    AccountID = returnsRevenueAccountID,
                    DebitAmount = returnAmount,
                    CreditAmount = 0,
                    Description = $"قيد مرتجع بيع - {returnNumber} - مدين مردودات المبيعات"
                });
                entries.Add(new JournalEntryData
                {
                    AccountID = creditAccountID,
                    DebitAmount = 0,
                    CreditAmount = returnAmount,
                    Description = $"قيد مرتجع بيع - {returnNumber} - دائن العملاء/الصندوق"
                });

                // —— قيد 2: عكس تكلفة المبيعات (مدين المخزون ← دائن تكلفة المبيعات) ——
                if (returnCost > 0)
                {
                    int inventoryAccountID = accountingDAL.GetAccountIDByCode("1130");
                    int cogsAccountID = accountingDAL.GetAccountIDByCode("5100");
                    entries.Add(new JournalEntryData
                    {
                        AccountID = inventoryAccountID,
                        DebitAmount = returnCost,
                        CreditAmount = 0,
                        Description = $"قيد مرتجع بيع - {returnNumber} - إعادة بضاعة للمخزون"
                    });
                    entries.Add(new JournalEntryData
                    {
                        AccountID = cogsAccountID,
                        DebitAmount = 0,
                        CreditAmount = returnCost,
                        Description = $"قيد مرتجع بيع - {returnNumber} - عكس تكلفة المبيعات"
                    });
                }

                int txnId = accountingDAL.CreateAccountingTransaction(
                    "SaleReturn", "SaleReturn", returnID, entries,
                    $"قيد مرتجع بيع {returnNumber}", txDate, externalConn, externalTran);
                AuditLogHelper.Log("ترحيل", "قيد", txnId, $"SaleReturn {returnNumber} (ID:{returnID})");
                return txnId;
            }
            catch (Exception ex)
            {
                throw new Exception($"فشل إنشاء القيد المحاسبي: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// قيد مردود مشتريات (دورة المشتريات): من ح/ الموردين إلى ح/ مردودات المشتريات + خصم المخزون.
        /// القيد 1: مدين 2110 (الموردين) ← دائن 5110 (مردودات المشتريات).
        /// القيد 2: مدين 5110 (مردودات المشتريات) ← دائن 1130 (المخزون) — لأن البضاعة خرجت فعلاً.
        /// </summary>
        public int PostPurchaseReturnTransaction(int returnID, string returnNumber, decimal returnAmount, int? supplierID, string paymentType = "نقدي", DateTime? transactionDate = null)
        {
            if (accountingDAL.HasTransactionByReference("PurchaseReturn", returnID))
                throw new InvalidOperationException("تم ترحيل قيد لهذا المرتجع مسبقاً؛ لا يُسمح بالترحيل المزدوج.");
            DateTime txDate = transactionDate ?? DateTime.Now;
            ValidatePeriod(txDate);
            try
            {
                List<JournalEntryData> entries = new List<JournalEntryData>();
                int suppliersAccountID = accountingDAL.GetAccountIDByCode("2110");
                int inventoryAccountID = accountingDAL.GetAccountIDByCode("1130");

                int purchaseReturnAccountID;
                try { purchaseReturnAccountID = accountingDAL.GetAccountIDByCode("5110"); }
                catch { purchaseReturnAccountID = accountingDAL.GetAccountIDByCode("1130"); }

                // —— القيد 1: مدين الموردين ← دائن مردودات المشتريات ——
                entries.Add(new JournalEntryData
                {
                    AccountID = suppliersAccountID,
                    DebitAmount = returnAmount,
                    CreditAmount = 0,
                    Description = $"قيد مردود مشتريات - {returnNumber} - مدين الموردين"
                });
                entries.Add(new JournalEntryData
                {
                    AccountID = purchaseReturnAccountID,
                    DebitAmount = 0,
                    CreditAmount = returnAmount,
                    Description = $"قيد مردود مشتريات - {returnNumber} - دائن المردودات"
                });

                int txnId = accountingDAL.CreateAccountingTransaction(
                    "PurchaseReturn", "PurchaseReturn", returnID, entries,
                    $"قيد مردود مشتريات {returnNumber}", txDate);
                AuditLogHelper.Log("ترحيل", "قيد", txnId, $"PurchaseReturn {returnNumber} (ID:{returnID})");
                return txnId;
            }
            catch (Exception ex)
            {
                throw new Exception($"فشل إنشاء القيد المحاسبي: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// قيد سند قبض (تحصيل من عميل): زيادة النقدية وخصم من دين العميل فقط (لا إيراد).
        /// المعادلة: مدين 1110 أو 1120 ← دائن 1140.
        /// </summary>
        public int PostCustomerPaymentTransaction(int voucherID, string voucherNumber, decimal paidAmount, string paymentMethod, DateTime? transactionDate = null)
        {
            if (accountingDAL.HasTransactionByReference("PaymentVoucher", voucherID))
                throw new InvalidOperationException("تم ترحيل قيد لهذا السند مسبقاً؛ لا يُسمح بالترحيل المزدوج.");
            DateTime txDate = transactionDate ?? DateTime.Now;
            ValidatePeriod(txDate);
            try
            {
                List<JournalEntryData> entries = new List<JournalEntryData>();
                int cashAccountID = (paymentMethod == "بنك" || paymentMethod == "شيك" || paymentMethod == "تحويل بنكي")
                    ? accountingDAL.GetAccountIDByCode("1120")
                    : accountingDAL.GetAccountIDByCode("1110");
                int customersAccountID = accountingDAL.GetAccountIDByCode("1140");

                // —— الطرف المدين ——
                entries.Add(new JournalEntryData
                {
                    AccountID = cashAccountID,
                    DebitAmount = paidAmount,
                    CreditAmount = 0,
                    Description = $"قيد سند قبض - {voucherNumber} - مدين الصندوق/البنك"
                });

                // —— الطرف الدائن ——
                entries.Add(new JournalEntryData
                {
                    AccountID = customersAccountID,
                    DebitAmount = 0,
                    CreditAmount = paidAmount,
                    Description = $"قيد سند قبض - {voucherNumber} - دائن العملاء"
                });

                int txnId = accountingDAL.CreateAccountingTransaction(
                    "CustomerPayment", "PaymentVoucher", voucherID, entries,
                    $"قيد سند قبض {voucherNumber} - المبلغ: {paidAmount:N2}", txDate);
                AuditLogHelper.Log("ترحيل", "قيد", txnId, $"PaymentVoucher قبض {voucherNumber} (ID:{voucherID})");
                return txnId;
            }
            catch (Exception ex)
            {
                throw new Exception($"فشل إنشاء القيد المحاسبي: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// قيد سداد مورد: Dr 2110 ← Cr 1110/1120.
        /// إذا كانت هناك عمولة (commissionAmount > 0): Cr إضافي لحساب إيرادات العمولة (4200).
        /// </summary>
        public int PostSupplierPaymentTransaction(int voucherID, string voucherNumber, decimal amount,
            string paymentMethod, DateTime? transactionDate = null, decimal commissionAmount = 0)
        {
            if (accountingDAL.HasTransactionByReference("PaymentVoucher", voucherID))
                throw new InvalidOperationException("تم ترحيل قيد لهذا السند مسبقاً؛ لا يُسمح بالترحيل المزدوج.");
            DateTime txDate = transactionDate ?? DateTime.Now;
            ValidatePeriod(txDate);
            try
            {
                List<JournalEntryData> entries = new List<JournalEntryData>();
                int debitAccountID = accountingDAL.GetAccountIDByCode("2110");
                int creditAccountID = (paymentMethod == "بنك" || paymentMethod == "شيك" || paymentMethod == "تحويل بنكي")
                    ? accountingDAL.GetAccountIDByCode("1120")
                    : accountingDAL.GetAccountIDByCode("1110");

                // مدين الموردون بالمبلغ الكامل
                entries.Add(new JournalEntryData
                {
                    AccountID    = debitAccountID,
                    DebitAmount  = amount,
                    CreditAmount = 0,
                    Description  = $"قيد سند صرف - {voucherNumber} - مدين الموردون"
                });

                // دائن الصندوق/البنك بالمبلغ الكامل
                entries.Add(new JournalEntryData
                {
                    AccountID    = creditAccountID,
                    DebitAmount  = 0,
                    CreditAmount = amount,
                    Description  = $"قيد سند صرف - {voucherNumber} - دائن الصندوق/البنك"
                });

                // قيد العمولة: Dr 2110 ← Cr 4200 (إيرادات العمولة)
                if (commissionAmount > 0)
                {
                    int commissionAccountID;
                    try { commissionAccountID = accountingDAL.GetAccountIDByCode("4200"); }
                    catch { commissionAccountID = accountingDAL.GetAccountIDByCode("4100"); }

                    entries.Add(new JournalEntryData
                    {
                        AccountID    = debitAccountID,
                        DebitAmount  = commissionAmount,
                        CreditAmount = 0,
                        Description  = $"عمولة تسديد - {voucherNumber}"
                    });
                    entries.Add(new JournalEntryData
                    {
                        AccountID    = commissionAccountID,
                        DebitAmount  = 0,
                        CreditAmount = commissionAmount,
                        Description  = $"إيراد عمولة تسديد - {voucherNumber}"
                    });
                }

                int txnId = accountingDAL.CreateAccountingTransaction(
                    "SupplierPayment", "PaymentVoucher", voucherID, entries,
                    $"قيد سند صرف {voucherNumber}", txDate);
                AuditLogHelper.Log("ترحيل", "قيد", txnId, $"PaymentVoucher صرف {voucherNumber} (ID:{voucherID})");
                return txnId;
            }
            catch (Exception ex)
            {
                throw new Exception($"فشل إنشاء القيد المحاسبي: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// قيد ترحيل خصم المورد على البضاعة في المخزن فقط.
        /// الآلية: قيمة التخفيض = (انخفاض سعر الوحدة) × الكمية الموجودة في المخزن فقط.
        /// القيد: مدين 2110 (الموردين) ← دائن 5120 (خصومات الموردين) بمبلغ تأثير المخزون فقط.
        /// </summary>
        public int PostBatchCostAdjustmentTransaction(int adjustmentID, decimal inventoryImpact, decimal cogsImpact, string description = null, DateTime? transactionDate = null,
            FbConnection externalConn = null, FbTransaction externalTran = null)
        {
            if (accountingDAL.HasTransactionByReference("BatchCostAdjustment", adjustmentID))
                throw new InvalidOperationException("تم ترحيل قيد لهذا التعديل مسبقاً؛ لا يُسمح بالترحيل المزدوج.");
            DateTime txDate = transactionDate ?? DateTime.Now;
            ValidatePeriod(txDate);
            // خصم المورد على البضاعة في المخزن فقط: نرحّل تأثير المخزون فقط (لا تأثير تكلفة المبيعات)
            decimal absInv = Math.Abs(inventoryImpact);
            if (absInv <= 0)
                return 0;
            List<JournalEntryData> entries = new List<JournalEntryData>();
            int suppliersAccountID = accountingDAL.GetAccountIDByCode("2110");
            
            // استخدام حساب "خصومات الموردين" الجديد (5120)
            int supplierRebateAccountID;
            try { supplierRebateAccountID = accountingDAL.GetAccountIDByCode("5120"); }
            catch { supplierRebateAccountID = accountingDAL.GetAccountIDByCode("1130"); } // Fallback to Inventory if not found

            entries.Add(new JournalEntryData
            {
                AccountID = suppliersAccountID,
                DebitAmount = absInv,
                CreditAmount = 0,
                Description = description ?? $"خصم مورد (بونصة) - تخفيض قيمة بضاعة بالمخزن - تعديل #{adjustmentID}"
            });
            entries.Add(new JournalEntryData
            {
                AccountID = supplierRebateAccountID,
                DebitAmount = 0,
                CreditAmount = absInv,
                Description = $"تعديل تكلفة دفعة #{adjustmentID} - تأثير المخزون (خصم مورد)"
            });

            // Step 2 — إضافة قيد COGS إذا كانت هناك كمية مباعة من هذه الدفعة
            decimal absCogs = Math.Abs(cogsImpact);
            if (absCogs > 0)
            {
                int cogsAccountID;
                try { cogsAccountID = accountingDAL.GetAccountIDByCode("5100"); }
                catch { cogsAccountID = supplierRebateAccountID; }

                entries.Add(new JournalEntryData
                {
                    AccountID = suppliersAccountID,
                    DebitAmount = absCogs,
                    CreditAmount = 0,
                    Description = $"تعديل تكلفة دفعة #{adjustmentID} - عكس COGS للكمية المباعة"
                });
                entries.Add(new JournalEntryData
                {
                    AccountID = cogsAccountID,
                    DebitAmount = 0,
                    CreditAmount = absCogs,
                    Description = $"تعديل تكلفة دفعة #{adjustmentID} - تخفيض تكلفة المبيعات (COGS)"
                });
            }

            int txnId = accountingDAL.CreateAccountingTransaction(
                "BatchCostAdjustment", "BatchCostAdjustment", adjustmentID, entries,
                description ?? $"قيد تعديل تكلفة دفعة #{adjustmentID}", txDate, externalConn, externalTran);
            AuditLogHelper.Log("ترحيل", "قيد", txnId, $"BatchCostAdjustment #{adjustmentID}");
            return txnId;
        }

        /// <summary>
        /// قيد خصم على البضاعة في السوق: مدين 2110 (الموردين)، دائن 1140 (عملاء). يقلل مديونية العميل ورصيدنا مع المورد.
        /// </summary>
        public int PostMarketDiscountTransaction(int marketDiscountID, decimal amount, string description = null, DateTime? transactionDate = null,
            FbConnection externalConn = null, FbTransaction externalTran = null)
        {
            if (accountingDAL.HasTransactionByReference("MarketDiscount", marketDiscountID))
                throw new InvalidOperationException("تم ترحيل قيد لهذا الخصم مسبقاً؛ لا يُسمح بالترحيل المزدوج.");
            if (amount <= 0)
                throw new ArgumentException("مبلغ الخصم يجب أن يكون أكبر من صفر.", nameof(amount));
            DateTime txDate = transactionDate ?? DateTime.Now;
            ValidatePeriod(txDate);
            List<JournalEntryData> entries = new List<JournalEntryData>();
            int suppliersAccountID = accountingDAL.GetAccountIDByCode("2110");
            int customersAccountID = accountingDAL.GetAccountIDByCode("1140");

            entries.Add(new JournalEntryData
            {
                AccountID = suppliersAccountID,
                DebitAmount = amount,
                CreditAmount = 0,
                Description = description ?? $"خصم سوق - سند #{marketDiscountID} - مدين الموردون"
            });
            entries.Add(new JournalEntryData
            {
                AccountID = customersAccountID,
                DebitAmount = 0,
                CreditAmount = amount,
                Description = description ?? $"خصم سوق - سند #{marketDiscountID} - دائن العملاء"
            });

            int txnId = accountingDAL.CreateAccountingTransaction(
                "MarketDiscount", "MarketDiscount", marketDiscountID, entries,
                description ?? $"قيد خصم على البضاعة في السوق #{marketDiscountID}", txDate, externalConn, externalTran);
            AuditLogHelper.Log("ترحيل", "قيد", txnId, $"MarketDiscount #{marketDiscountID}");
            return txnId;
        }

        /// <summary>
        /// إنشاء قيد عكسي لمعاملة مرحّلة (نفس الحسابات مع قلب المدين والدائن).
        /// يُسمح فقط إذا كانت الفترة المحاسبية لتاريخ القيد العكسي مفتوحة.
        /// </summary>
        /// <param name="transactionID">معرف القيد الأصلي.</param>
        /// <param name="reversalDate">تاريخ القيد العكسي؛ إن لم يُمرَّر يُستخدم التاريخ الحالي.</param>
        /// <returns>معرف القيد العكسي الجديد.</returns>
        public int CreateReversingEntry(int transactionID, DateTime? reversalDate = null)
        {
            DateTime txDate = reversalDate ?? DateTime.Now;
            ValidatePeriod(txDate);
            return accountingDAL.CreateReversingTransaction(transactionID, txDate);
        }

        /// <summary>
        /// إلغاء قيد بشكل احترافي: إنشاء قيد عكسي (قلب المدين والدائن) ثم وضع القيد الأصلي كـ Void.
        /// يُسمح فقط إذا كانت الفترة المحاسبية مفتوحة لتاريخ القيد العكسي.
        /// </summary>
        public bool VoidTransaction(int transactionID)
        {
            var txDate = accountingDAL.GetTransactionDate(transactionID);
            if (txDate.HasValue)
                ValidatePeriod(txDate.Value);
            if (accountingDAL.HasReversingTransaction(transactionID))
            {
                bool ok = accountingDAL.VoidTransaction(transactionID);
                if (ok) AuditLogHelper.Log("إلغاء", "قيد", transactionID, "قيد ملغى");
                return ok;
            }
            // تاريخ القيد العكسي = تاريخ القيد الأصلي لظهور العكس في نفس الفترة المحاسبية
            DateTime reversalDate = txDate ?? DateTime.Now;
            ValidatePeriod(reversalDate);
            accountingDAL.CreateReversingTransaction(transactionID, reversalDate);
            bool result = accountingDAL.VoidTransaction(transactionID);
            if (result) AuditLogHelper.Log("إلغاء", "قيد", transactionID, "قيد ملغى مع قيد عكسي");
            return result;
        }

        /// <summary>
        /// قيد خصم مورد مرتبط بفاتورة بيع (خصم بعد البيع): مدين 2110 (الموردين) ← دائن 5100 (تكلفة المبيعات).
        /// يُستخدم عندما يكون الخصم مرتبطاً بكمية مباعة ضمن فاتورة بيع.
        /// </summary>
        public int PostSupplierMarketDiscountForSale(int marketDiscountID, decimal supplierDiscountAmount, DateTime? transactionDate = null,
            FbConnection externalConn = null, FbTransaction externalTran = null)
        {
            if (supplierDiscountAmount <= 0) return 0;
            DateTime txDate = transactionDate ?? DateTime.Now;
            ValidatePeriod(txDate);
            int suppliersAccountID = accountingDAL.GetAccountIDByCode("2110");
            int cogsAccountID = accountingDAL.GetAccountIDByCode("5100");
            var entries = new System.Collections.Generic.List<JournalEntryData>
            {
                new JournalEntryData { AccountID = suppliersAccountID, DebitAmount = supplierDiscountAmount, CreditAmount = 0, Description = "خصم مورد مرتبط بفاتورة بيع" },
                new JournalEntryData { AccountID = cogsAccountID, DebitAmount = 0, CreditAmount = supplierDiscountAmount, Description = "عكس جزء من تكلفة المبيعات نتيجة خصم مورد" }
            };
            int txnId = accountingDAL.CreateAccountingTransaction(
                "SupplierDiscount", "MarketDiscount", marketDiscountID, entries,
                $"خصم مورد بعد البيع لسند خصم #{marketDiscountID}", txDate, externalConn, externalTran);
            AuditLogHelper.Log("ترحيل", "قيد", txnId, $"SupplierDiscount MarketDiscount #{marketDiscountID}");
            return txnId;
        }

        /// <summary>
        /// قيد خصم عميل لاحق لفاتورة بيع: مدين 405 (مردودات المبيعات/خصومات) ← دائن 1140 (العملاء).
        /// </summary>
        public int PostCustomerInvoiceDiscountAdjustment(int marketDiscountID, decimal customerDiscountAmount, DateTime? transactionDate = null,
            FbConnection externalConn = null, FbTransaction externalTran = null)
        {
            if (customerDiscountAmount <= 0) return 0;
            DateTime txDate = transactionDate ?? DateTime.Now;
            ValidatePeriod(txDate);
            int returnsRevenueAccountID;
            try { returnsRevenueAccountID = accountingDAL.GetAccountIDByCode("405"); }
            catch { returnsRevenueAccountID = accountingDAL.GetAccountIDByCode("4100"); }
            int customersAccountID = accountingDAL.GetAccountIDByCode("1140");
            var entries = new System.Collections.Generic.List<JournalEntryData>
            {
                new JournalEntryData { AccountID = returnsRevenueAccountID, DebitAmount = customerDiscountAmount, CreditAmount = 0, Description = "خصم عميل لاحق لفاتورة" },
                new JournalEntryData { AccountID = customersAccountID, DebitAmount = 0, CreditAmount = customerDiscountAmount, Description = "تخفيض ذمم عملاء نتيجة خصم" }
            };
            int txnId = accountingDAL.CreateAccountingTransaction(
                "CustomerDiscount", "MarketDiscount", marketDiscountID, entries,
                $"خصم عميل لاحق لفاتورة لسند خصم #{marketDiscountID}", txDate, externalConn, externalTran);
            AuditLogHelper.Log("ترحيل", "قيد", txnId, $"CustomerDiscount MarketDiscount #{marketDiscountID}");
            return txnId;
        }

        public int PostDrawingsTransaction(decimal amount, DateTime? transactionDate = null, string description = null)
        {
            if (amount <= 0) throw new ArgumentException("المبلغ يجب أن يكون أكبر من صفر.", nameof(amount));
            DateTime txDate = transactionDate ?? DateTime.Now;
            ValidatePeriod(txDate);
            int drawingsAccountID = accountingDAL.GetAccountIDByCode("3200");
            int cashAccountID = accountingDAL.GetAccountIDByCode("1110");
            var entries = new System.Collections.Generic.List<JournalEntryData>
            {
                new JournalEntryData { AccountID = drawingsAccountID, DebitAmount = amount, CreditAmount = 0, Description = description ?? "قيد مسحوبات" },
                new JournalEntryData { AccountID = cashAccountID, DebitAmount = 0, CreditAmount = amount, Description = "قيد مسحوبات - دائن الصندوق" }
            };
            int txnId = accountingDAL.CreateAccountingTransaction(
                "Drawings", "Drawings", 0, entries, description ?? $"مسحوبات بمبلغ {amount:N2}", txDate);
            AuditLogHelper.Log("ترحيل", "قيد", txnId, "مسحوبات");
            return txnId;
        }

        /// <summary>
        /// Step 6 — Profit Report من الحسابات (الحقيقة المالية).
        /// الربح = إيرادات المبيعات (4100) - تكلفة المبيعات (5100) + خصومات الموردين (5120)
        /// لا يعتمد على SaleInvoices.TotalProfit.
        /// </summary>
        public ProfitSummary GetProfitFromAccounts(DateTime fromDate, DateTime toDate)
        {
            using (var conn = DatabaseConnection.GetConnection())
            {
                conn.Open();
                var result = new ProfitSummary { FromDate = fromDate, ToDate = toDate };

                decimal GetAccountBalance(string accountCode, bool debitPositive)
                {
                    try
                    {
                        using (var cmd = new FbCommand(@"
                            SELECT COALESCE(SUM(je.DEBITAMOUNT),0) - COALESCE(SUM(je.CREDITAMOUNT),0)
                            FROM JOURNALENTRIES je
                            INNER JOIN ACCOUNTINGTRANSACTIONS txn ON je.TRANSACTIONID = txn.TRANSACTIONID
                            INNER JOIN CHARTOFACCOUNTS coa ON je.ACCOUNTID = coa.ACCOUNTID
                            WHERE coa.ACCOUNTCODE = @Code
                              AND txn.TRANSACTIONDATE >= @From
                              AND txn.TRANSACTIONDATE <= @To
                              AND txn.STATUS IN ('Posted','مكتمل')", conn))
                        {
                            cmd.Parameters.AddWithValue("@Code", accountCode);
                            cmd.Parameters.AddWithValue("@From", fromDate);
                            cmd.Parameters.AddWithValue("@To",   toDate);
                            object o = cmd.ExecuteScalar();
                            decimal net = o != null && o != DBNull.Value ? Convert.ToDecimal(o) : 0m;
                            return debitPositive ? net : -net;
                        }
                    }
                    catch { return 0m; }
                }

                // ── الربح المحاسبي ────────────────────────────────────────────
                result.Revenue           = GetAccountBalance("4100", false); // إيرادات المبيعات
                result.SalesReturns      = GetAccountBalance("405",  true);  // مردودات المبيعات
                result.COGS              = GetAccountBalance("5100", true);  // تكلفة المبيعات
                result.SupplierDiscounts = GetAccountBalance("5120", false); // خصومات الموردين
                result.CommissionRevenue = GetAccountBalance("4200", false); // عمولة التسديد

                // Sales Profit = Sales − COGS − Returns − Discounts(405)
                decimal salesProfit = result.Revenue - result.SalesReturns - result.COGS;

                // Total Profit = Sales Profit + Commission + Supplier Discounts
                result.GrossProfit = salesProfit + result.CommissionRevenue + result.SupplierDiscounts;

                // ── الربح النقدي ──────────────────────────────────────────────
                try
                {
                    using (var cmd = new FbCommand(@"
                        SELECT COALESCE(SUM(je.CREDITAMOUNT),0)
                        FROM JOURNALENTRIES je
                        INNER JOIN ACCOUNTINGTRANSACTIONS txn ON je.TRANSACTIONID = txn.TRANSACTIONID
                        INNER JOIN CHARTOFACCOUNTS coa ON je.ACCOUNTID = coa.ACCOUNTID
                        WHERE coa.ACCOUNTCODE IN ('1110','1120')
                          AND txn.TRANSACTIONTYPE = 'CustomerPayment'
                          AND txn.TRANSACTIONDATE >= @From
                          AND txn.TRANSACTIONDATE <= @To
                          AND txn.STATUS IN ('Posted','مكتمل')", conn))
                    {
                        cmd.Parameters.AddWithValue("@From", fromDate);
                        cmd.Parameters.AddWithValue("@To",   toDate);
                        object o = cmd.ExecuteScalar();
                        result.CashReceipts = o != null && o != DBNull.Value ? Convert.ToDecimal(o) : 0m;
                    }

                    using (var cmd = new FbCommand(@"
                        SELECT COALESCE(SUM(je.DEBITAMOUNT),0)
                        FROM JOURNALENTRIES je
                        INNER JOIN ACCOUNTINGTRANSACTIONS txn ON je.TRANSACTIONID = txn.TRANSACTIONID
                        INNER JOIN CHARTOFACCOUNTS coa ON je.ACCOUNTID = coa.ACCOUNTID
                        WHERE coa.ACCOUNTCODE = '2110'
                          AND txn.TRANSACTIONTYPE = 'SupplierPayment'
                          AND txn.TRANSACTIONDATE >= @From
                          AND txn.TRANSACTIONDATE <= @To
                          AND txn.STATUS IN ('Posted','مكتمل')", conn))
                    {
                        cmd.Parameters.AddWithValue("@From", fromDate);
                        cmd.Parameters.AddWithValue("@To",   toDate);
                        object o = cmd.ExecuteScalar();
                        result.CashPayments = o != null && o != DBNull.Value ? Convert.ToDecimal(o) : 0m;
                    }
                }
                catch { }

                // Cash Profit = Cash Receipts - Cash Payments + Commission
                result.CashProfit = result.CashReceipts - result.CashPayments + result.CommissionRevenue;

                return result;
            }
        }
    }

    /// <summary>Step 6 — ملخص الربح من الحسابات.</summary>
    public class ProfitSummary
    {
        public DateTime FromDate          { get; set; }
        public DateTime ToDate            { get; set; }
        // ── الربح المحاسبي ────────────────────────────────────────────────────
        public decimal Revenue            { get; set; }  // 4100
        public decimal SalesReturns       { get; set; }  // 405
        public decimal COGS               { get; set; }  // 5100
        public decimal SupplierDiscounts  { get; set; }  // 5120
        public decimal CommissionRevenue  { get; set; }  // 4200
        public decimal GrossProfit        { get; set; }  // المحاسبي
        // ── الربح النقدي ──────────────────────────────────────────────────────
        public decimal CashReceipts       { get; set; }  // تحصيل من العملاء
        public decimal CashPayments       { get; set; }  // دفع للموردين
        public decimal CashProfit         { get; set; }  // النقدي
    }
}
