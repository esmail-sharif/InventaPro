using System;
using System.Collections.Generic;
using FirebirdSql.Data.FirebirdClient;
using System.Linq.Expressions;
using InventaPro.Core.Interfaces;
using InventaPro.Models;

namespace InventaPro.Core.Repositories
{
    /// <summary>
    /// Repository للمنتجات
    /// </summary>
    public class ProductRepository : BaseRepository<Product>, IProductRepository
    {
        public ProductRepository(string connectionString) 
            : base(connectionString, "Products")
        {
        }
        
        public override Product GetById(int id)
        {
            using (var connection = GetConnection())
            using (var command = new FbCommand(
                "SELECT * FROM Products WHERE ProductID = @id", connection))
            {
                command.Parameters.AddWithValue("@id", id);
                
                using (var reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return MapToProduct(reader);
                    }
                }
            }
            return null;
        }
        
        public override IEnumerable<Product> GetAll()
        {
            var products = new List<Product>();
            
            using (var connection = GetConnection())
            using (var command = new FbCommand("SELECT * FROM Products", connection))
            using (var reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    products.Add(MapToProduct(reader));
                }
            }
            
            return products;
        }
        
        public override IEnumerable<Product> Find(Expression<Func<Product, bool>> predicate)
        {
            var allProducts = GetAll();
            var compiledPredicate = predicate.Compile();
            var result = new List<Product>();
            
            foreach (var product in allProducts)
            {
                if (compiledPredicate(product))
                {
                    result.Add(product);
                }
            }
            
            return result;
        }
        
        public override void Add(Product entity)
        {
            var query = @"INSERT INTO Products 
                (InternalCode, SupplierCode, Barcode, ProductName, GenericName, 
                 CategoryID, UnitOfMeasure, MinimumStock, ProfitMargin, IsActive)
                VALUES 
                (@internalCode, @supplierCode, @barcode, @productName, @genericName,
                 @categoryId, @unitOfMeasure, @minStock, @profitMargin, @isActive)";
            
            var parameters = new Dictionary<string, object>
            {
                { "@internalCode", entity.InternalCode },
                { "@supplierCode", entity.SupplierCode },
                { "@barcode", entity.Barcode },
                { "@productName", entity.ProductName },
                { "@genericName", entity.GenericName },
                { "@categoryId", entity.CategoryID },
                { "@unitOfMeasure", entity.UnitOfMeasure },
                { "@minStock", entity.MinimumStock },
                { "@profitMargin", entity.ProfitMargin },
                { "@isActive", entity.IsActive }
            };
            
            ExecuteNonQuery(query, parameters);
        }
        
        public override void Update(Product entity)
        {
            var query = @"UPDATE Products SET
                InternalCode = @internalCode,
                SupplierCode = @supplierCode,
                Barcode = @barcode,
                ProductName = @productName,
                GenericName = @genericName,
                CategoryID = @categoryId,
                UnitOfMeasure = @unitOfMeasure,
                MinimumStock = @minStock,
                ProfitMargin = @profitMargin,
                IsActive = @isActive
                WHERE ProductID = @id";
            
            var parameters = new Dictionary<string, object>
            {
                { "@id", entity.ProductID },
                { "@internalCode", entity.InternalCode },
                { "@supplierCode", entity.SupplierCode },
                { "@barcode", entity.Barcode },
                { "@productName", entity.ProductName },
                { "@genericName", entity.GenericName },
                { "@categoryId", entity.CategoryID },
                { "@unitOfMeasure", entity.UnitOfMeasure },
                { "@minStock", entity.MinimumStock },
                { "@profitMargin", entity.ProfitMargin },
                { "@isActive", entity.IsActive }
            };
            
            ExecuteNonQuery(query, parameters);
        }
        
        public override void Delete(int id)
        {
            var query = "DELETE FROM Products WHERE ProductID = @id";
            var parameters = new Dictionary<string, object> { { "@id", id } };
            ExecuteNonQuery(query, parameters);
        }
        
        public IEnumerable<Product> GetLowStockProducts(int threshold)
        {
            var products = new List<Product>();
            
            using (var connection = GetConnection())
            using (var command = new FbCommand(
                "SELECT * FROM Products WHERE CurrentStock <= @threshold", connection))
            {
                command.Parameters.AddWithValue("@threshold", threshold);
                
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        products.Add(MapToProduct(reader));
                    }
                }
            }
            
            return products;
        }
        
        public IEnumerable<Product> GetByCategory(string category)
        {
            var products = new List<Product>();
            
            using (var connection = GetConnection())
            using (var command = new FbCommand(
                @"SELECT p.* FROM Products p 
                  INNER JOIN Categories c ON p.CategoryID = c.CategoryID 
                  WHERE c.CategoryName = @category", connection))
            {
                command.Parameters.AddWithValue("@category", category);
                
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        products.Add(MapToProduct(reader));
                    }
                }
            }
            
            return products;
        }
        
        public Product GetByBarcode(string barcode)
        {
            using (var connection = GetConnection())
            using (var command = new FbCommand(
                "SELECT * FROM Products WHERE Barcode = @barcode", connection))
            {
                command.Parameters.AddWithValue("@barcode", barcode);
                
                using (var reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return MapToProduct(reader);
                    }
                }
            }
            return null;
        }
        
        public bool UpdateStock(int productId, decimal quantity)
        {
            var query = "UPDATE Products SET CurrentStock = CurrentStock + @quantity WHERE ProductID = @id";
            var parameters = new Dictionary<string, object>
            {
                { "@id", productId },
                { "@quantity", quantity }
            };
            
            try
            {
                ExecuteNonQuery(query, parameters);
                return true;
            }
            catch
            {
                return false;
            }
        }
        
        private Product MapToProduct(FbDataReader reader)
        {
            return new Product
            {
                ProductID = Convert.ToInt32(reader["ProductID"]),
                InternalCode = reader["InternalCode"]?.ToString(),
                SupplierCode = reader["SupplierCode"]?.ToString(),
                Barcode = reader["Barcode"]?.ToString(),
                ProductName = reader["ProductName"]?.ToString(),
                GenericName = reader["GenericName"]?.ToString(),
                CategoryID = reader["CategoryID"] != DBNull.Value 
                    ? Convert.ToInt32(reader["CategoryID"]) 
                    : (int?)null,
                CategoryName = reader.GetOrdinal("CategoryName") >= 0 && reader["CategoryName"] != DBNull.Value
                    ? reader["CategoryName"].ToString()
                    : null,
                UnitOfMeasure = reader["UnitOfMeasure"]?.ToString(),
                MinimumStock = reader["MinimumStock"] != DBNull.Value 
                    ? Convert.ToDecimal(reader["MinimumStock"]) 
                    : 0,
                ProfitMargin = reader["ProfitMargin"] != DBNull.Value 
                    ? Convert.ToDecimal(reader["ProfitMargin"]) 
                    : 0,
                CurrentStock = reader["CurrentStock"] != DBNull.Value 
                    ? Convert.ToDecimal(reader["CurrentStock"]) 
                    : 0,
                Cartons = reader.GetOrdinal("Cartons") >= 0 && reader["Cartons"] != DBNull.Value
                    ? Convert.ToInt32(reader["Cartons"])
                    : 0,
                Packs = reader.GetOrdinal("Packs") >= 0 && reader["Packs"] != DBNull.Value
                    ? Convert.ToInt32(reader["Packs"])
                    : 0,
                IsActive = reader["IsActive"] != DBNull.Value 
                    ? Convert.ToBoolean(reader["IsActive"]) 
                    : true,
                CreatedAt = reader["CreatedAt"] != DBNull.Value 
                    ? Convert.ToDateTime(reader["CreatedAt"]) 
                    : DateTime.Now,
                CreatedBy = reader["CreatedBy"] != DBNull.Value 
                    ? Convert.ToInt32(reader["CreatedBy"]) 
                    : (int?)null
            };
        }
    }
}
