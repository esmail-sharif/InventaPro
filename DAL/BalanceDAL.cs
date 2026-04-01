using System;
using System.Collections.Generic;
using FirebirdSql.Data.FirebirdClient;

namespace InventaPro.DAL
{
    /// <summary>
    /// ملاحظة: هذا الكلاس يحتاج إلى جداول CustomerBalances و SupplierBalances و BalanceUsage
    /// والتي لم يتم إنشاؤها بعد في قاعدة البيانات الحالية.
    /// يمكن إضافتها لاحقاً حسب الحاجة.
    /// </summary>
    public class BalanceDAL
    {
        /// <summary>
        /// إنشاء رصيد للعميل
        /// </summary>
        public int CreateCustomerBalance(int customerID, decimal amount, string referenceType, 
            int referenceID, DateTime? expiryDate = null)
        {
            using (FbConnection conn = new FbConnection(FirebirdConnection.GetConnectionString()))
            {
                string query = @"
                    INSERT INTO CustomerBalances 
                    (CustomerID, BalanceType, Amount, UsedAmount, RemainingAmount, ReferenceType, ReferenceID, Status, ExpiryDate, CreatedAt)
                    VALUES (@CustomerID, 'Credit', @Amount, 0, @Amount, @ReferenceType, @ReferenceID, 'Active', @ExpiryDate, CURRENT_TIMESTAMP)
                    RETURNING BalanceID";

                using (FbCommand cmd = new FbCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@CustomerID", customerID);
                    cmd.Parameters.AddWithValue("@Amount", amount);
                    cmd.Parameters.AddWithValue("@ReferenceType", referenceType);
                    cmd.Parameters.AddWithValue("@ReferenceID", referenceID);
                    cmd.Parameters.AddWithValue("@ExpiryDate", (object)expiryDate ?? DBNull.Value);
                    
                    conn.Open();
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        /// <summary>
        /// إنشاء رصيد للمورد
        /// </summary>
        public int CreateSupplierBalance(int supplierID, decimal amount, string referenceType, 
            int referenceID, DateTime? expiryDate = null)
        {
            using (FbConnection conn = new FbConnection(FirebirdConnection.GetConnectionString()))
            {
                string query = @"
                    INSERT INTO SupplierBalances 
                    (SupplierID, BalanceType, Amount, UsedAmount, RemainingAmount, ReferenceType, ReferenceID, Status, ExpiryDate, CreatedAt)
                    VALUES (@SupplierID, 'Credit', @Amount, 0, @Amount, @ReferenceType, @ReferenceID, 'Active', @ExpiryDate, CURRENT_TIMESTAMP)
                    RETURNING BalanceID";

                using (FbCommand cmd = new FbCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@SupplierID", supplierID);
                    cmd.Parameters.AddWithValue("@Amount", amount);
                    cmd.Parameters.AddWithValue("@ReferenceType", referenceType);
                    cmd.Parameters.AddWithValue("@ReferenceID", referenceID);
                    cmd.Parameters.AddWithValue("@ExpiryDate", (object)expiryDate ?? DBNull.Value);
                    
                    conn.Open();
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        /// <summary>
        /// الحصول على الأرصدة المتاحة للعميل
        /// </summary>
        public List<CustomerBalanceInfo> GetAvailableCustomerBalances(int customerID)
        {
            List<CustomerBalanceInfo> balances = new List<CustomerBalanceInfo>();

            using (FbConnection conn = new FbConnection(FirebirdConnection.GetConnectionString()))
            {
                string query = @"
                    SELECT BalanceID, Amount, UsedAmount, RemainingAmount, ReferenceType, ReferenceID, CreatedAt, ExpiryDate
                    FROM CustomerBalances
                    WHERE CustomerID = @CustomerID 
                    AND Status = 'Active' 
                    AND RemainingAmount > 0
                    AND (ExpiryDate IS NULL OR ExpiryDate > CURRENT_TIMESTAMP)
                    ORDER BY CreatedAt ASC";

                using (FbCommand cmd = new FbCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@CustomerID", customerID);
                    conn.Open();

                    using (FbDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            balances.Add(new CustomerBalanceInfo
                            {
                                BalanceID = Convert.ToInt32(reader["BalanceID"]),
                                Amount = Convert.ToDecimal(reader["Amount"]),
                                UsedAmount = Convert.ToDecimal(reader["UsedAmount"]),
                                RemainingAmount = Convert.ToDecimal(reader["RemainingAmount"]),
                                ReferenceType = reader["ReferenceType"].ToString(),
                                ReferenceID = Convert.ToInt32(reader["ReferenceID"]),
                                CreatedAt = Convert.ToDateTime(reader["CreatedAt"]),
                                ExpiryDate = reader["ExpiryDate"] != DBNull.Value ? 
                                    (DateTime?)Convert.ToDateTime(reader["ExpiryDate"]) : null
                            });
                        }
                    }
                }
            }

            return balances;
        }

        /// <summary>
        /// الحصول على إجمالي الأرصدة المتاحة للعميل
        /// </summary>
        public decimal GetTotalAvailableCustomerBalance(int customerID)
        {
            using (FbConnection conn = new FbConnection(FirebirdConnection.GetConnectionString()))
            {
                string query = @"
                    SELECT COALESCE(SUM(RemainingAmount), 0)
                    FROM CustomerBalances
                    WHERE CustomerID = @CustomerID 
                    AND Status = 'Active' 
                    AND RemainingAmount > 0
                    AND (ExpiryDate IS NULL OR ExpiryDate > CURRENT_TIMESTAMP)";

                using (FbCommand cmd = new FbCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@CustomerID", customerID);
                    conn.Open();
                    return Convert.ToDecimal(cmd.ExecuteScalar());
                }
            }
        }

        /// <summary>
        /// استخدام رصيد العميل (FIFO)
        /// </summary>
        public bool UseCustomerBalance(int customerID, decimal amountToUse, string referenceType, 
            int referenceID, int usedBy)
        {
            using (FbConnection conn = new FbConnection(FirebirdConnection.GetConnectionString()))
            {
                conn.Open();
                FbTransaction transaction = conn.BeginTransaction();

                try
                {
                    decimal remainingToUse = amountToUse;

                    // الحصول على الأرصدة المتاحة (FIFO - الأقدم أولاً)
                    string selectQuery = @"
                        SELECT BalanceID, RemainingAmount
                        FROM CustomerBalances
                        WHERE CustomerID = @CustomerID 
                        AND Status = 'Active' 
                        AND RemainingAmount > 0
                        AND (ExpiryDate IS NULL OR ExpiryDate > CURRENT_TIMESTAMP)
                        ORDER BY CreatedAt ASC";

                    List<(int BalanceID, decimal RemainingAmount)> availableBalances = 
                        new List<(int, decimal)>();

                    using (FbCommand cmd = new FbCommand(selectQuery, conn, transaction))
                    {
                        cmd.Parameters.AddWithValue("@CustomerID", customerID);
                        using (FbDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                availableBalances.Add((
                                    Convert.ToInt32(reader["BalanceID"]),
                                    Convert.ToDecimal(reader["RemainingAmount"])
                                ));
                            }
                        }
                    }

                    // استخدام الأرصدة
                    foreach (var balance in availableBalances)
                    {
                        if (remainingToUse <= 0) break;

                        decimal amountFromThisBalance = Math.Min(remainingToUse, balance.RemainingAmount);

                        // تحديث الرصيد
                        string updateQuery = @"
                            UPDATE CustomerBalances 
                            SET UsedAmount = UsedAmount + @UsedAmount,
                                RemainingAmount = RemainingAmount - @UsedAmount
                            WHERE BalanceID = @BalanceID";

                        using (FbCommand cmd = new FbCommand(updateQuery, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@UsedAmount", amountFromThisBalance);
                            cmd.Parameters.AddWithValue("@BalanceID", balance.BalanceID);
                            cmd.ExecuteNonQuery();
                        }

                        // تسجيل الاستخدام
                        string insertUsageQuery = @"
                            INSERT INTO BalanceUsage 
                            (BalanceID, UsedAmount, ReferenceType, ReferenceID, UsedBy, UsedAt)
                            VALUES (@BalanceID, @UsedAmount, @ReferenceType, @ReferenceID, @UsedBy, CURRENT_TIMESTAMP)";

                        using (FbCommand cmd = new FbCommand(insertUsageQuery, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@BalanceID", balance.BalanceID);
                            cmd.Parameters.AddWithValue("@UsedAmount", amountFromThisBalance);
                            cmd.Parameters.AddWithValue("@ReferenceType", referenceType);
                            cmd.Parameters.AddWithValue("@ReferenceID", referenceID);
                            cmd.Parameters.AddWithValue("@UsedBy", usedBy);
                            cmd.ExecuteNonQuery();
                        }

                        remainingToUse -= amountFromThisBalance;
                    }

                    if (remainingToUse > 0.01m)
                    {
                        throw new InvalidOperationException("الرصيد المتاح غير كافٍ");
                    }

                    transaction.Commit();
                    return true;
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }
    }

    /// <summary>
    /// معلومات رصيد العميل
    /// </summary>
    public class CustomerBalanceInfo
    {
        public int BalanceID { get; set; }
        public decimal Amount { get; set; }
        public decimal UsedAmount { get; set; }
        public decimal RemainingAmount { get; set; }
        public string ReferenceType { get; set; }
        public int ReferenceID { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? ExpiryDate { get; set; }
    }
}
