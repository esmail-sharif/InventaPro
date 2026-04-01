using System;
using System.Data;
using FirebirdSql.Data.FirebirdClient;
using InventaPro.Models;

namespace InventaPro.DAL
{
    public class LocationDAL
    {
        // الحصول على جميع المواقع
        public static DataTable GetAllLocations()
        {
            string query = @"
                SELECT 
                    l.LocationID,
                    l.LocationCode,
                    l.LocationName,
                    l.LocationType,
                    l.ParentLocationID,
                    l.Capacity,
                    p.LocationName AS ParentLocationName
                FROM StorageLocations l
                LEFT JOIN StorageLocations p ON l.ParentLocationID = p.LocationID
                ORDER BY l.LocationCode";
            
            return DatabaseConnection.ExecuteQuery(query);
        }
        
        // إضافة موقع جديد
        public static bool AddLocation(StorageLocation location)
        {
            string query = @"
                INSERT INTO StorageLocations (LocationCode, LocationName, LocationType, ParentLocationID, Capacity)
                VALUES (@code, @name, @type, @parent, @capacity)";
            
            var parameters = new FbParameter[]
            {
                new FbParameter("@code", location.LocationCode),
                new FbParameter("@name", location.LocationName),
                new FbParameter("@type", location.LocationType ?? (object)DBNull.Value),
                new FbParameter("@parent", location.ParentLocationID ?? (object)DBNull.Value),
                new FbParameter("@capacity", location.Capacity ?? (object)DBNull.Value)
            };
            
            return DatabaseConnection.ExecuteNonQuery(query, parameters) > 0;
        }
        
        // تحديث موقع
        public static bool UpdateLocation(StorageLocation location)
        {
            string query = @"
                UPDATE StorageLocations 
                SET LocationCode = @code,
                    LocationName = @name,
                    LocationType = @type,
                    ParentLocationID = @parent,
                    Capacity = @capacity
                WHERE LocationID = @id";
            
            var parameters = new FbParameter[]
            {
                new FbParameter("@id", location.LocationID),
                new FbParameter("@code", location.LocationCode),
                new FbParameter("@name", location.LocationName),
                new FbParameter("@type", location.LocationType ?? (object)DBNull.Value),
                new FbParameter("@parent", location.ParentLocationID ?? (object)DBNull.Value),
                new FbParameter("@capacity", location.Capacity ?? (object)DBNull.Value)
            };
            
            return DatabaseConnection.ExecuteNonQuery(query, parameters) > 0;
        }
        
        // حذف موقع
        public static bool DeleteLocation(int locationId)
        {
            string query = "DELETE FROM StorageLocations WHERE LocationID = @id";
            var parameters = new FbParameter[] { new FbParameter("@id", locationId) };
            return DatabaseConnection.ExecuteNonQuery(query, parameters) > 0;
        }
        
        // الحصول على منتجات في موقع معين
        public static DataTable GetProductsInLocation(int locationId)
        {
            string query = @"
                SELECT 
                    pl.ProductLocationID,
                    pl.ProductID,
                    p.ProductName,
                    p.Barcode,
                    pl.Quantity,
                    pl.LastUpdated
                FROM ProductLocations pl
                INNER JOIN Products p ON pl.ProductID = p.ProductID
                WHERE pl.LocationID = @locationId
                ORDER BY p.ProductName";
            
            var parameters = new FbParameter[] { new FbParameter("@locationId", locationId) };
            return DatabaseConnection.ExecuteQuery(query, parameters);
        }
        
        // نقل منتج بين مواقع
        public static bool TransferProduct(int productId, int fromLocationId, int toLocationId, decimal quantity, int userId)
        {
            using (var conn = DatabaseConnection.GetConnection())
            {
                conn.Open();
                using (var transaction = conn.BeginTransaction())
                {
                    try
                    {
                        // تقليل الكمية من الموقع الأصلي
                        string updateFrom = @"
                            UPDATE ProductLocations 
                            SET Quantity = Quantity - @qty
                            WHERE ProductID = @pid AND LocationID = @fromLoc";
                        
                        using (var cmd = new FbCommand(updateFrom, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@qty", quantity);
                            cmd.Parameters.AddWithValue("@pid", productId);
                            cmd.Parameters.AddWithValue("@fromLoc", fromLocationId);
                            cmd.ExecuteNonQuery();
                        }
                        
                        // زيادة الكمية في الموقع الجديد
                        string updateTo = @"
                            INSERT INTO ProductLocations (ProductID, LocationID, Quantity)
                            VALUES (@pid, @toLoc, @qty)
                            ON CONFLICT(ProductID, LocationID) 
                            DO UPDATE SET Quantity = Quantity + @qty";
                        
                        using (var cmd = new FbCommand(updateTo, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@pid", productId);
                            cmd.Parameters.AddWithValue("@toLoc", toLocationId);
                            cmd.Parameters.AddWithValue("@qty", quantity);
                            cmd.ExecuteNonQuery();
                        }
                        
                        // تسجيل الحركة
                        string logTransfer = @"
                            INSERT INTO InventoryTransfers (ProductID, FromLocationID, ToLocationID, Quantity, UserID)
                            VALUES (@pid, @fromLoc, @toLoc, @qty, @userId)";
                        
                        using (var cmd = new FbCommand(logTransfer, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@pid", productId);
                            cmd.Parameters.AddWithValue("@fromLoc", fromLocationId);
                            cmd.Parameters.AddWithValue("@toLoc", toLocationId);
                            cmd.Parameters.AddWithValue("@qty", quantity);
                            cmd.Parameters.AddWithValue("@userId", userId);
                            cmd.ExecuteNonQuery();
                        }
                        
                        transaction.Commit();
                        return true;
                    }
                    catch
                    {
                        transaction.Rollback();
                        return false;
                    }
                }
            }
        }
    }
}
