using System;
using System.Collections.Generic;
using FirebirdSql.Data.FirebirdClient;
using InventaPro.Models;
using InventaPro.DAL;

namespace InventaPro.BLL
{
    public class SaleBLL
    {
        private readonly ISaleDAL saleDAL;
        private readonly ProductBLL productBLL;

        public SaleBLL(ISaleDAL saleDal = null, ProductBLL productBll = null)
        {
            saleDAL = saleDal ?? new SaleDAL();
            productBLL = productBll ?? new ProductBLL();
        }

        public List<SaleInvoice> GetAllSales()
        {
            return saleDAL.GetAllSales();
        }

        public List<Customer> GetAllCustomers()
        {
            return saleDAL.GetAllCustomers();
        }

        public int AddCustomer(string customerName, string phone, string address)
        {
            if (string.IsNullOrWhiteSpace(customerName))
                throw new ArgumentException("اسم العميل مطلوب");
            
            Customer customer = new Customer
            {
                CustomerName = customerName.Trim(),
                Phone = phone?.Trim(),
                Address = address?.Trim(),
                CreditLimit = 0,
                IsActive = true
            };
            
            return saleDAL.AddCustomer(customer);
        }

        public List<SaleDetail> GetSaleDetails(int saleId)
        {
            if (saleId <= 0)
                throw new ArgumentException("Invalid sale ID");
            
            return saleDAL.GetSaleDetails(saleId);
        }

        public int CreateSale(SaleInvoice sale, List<SaleDetail> details)
        {
            // Validation
            if (string.IsNullOrWhiteSpace(sale.InvoiceNumber))
                throw new ArgumentException("Invoice number is required");
            
            if (details == null || details.Count == 0)
                throw new ArgumentException("Please add at least one product");
            
            if (sale.TotalAmount <= 0)
                throw new ArgumentException("Total amount must be greater than zero");
            
            if (sale.PaidAmount < 0)
                throw new ArgumentException("Paid amount cannot be negative");
            
            if (sale.DiscountAmount < 0)
                throw new ArgumentException("Discount cannot be negative");
            
            // حماية المخزون: التحقق من توفر الكمية قبل أي خصم (مركزي)
            var inventoryGuard = new InventoryGuard();
            foreach (var detail in details)
            {
                decimal requiredQuantityInPacks = detail.Quantity;
                if (detail.UnitID.HasValue)
                    requiredQuantityInPacks = detail.Quantity * productBLL.GetUnitConversionFactor(detail.ProductID, detail.UnitID.Value);
                inventoryGuard.EnsureStockAvailable(detail.ProductID, requiredQuantityInPacks,
                    $"فاتورة بيع - منتج: {detail.ProductName}");
            }

            // Create invoice with all details in single transaction
            return saleDAL.CreateSaleWithDetails(sale, details);
        }

        /// <summary>إنشاء فاتورة بيع وترحيل القيد المحاسبي في وحدة عمل واحدة (إذا فشل الترحيل يُلغى البيع).</summary>
        public int CreateSaleAndPostAccounting(SaleInvoice sale, List<SaleDetail> details, string invoiceNumber, decimal netAmount, decimal paidAmount, string paymentType, DateTime? transactionDate,
            out decimal totalCost)
        {
            if (string.IsNullOrWhiteSpace(sale.InvoiceNumber))
                throw new ArgumentException("Invoice number is required");
            if (details == null || details.Count == 0)
                throw new ArgumentException("Please add at least one product");
            if (sale.TotalAmount <= 0)
                throw new ArgumentException("Total amount must be greater than zero");
            totalCost = 0m;
            var inventoryGuard = new InventoryGuard();
            foreach (var detail in details)
            {
                decimal requiredQuantityInPacks = detail.Quantity;
                if (detail.UnitID.HasValue)
                    requiredQuantityInPacks = detail.Quantity * productBLL.GetUnitConversionFactor(detail.ProductID, detail.UnitID.Value);
                inventoryGuard.EnsureStockAvailable(detail.ProductID, requiredQuantityInPacks,
                    $"فاتورة بيع - منتج: {detail.ProductName}");
            }
            var accountingBLL = new AccountingBLL();
            using (var conn = new FbConnection(DAL.FirebirdConnection.GetConnectionString()))
            {
                conn.Open();
                using (var transaction = conn.BeginTransaction())
                {
                    try
                    {
                        // إذا كانت الفاتورة مرتبطة بمورد، نقوم بتوليد رقم فاتورة خاص بالمورد
                        if (sale.SupplierID.HasValue && sale.SupplierID.Value > 0)
                        {
                            sale.SupplierInvoiceNumber = GenerateSupplierInvoiceNumber(sale.SupplierID.Value, conn, transaction);
                            // اعتماد نفس رقم المورد كرقم الفاتورة الرسمي لضمان فصل الترقيم لكل مورد.
                            sale.InvoiceNumber = sale.SupplierInvoiceNumber;
                        }

                        int saleID = saleDAL.CreateSaleWithDetails(sale, details, conn, transaction);
                        using (var cmd = new FbCommand("SELECT COALESCE(TotalCost, 0) FROM SaleInvoices WHERE SaleID = @SaleID", conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@SaleID", saleID);
                            object o = cmd.ExecuteScalar();
                            totalCost = (o != null && o != DBNull.Value) ? Convert.ToDecimal(o) : 0m;
                        }
                        accountingBLL.PostSaleTransaction(
                            saleID, invoiceNumber, netAmount, paidAmount, paymentType, sale.CustomerID, totalCost,
                            transactionDate, conn, transaction);
                        transaction.Commit();
                        var productDAL = new ProductDAL();
                        new ProductDAL().ClearProductsCache();
                        return saleID;
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        /// <summary>إجمالي تكلفة فاتورة البيع (للقيد المحاسبي - تكلفة المبيعات).</summary>
        public decimal GetSaleTotalCost(int saleID)
        {
            return saleDAL.GetSaleTotalCost(saleID);
        }

        public string GenerateInvoiceNumber()
        {
            return $"SAL-{DateTime.Now:yyyyMMdd}-{DateTime.Now:HHmmssfff}";
        }

        public string GenerateSupplierInvoiceNumber(int supplierId, FbConnection conn, FbTransaction transaction)
        {
            var supplierDAL = new SupplierDAL();
            return supplierDAL.GetNextSupplierInvoiceNumber(supplierId, conn, transaction);
        }

        public decimal CalculateNetAmount(decimal totalAmount, decimal discountAmount)
        {
            if (totalAmount < 0)
                throw new ArgumentException("Total amount cannot be negative");
            
            if (discountAmount < 0)
                throw new ArgumentException("Discount cannot be negative");
            
            if (discountAmount > totalAmount)
                throw new ArgumentException("Discount cannot exceed total amount");
            
            return totalAmount - discountAmount;
        }
    }
}
