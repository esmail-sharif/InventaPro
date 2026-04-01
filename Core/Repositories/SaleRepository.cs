using System;
using System.Collections.Generic;
using FirebirdSql.Data.FirebirdClient;
using System.Linq.Expressions;
using InventaPro.Models;

namespace InventaPro.Core.Repositories
{
    /// <summary>
    /// Repository للمبيعات
    /// </summary>
    public class SaleRepository : BaseRepository<Sale>
    {
        public SaleRepository(string connectionString) 
            : base(connectionString, "Sales")
        {
        }
        
        public override Sale GetById(int id)
        {
            using (var connection = GetConnection())
            using (var command = new FbCommand(
                "SELECT * FROM Sales WHERE SaleID = @id", connection))
            {
                command.Parameters.AddWithValue("@id", id);
                
                using (var reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return MapToSale(reader);
                    }
                }
            }
            return null;
        }
        
        public override IEnumerable<Sale> GetAll()
        {
            var sales = new List<Sale>();
            
            using (var connection = GetConnection())
            using (var command = new FbCommand("SELECT * FROM Sales ORDER BY SaleDate DESC", connection))
            using (var reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    sales.Add(MapToSale(reader));
                }
            }
            
            return sales;
        }
        
        public override IEnumerable<Sale> Find(Expression<Func<Sale, bool>> predicate)
        {
            var allSales = GetAll();
            var compiledPredicate = predicate.Compile();
            var result = new List<Sale>();
            
            foreach (var sale in allSales)
            {
                if (compiledPredicate(sale))
                {
                    result.Add(sale);
                }
            }
            
            return result;
        }
        
        public override void Add(Sale entity)
        {
            var query = @"INSERT INTO Sales 
                (InvoiceNumber, ProductID, ProductName, Quantity, UnitPrice, 
                 TotalPrice, SaleDate, CustomerName, PaymentMethod, Notes)
                VALUES 
                (@invoice, @productId, @productName, @quantity, @unitPrice,
                 @totalPrice, @saleDate, @customerName, @paymentMethod, @notes)";
            
            var parameters = new Dictionary<string, object>
            {
                { "@invoice", entity.InvoiceNumber },
                { "@productId", entity.ProductID },
                { "@productName", entity.ProductName },
                { "@quantity", entity.Quantity },
                { "@unitPrice", entity.UnitPrice },
                { "@totalPrice", entity.TotalPrice },
                { "@saleDate", entity.SaleDate },
                { "@customerName", entity.CustomerName },
                { "@paymentMethod", entity.PaymentMethod },
                { "@notes", entity.Notes }
            };
            
            ExecuteNonQuery(query, parameters);
        }
        
        public override void Update(Sale entity)
        {
            var query = @"UPDATE Sales SET
                InvoiceNumber = @invoice,
                ProductID = @productId,
                ProductName = @productName,
                Quantity = @quantity,
                UnitPrice = @unitPrice,
                TotalPrice = @totalPrice,
                SaleDate = @saleDate,
                CustomerName = @customerName,
                PaymentMethod = @paymentMethod,
                Notes = @notes
                WHERE SaleID = @id";
            
            var parameters = new Dictionary<string, object>
            {
                { "@id", entity.SaleID },
                { "@invoice", entity.InvoiceNumber },
                { "@productId", entity.ProductID },
                { "@productName", entity.ProductName },
                { "@quantity", entity.Quantity },
                { "@unitPrice", entity.UnitPrice },
                { "@totalPrice", entity.TotalPrice },
                { "@saleDate", entity.SaleDate },
                { "@customerName", entity.CustomerName },
                { "@paymentMethod", entity.PaymentMethod },
                { "@notes", entity.Notes }
            };
            
            ExecuteNonQuery(query, parameters);
        }
        
        public override void Delete(int id)
        {
            var query = "DELETE FROM Sales WHERE SaleID = @id";
            var parameters = new Dictionary<string, object> { { "@id", id } };
            ExecuteNonQuery(query, parameters);
        }
        
        public IEnumerable<Sale> GetByDateRange(DateTime startDate, DateTime endDate)
        {
            var sales = new List<Sale>();
            
            using (var connection = GetConnection())
            using (var command = new FbCommand(
                "SELECT * FROM Sales WHERE SaleDate BETWEEN @start AND @end ORDER BY SaleDate DESC", 
                connection))
            {
                command.Parameters.AddWithValue("@start", startDate);
                command.Parameters.AddWithValue("@end", endDate);
                
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        sales.Add(MapToSale(reader));
                    }
                }
            }
            
            return sales;
        }
        
        public IEnumerable<Sale> GetByInvoiceNumber(string invoiceNumber)
        {
            var sales = new List<Sale>();
            
            using (var connection = GetConnection())
            using (var command = new FbCommand(
                "SELECT * FROM Sales WHERE InvoiceNumber = @invoice", connection))
            {
                command.Parameters.AddWithValue("@invoice", invoiceNumber);
                
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        sales.Add(MapToSale(reader));
                    }
                }
            }
            
            return sales;
        }
        
        private Sale MapToSale(FbDataReader reader)
        {
            return new Sale
            {
                SaleID = Convert.ToInt32(reader["SaleID"]),
                InvoiceNumber = reader["InvoiceNumber"].ToString(),
                ProductID = Convert.ToInt32(reader["ProductID"]),
                ProductName = reader["ProductName"].ToString(),
                Quantity = Convert.ToInt32(reader["Quantity"]),
                UnitPrice = Convert.ToDecimal(reader["UnitPrice"]),
                TotalPrice = Convert.ToDecimal(reader["TotalPrice"]),
                SaleDate = Convert.ToDateTime(reader["SaleDate"]),
                CustomerName = reader["CustomerName"].ToString(),
                PaymentMethod = reader["PaymentMethod"].ToString(),
                Notes = reader["Notes"].ToString()
            };
        }
    }
}
