using System;
using System.Collections.Generic;
using InventaPro.Models;
using InventaPro.DAL;

namespace InventaPro.BLL
{
    public class PurchaseBLL
    {
        private readonly IPurchaseDAL purchaseDAL;

        public PurchaseBLL(IPurchaseDAL purchaseDal = null)
        {
            purchaseDAL = purchaseDal ?? new PurchaseDAL();
        }

        public List<PurchaseInvoice> GetAllPurchases()
        {
            return purchaseDAL.GetAllPurchases();
        }

        public List<Supplier> GetAllSuppliers()
        {
            return purchaseDAL.GetAllSuppliers();
        }

        public int AddSupplier(string supplierName, string phone, string address)
        {
            if (string.IsNullOrWhiteSpace(supplierName))
                throw new ArgumentException("اسم المورد مطلوب");
            
            Supplier supplier = new Supplier
            {
                SupplierName = supplierName.Trim(),
                Phone = phone?.Trim(),
                Address = address?.Trim(),
                IsActive = true
            };
            
            return purchaseDAL.AddSupplier(supplier);
        }

        public List<PurchaseDetail> GetPurchaseDetails(int purchaseId)
        {
            if (purchaseId <= 0)
                throw new ArgumentException("Invalid purchase ID");
            
            return purchaseDAL.GetPurchaseDetails(purchaseId);
        }

        public int CreatePurchase(PurchaseInvoice purchase, List<PurchaseDetail> details)
        {
            // Validation
            if (purchase.SupplierID <= 0)
                throw new ArgumentException("Please select a supplier");
            
            if (string.IsNullOrWhiteSpace(purchase.InvoiceNumber))
                throw new ArgumentException("Invoice number is required");
            
            if (details == null || details.Count == 0)
                throw new ArgumentException("Please add at least one product");
            
            if (purchase.TotalAmount <= 0)
                throw new ArgumentException("Total amount must be greater than zero");
            
            if (purchase.PaidAmount < 0)
                throw new ArgumentException("Paid amount cannot be negative");
            
            if (purchase.PaidAmount > purchase.TotalAmount)
                throw new ArgumentException("Paid amount cannot exceed total amount");
            
            // Create invoice with all details in single transaction
            return purchaseDAL.CreatePurchaseWithDetails(purchase, details);
        }

        public string GenerateInvoiceNumber()
        {
            return $"PUR-{DateTime.Now:yyyyMMdd}-{DateTime.Now:HHmmssfff}";
        }
    }
}
