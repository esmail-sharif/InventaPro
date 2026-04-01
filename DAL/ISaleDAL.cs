using System.Collections.Generic;
using FirebirdSql.Data.FirebirdClient;
using InventaPro.Models;

namespace InventaPro.DAL
{
    public interface ISaleDAL
    {
        List<SaleInvoice> GetAllSales();
        List<Customer> GetAllCustomers();
        int AddCustomer(Customer customer);
        List<SaleDetail> GetSaleDetails(int saleId);
        int CreateSaleWithDetails(SaleInvoice sale, List<SaleDetail> details);
        int CreateSaleWithDetails(SaleInvoice sale, List<SaleDetail> details, FbConnection conn, FbTransaction transaction);
        decimal GetSaleTotalCost(int saleID);
    }
}
