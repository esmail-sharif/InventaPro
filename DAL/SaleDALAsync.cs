using System;
using System.Collections.Generic;
using FirebirdSql.Data.FirebirdClient;
using System.Threading.Tasks;
using InventaPro.Models;

namespace InventaPro.DAL
{
    /// <summary>
    /// نسخة Async من SaleDAL لتحسين الأداء وعدم تجميد الواجهة
    /// </summary>
    public partial class SaleDAL
    {
        public async Task<List<SaleInvoice>> GetAllSalesAsync()
        {
            return await Task.Run(() => GetAllSales());
        }

        public async Task<int> CreateSaleWithDetailsAsync(SaleInvoice sale, List<SaleDetail> details)
        {
            return await Task.Run(() => CreateSaleWithDetails(sale, details));
        }

        public async Task<List<Customer>> GetAllCustomersAsync()
        {
            return await Task.Run(() => GetAllCustomers());
        }

        public async Task<int> AddCustomerAsync(Customer customer)
        {
            return await Task.Run(() => AddCustomer(customer));
        }

        public async Task<List<SaleDetail>> GetSaleDetailsAsync(int saleId)
        {
            return await Task.Run(() => GetSaleDetails(saleId));
        }
    }
}
