using System;
using FirebirdSql.Data.FirebirdClient;
using InventaPro.DAL;

namespace InventaPro.BLL
{
    public class SupplierBalanceBLL
    {
        /// <summary>
        /// حساب المبلغ الآجل للمورد = إجمالي المشتريات - المدفوعات - مرتجعات المشتريات (المطبقة) - الخصم (خصم مخزون + خصم سوق).
        /// </summary>
        public decimal GetSupplierBalance(int supplierID)
        {
            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();

                    // الرصيد من الفواتير: إجمالي - مدفوع (والمرتجعات مطبقة كزيادة في PAIDAMOUNT)
                    string query = @"
                        SELECT 
                            COALESCE(SUM(TOTALAMOUNT), 0) - COALESCE(SUM(PAIDAMOUNT), 0) AS Balance
                        FROM PURCHASEINVOICES
                        WHERE SUPPLIERID = @SupplierID
                          AND ISACTIVE = 1";

                    decimal balance = 0;
                    using (var cmd = new FbCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@SupplierID", supplierID);
                        object result = cmd.ExecuteScalar();
                        if (result != null && result != DBNull.Value)
                            balance = Convert.ToDecimal(result);
                    }

                    // خصم خصم المورد على المخزون (تعديل تكلفة الدفعات المرحّل)
                    string bcaQuery = @"
                        SELECT COALESCE(SUM(INVENTORYIMPACT), 0) FROM BATCHCOSTADJUSTMENTS
                        WHERE SUPPLIERID = @SupplierID AND STATUS = 'Posted'";
                    using (var cmd = new FbCommand(bcaQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@SupplierID", supplierID);
                        object r = cmd.ExecuteScalar();
                        decimal bcaDiscount = (r != null && r != DBNull.Value) ? Convert.ToDecimal(r) : 0;
                        balance -= Math.Abs(bcaDiscount);
                    }

                    // خصم خصم السوق (خصم على البضاعة في السوق)
                    var mdDAL = new MarketDiscountDAL();
                    decimal marketDiscount = mdDAL.GetTotalAmountBySupplier(supplierID, conn);
                    balance -= marketDiscount;

                    return balance;
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"خطأ في حساب رصيد المورد: {ex.Message}");
            }
        }
        
        /// <summary>
        /// خصم قيمة المرتجع من رصيد المورد الآجل
        /// يتم ذلك عن طريق توزيع قيمة المرتجع على الفواتير غير المسددة بالكامل
        /// </summary>
        public void DeductReturnFromSupplierBalance(int supplierID, decimal returnAmount, FbConnection conn, FbTransaction transaction)
        {
            try
            {
                decimal remainingReturn = returnAmount; // تعريف المتغير خارج using block
                
                // الحصول على الفواتير غير المسددة بالكامل مرتبة من الأقدم للأحدث
                string query = @"
                    SELECT 
                        PURCHASEID,
                        TOTALAMOUNT,
                        PAIDAMOUNT,
                        (TOTALAMOUNT - PAIDAMOUNT) AS RemainingAmount
                    FROM PURCHASEINVOICES
                    WHERE SUPPLIERID = @SupplierID
                      AND (TOTALAMOUNT - PAIDAMOUNT) > 0
                      AND ISACTIVE = 1
                    ORDER BY INVOICEDATE ASC";
                
                using (var cmd = new FbCommand(query, conn, transaction))
                {
                    cmd.Parameters.AddWithValue("@SupplierID", supplierID);
                    
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read() && remainingReturn > 0)
                        {
                            int purchaseID = Convert.ToInt32(reader["PURCHASEID"]);
                            decimal remainingAmount = Convert.ToDecimal(reader["RemainingAmount"]);
                            
                            // حساب المبلغ الذي سيتم خصمه من هذه الفاتورة
                            decimal amountToDeduct = Math.Min(remainingReturn, remainingAmount);
                            
                            // تحديث المبلغ المدفوع في الفاتورة
                            string updateQuery = @"
                                UPDATE PURCHASEINVOICES
                                SET PAIDAMOUNT = PAIDAMOUNT + @Amount
                                WHERE PURCHASEID = @PurchaseID";
                            
                            using (var updateCmd = new FbCommand(updateQuery, conn, transaction))
                            {
                                updateCmd.Parameters.AddWithValue("@Amount", amountToDeduct);
                                updateCmd.Parameters.AddWithValue("@PurchaseID", purchaseID);
                                updateCmd.ExecuteNonQuery();
                            }
                            
                            remainingReturn -= amountToDeduct;
                        }
                    }
                }
                
                // إذا تبقى مبلغ بعد خصم جميع الفواتير، يتم إنشاء رصيد دائن للمورد
                if (remainingReturn > 0)
                {
                    try
                    {
                        BalanceDAL balanceDAL = new BalanceDAL();
                        // سيتم تمرير الـ connection والـ transaction من الدالة المستدعية
                        // لذلك نحتاج لتعديل BalanceDAL لدعم ذلك
                    }
                    catch
                    {
                        // إذا فشل إنشاء الرصيد، نكمل العملية
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"خطأ في خصم قيمة المرتجع من رصيد المورد: {ex.Message}");
            }
        }
        
        /// <summary>
        /// الحصول على تفاصيل رصيد المورد (إجمالي - مدفوع - خصم = المبلغ الآجل).
        /// </summary>
        public string GetSupplierBalanceDetails(int supplierID)
        {
            try
            {
                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();

                    string query = @"
                        SELECT 
                            COALESCE(SUM(TOTALAMOUNT), 0) AS TotalInvoices,
                            COALESCE(SUM(PAIDAMOUNT), 0) AS TotalPaid
                        FROM PURCHASEINVOICES
                        WHERE SUPPLIERID = @SupplierID
                          AND ISACTIVE = 1";

                    decimal totalInvoices = 0, totalPaid = 0;
                    using (var cmd = new FbCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@SupplierID", supplierID);
                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                totalInvoices = Convert.ToDecimal(reader["TotalInvoices"]);
                                totalPaid = Convert.ToDecimal(reader["TotalPaid"]);
                            }
                        }
                    }

                    decimal beforeDiscount = totalInvoices - totalPaid;
                    decimal bcaDiscount = 0;
                    string bcaQuery = @"SELECT COALESCE(SUM(INVENTORYIMPACT), 0) FROM BATCHCOSTADJUSTMENTS WHERE SUPPLIERID = @SupplierID AND STATUS = 'Posted'";
                    using (var cmd = new FbCommand(bcaQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@SupplierID", supplierID);
                        var r = cmd.ExecuteScalar();
                        bcaDiscount = (r != null && r != DBNull.Value) ? Math.Abs(Convert.ToDecimal(r)) : 0;
                    }
                    decimal marketDiscount = new MarketDiscountDAL().GetTotalAmountBySupplier(supplierID, conn);
                    decimal totalDiscount = bcaDiscount + marketDiscount;
                    decimal balance = beforeDiscount - totalDiscount;

                    return $"إجمالي الفواتير: {totalInvoices:N0} | المدفوع: {totalPaid:N0} | الخصم: {totalDiscount:N0} | المبلغ الآجل: {balance:N0}";
                }
            }
            catch (Exception ex)
            {
                return $"خطأ: {ex.Message}";
            }
        }
    }
}
