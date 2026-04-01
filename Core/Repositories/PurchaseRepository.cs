using System;
using System.Collections.Generic;
using FirebirdSql.Data.FirebirdClient;
using System.Linq.Expressions;
using InventaPro.Models;

namespace InventaPro.Core.Repositories
{
    /// <summary>
    /// Repository للمشتريات
    /// </summary>
    public class PurchaseRepository : BaseRepository<Purchase>
    {
        public PurchaseRepository(string connectionString) 
            : base(connectionString, "Purchases")
        {
        }
        
        public override Purchase GetById(int id)
        {
            using (var connection = GetConnection())
            using (var command = new FbCommand(
                "SELECT * FROM Purchases WHERE PurchaseID = @id", connection))
            {
                command.Parameters.AddWithValue("@id", id);
                
                using (var reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return MapToPurchase(reader);
                    }
                }
            }
            return null;
        }
        
        public override IEnumerable<Purchase> GetAll()
        {
            var purchases = new List<Purchase>();
            
            using (var connection = GetConnection())
            using (var command = new FbCommand("SELECT * FROM Purchases ORDER BY PurchaseDate DESC", connection))
            using (var reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    purchases.Add(MapToPurchase(reader));
                }
            }
            
            return purchases;
        }
        
        public override IEnumerable<Purchase> Find(Expression<Func<Purchase, bool>> predicate)
        {
            var allPurchases = GetAll();
            var compiledPredicate = predicate.Compile();
            var result = new List<Purchase>();
            
            foreach (var purchase in allPurchases)
            {
                if (compiledPredicate(purchase))
                {
                    result.Add(purchase);
                }
            }
            
            return result;
        }
        
        public override void Add(Purchase entity)
        {
            var query = @"INSERT INTO Purchases 
                (ProductID, ProductName, Quantity, UnitPrice, TotalPrice, 
                 PurchaseDate, Supplier, InvoiceNumber, Notes)
                VALUES 
                (@productId, @productName, @quantity, @unitPrice, @totalPrice,
                 @purchaseDate, @supplier, @invoice, @notes)";
            
            var parameters = new Dictionary<string, object>
            {
                { "@productId", entity.ProductID },
                { "@productName", entity.ProductName },
                { "@quantity", entity.Quantity },
                { "@unitPrice", entity.UnitPrice },
                { "@totalPrice", entity.TotalPrice },
                { "@purchaseDate", entity.PurchaseDate },
                { "@supplier", entity.Supplier },
                { "@invoice", entity.InvoiceNumber },
                { "@notes", entity.Notes }
            };
            
            ExecuteNonQuery(query, parameters);
        }
        
        public override void Update(Purchase entity)
        {
            var query = @"UPDATE Purchases SET
                ProductID = @productId,
                ProductName = @productName,
                Quantity = @quantity,
                UnitPrice = @unitPrice,
                TotalPrice = @totalPrice,
                PurchaseDate = @purchaseDate,
                Supplier = @supplier,
                InvoiceNumber = @invoice,
                Notes = @notes
                WHERE PurchaseID = @id";
            
            var parameters = new Dictionary<string, object>
            {
                { "@id", entity.PurchaseID },
                { "@productId", entity.ProductID },
                { "@productName", entity.ProductName },
                { "@quantity", entity.Quantity },
                { "@unitPrice", entity.UnitPrice },
                { "@totalPrice", entity.TotalPrice },
                { "@purchaseDate", entity.PurchaseDate },
                { "@supplier", entity.Supplier },
                { "@invoice", entity.InvoiceNumber },
                { "@notes", entity.Notes }
            };
            
            ExecuteNonQuery(query, parameters);
        }
        
        public override void Delete(int id)
        {
            var query = "DELETE FROM Purchases WHERE PurchaseID = @id";
            var parameters = new Dictionary<string, object> { { "@id", id } };
            ExecuteNonQuery(query, parameters);
        }
        
        public IEnumerable<Purchase> GetByDateRange(DateTime startDate, DateTime endDate)
        {
            var purchases = new List<Purchase>();
            
            using (var connection = GetConnection())
            using (var command = new FbCommand(
                "SELECT * FROM Purchases WHERE PurchaseDate BETWEEN @start AND @end ORDER BY PurchaseDate DESC", 
                connection))
            {
                command.Parameters.AddWithValue("@start", startDate);
                command.Parameters.AddWithValue("@end", endDate);
                
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        purchases.Add(MapToPurchase(reader));
                    }
                }
            }
            
            return purchases;
        }
        
        public IEnumerable<Purchase> GetBySupplier(string supplier)
        {
            var purchases = new List<Purchase>();
            
            using (var connection = GetConnection())
            using (var command = new FbCommand(
                "SELECT * FROM Purchases WHERE Supplier = @supplier ORDER BY PurchaseDate DESC", 
                connection))
            {
                command.Parameters.AddWithValue("@supplier", supplier);
                
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        purchases.Add(MapToPurchase(reader));
                    }
                }
            }
            
            return purchases;
        }
        
        private Purchase MapToPurchase(FbDataReader reader)
        {
            return new Purchase
            {
                PurchaseID = Convert.ToInt32(reader["PurchaseID"]),
                ProductID = Convert.ToInt32(reader["ProductID"]),
                ProductName = reader["ProductName"].ToString(),
                Quantity = Convert.ToInt32(reader["Quantity"]),
                UnitPrice = Convert.ToDecimal(reader["UnitPrice"]),
                TotalPrice = Convert.ToDecimal(reader["TotalPrice"]),
                PurchaseDate = Convert.ToDateTime(reader["PurchaseDate"]),
                Supplier = reader["Supplier"].ToString(),
                InvoiceNumber = reader["InvoiceNumber"].ToString(),
                Notes = reader["Notes"].ToString()
            };
        }
    }
}
