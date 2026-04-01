using System;
using System.Collections.Generic;
using FirebirdSql.Data.FirebirdClient;
using System.Threading.Tasks;
using InventaPro.Models;

namespace InventaPro.DAL
{
    /// <summary>
    /// نسخة Async من PurchaseDAL لتحسين الأداء وعدم تجميد الواجهة
    /// </summary>
    public partial class PurchaseDAL
    {
        public async Task<List<PurchaseInvoice>> GetAllPurchasesAsync()
        {
            return await Task.Run(() => GetAllPurchases());
        }

        public async Task<int> CreatePurchaseWithDetailsAsync(PurchaseInvoice purchase, List<PurchaseDetail> details)
        {
            return await Task.Run(() => CreatePurchaseWithDetails(purchase, details));
        }

        public async Task<List<Supplier>> GetAllSuppliersAsync()
        {
            return await Task.Run(() => GetAllSuppliers());
        }

        public async Task<int> AddSupplierAsync(Supplier supplier)
        {
            return await Task.Run(() => AddSupplier(supplier));
        }

        public async Task<List<PurchaseDetail>> GetPurchaseDetailsAsync(int purchaseId)
        {
            return await Task.Run(() => GetPurchaseDetails(purchaseId));
        }
    }
}
