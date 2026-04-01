using System;
using System.Collections.Generic;
using System.Data;
using FirebirdSql.Data.FirebirdClient;
using InventaPro.Models;

namespace InventaPro.DAL
{
    public class SupplierDAL
    {
        public List<Supplier> GetAllSuppliers()
        {
            List<Supplier> suppliers = new List<Supplier>();
            using (var conn = DatabaseConnection.GetConnection())
            {
                conn.Open();
                string query = "SELECT * FROM SUPPLIERS WHERE ISACTIVE = 1 ORDER BY SUPPLIERNAME";
                using (var cmd = new FbCommand(query, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        suppliers.Add(new Supplier
                        {
                            SupplierID = Convert.ToInt32(reader["SUPPLIERID"]),
                            SupplierName = reader["SUPPLIERNAME"].ToString(),
                            ContactPerson = reader["CONTACTPERSON"]?.ToString(),
                            Phone = reader["PHONE"]?.ToString(),
                            Email = reader["EMAIL"]?.ToString(),
                            Address = reader["ADDRESS"]?.ToString(),
                            LastSaleInvoiceNumber = reader["LASTSALEINVOICENUMBER"] != DBNull.Value ? Convert.ToInt32(reader["LASTSALEINVOICENUMBER"]) : 0,
                            InvoicePrefix = reader["INVOICEPREFIX"]?.ToString(),
                            IsActive = Convert.ToInt32(reader["ISACTIVE"]) == 1
                        });
                    }
                }
            }
            return suppliers;
        }

        public string GetNextSupplierInvoiceNumber(int supplierId, FbConnection conn, FbTransaction transaction)
        {
            string prefix = "";
            int lastNumber = 0;

            string query = "SELECT INVOICEPREFIX, LASTSALEINVOICENUMBER FROM SUPPLIERS WHERE SUPPLIERID = @ID";
            using (var cmd = new FbCommand(query, conn, transaction))
            {
                cmd.Parameters.AddWithValue("@ID", supplierId);
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        prefix = reader["INVOICEPREFIX"]?.ToString();
                        if (string.IsNullOrWhiteSpace(prefix))
                        {
                            // إذا لم يكن هناك بادئة محددة للمورد، نستخدم معرف المورد لضمان عدم التكرار بين الموردين.
                            prefix = "S" + supplierId;
                        }
                        lastNumber = reader["LASTSALEINVOICENUMBER"] != DBNull.Value ? Convert.ToInt32(reader["LASTSALEINVOICENUMBER"]) : 0;
                    }
                }
            }

            int nextNumber = lastNumber + 1;
            
            // تحديث الرقم الأخير في جدول الموردين
            string updateQuery = "UPDATE SUPPLIERS SET LASTSALEINVOICENUMBER = @Next WHERE SUPPLIERID = @ID";
            using (var updateCmd = new FbCommand(updateQuery, conn, transaction))
            {
                updateCmd.Parameters.AddWithValue("@Next", nextNumber);
                updateCmd.Parameters.AddWithValue("@ID", supplierId);
                updateCmd.ExecuteNonQuery();
            }

            return $"{prefix}-{nextNumber:D5}";
        }

        public Supplier GetSupplierById(int supplierId)
        {
            using (var conn = DatabaseConnection.GetConnection())
            {
                conn.Open();
                string query = "SELECT * FROM SUPPLIERS WHERE SUPPLIERID = @ID";
                using (var cmd = new FbCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@ID", supplierId);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Supplier
                            {
                                SupplierID = Convert.ToInt32(reader["SUPPLIERID"]),
                                SupplierName = reader["SUPPLIERNAME"].ToString(),
                                Phone = reader["PHONE"]?.ToString(),
                                InvoicePrefix = reader["INVOICEPREFIX"]?.ToString(),
                                LastSaleInvoiceNumber = reader["LASTSALEINVOICENUMBER"] != DBNull.Value ? Convert.ToInt32(reader["LASTSALEINVOICENUMBER"]) : 0
                            };
                        }
                    }
                }
            }
            return null;
        }
    }
}
