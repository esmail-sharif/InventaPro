using System.Collections.Generic;
using InventaPro.Models;

namespace InventaPro.DAL
{
    public interface IPurchaseDAL
    {
        List<PurchaseInvoice> GetAllPurchases();
        List<Supplier> GetAllSuppliers();
        int AddSupplier(Supplier supplier);
        List<PurchaseDetail> GetPurchaseDetails(int purchaseId);
        int CreatePurchaseWithDetails(PurchaseInvoice purchase, List<PurchaseDetail> details);
    }
}
