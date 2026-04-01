using System;
using System.Collections.Generic;
using FirebirdSql.Data.FirebirdClient;

namespace InventaPro.DAL
{
    public class PaymentTermsDAL
    {
        /// <summary>
        /// الحصول على جميع شروط الدفع
        /// </summary>
        public List<PaymentTermInfo> GetAllPaymentTerms()
        {
            List<PaymentTermInfo> terms = new List<PaymentTermInfo>();

            using (FbConnection conn = new FbConnection(FirebirdConnection.GetConnectionString()))
            {
                string query = "SELECT * FROM PaymentTerms ORDER BY DaysCount ASC";
                using (FbCommand cmd = new FbCommand(query, conn))
                {
                    conn.Open();
                    using (FbDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            terms.Add(new PaymentTermInfo
                            {
                                TermID = Convert.ToInt32(reader["TermID"]),
                                TermName = reader["TermName"].ToString(),
                                DaysCount = Convert.ToInt32(reader["DaysCount"]),
                                Description = reader["Description"]?.ToString()
                            });
                        }
                    }
                }
            }

            return terms;
        }

        /// <summary>
        /// حساب تاريخ الاستحقاق
        /// </summary>
        public DateTime CalculateDueDate(DateTime invoiceDate, int termID)
        {
            using (FbConnection conn = new FbConnection(FirebirdConnection.GetConnectionString()))
            {
                string query = "SELECT DaysCount FROM PaymentTerms WHERE TermID = @TermID";
                using (FbCommand cmd = new FbCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@TermID", termID);
                    conn.Open();
                    
                    object result = cmd.ExecuteScalar();
                    if (result == null || result == DBNull.Value)
                    {
                        throw new InvalidOperationException("شرط الدفع غير موجود");
                    }

                    int daysCount = Convert.ToInt32(result);
                    return invoiceDate.AddDays(daysCount);
                }
            }
        }
    }

    /// <summary>
    /// معلومات شرط الدفع
    /// </summary>
    public class PaymentTermInfo
    {
        public int TermID { get; set; }
        public string TermName { get; set; }
        public int DaysCount { get; set; }
        public string Description { get; set; }
    }
}
