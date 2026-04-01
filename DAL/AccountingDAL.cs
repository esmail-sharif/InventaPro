using System;
using System.Collections.Generic;
using FirebirdSql.Data.FirebirdClient;
using InventaPro.Helpers;

namespace InventaPro.DAL
{
    public class AccountingDAL : IAccountingDAL
    {
        /// <summary>
        /// إنشاء قيد محاسبي جديد. لا يُسمح بتعديل أو حذف القيود المرحّلة؛ للتعديل: قيد عكسي + قيد جديد.
        /// </summary>
        /// <param name="transactionDate">تاريخ المعاملة (للقيد وقفل الفترات). إن كان null يُستخدم التاريخ الحالي.</param>
        /// <param name="externalConn">اتصال خارجي (للوحدة الواحدة). إن وُجد مع externalTran لا يتم الـ Commit هنا.</param>
        /// <param name="externalTran">معاملة خارجية. إن وُجدت مع externalConn لا يتم الـ Commit هنا.</param>
        public int CreateAccountingTransaction(string transactionType, string referenceType, int referenceID,
            List<JournalEntryData> entries, string description = null, DateTime? transactionDate = null,
            FbConnection externalConn = null, FbTransaction externalTran = null)
        {
            bool useExternal = externalConn != null && externalTran != null;
            FbConnection conn = useExternal ? externalConn : new FbConnection(FirebirdConnection.GetConnectionString());
            FbTransaction transaction = null;
            try
            {
                if (!useExternal)
                {
                    conn.Open();
                    transaction = conn.BeginTransaction();
                }
                else
                    transaction = externalTran;

                decimal totalDebit = 0, totalCredit = 0;
                foreach (var entry in entries)
                {
                    totalDebit += entry.DebitAmount;
                    totalCredit += entry.CreditAmount;
                }
                if (Math.Abs(totalDebit - totalCredit) > 0.01m)
                    throw new InvalidOperationException($"القيد غير متوازن: المدين = {totalDebit:N2}, الدائن = {totalCredit:N2}");

                string transactionNumber = GenerateTransactionNumber();
                DateTime txDate = transactionDate ?? DateTime.Now;

                // التحقق من الفترة المحاسبية المفتوحة
                AccountingPeriodGuard.ValidateOrThrow(conn, transaction, txDate);

                string insertTransactionQuery = @"
                    INSERT INTO ACCOUNTINGTRANSACTIONS 
                    (TRANSACTIONNUMBER, TRANSACTIONDATE, TRANSACTIONTYPE, REFERENCETYPE, REFERENCEID, DESCRIPTION, STATUS)
                    VALUES (@TransactionNumber, @TransactionDate, @TransactionType, @ReferenceType, @ReferenceID, @Description, 'Draft')
                    RETURNING TRANSACTIONID";

                int transactionID;
                using (FbCommand cmd = new FbCommand(insertTransactionQuery, conn, transaction))
                {
                    cmd.Parameters.AddWithValue("@TransactionNumber", transactionNumber);
                    cmd.Parameters.AddWithValue("@TransactionDate", txDate);
                    cmd.Parameters.AddWithValue("@TransactionType", transactionType);
                    cmd.Parameters.AddWithValue("@ReferenceType", referenceType);
                    cmd.Parameters.AddWithValue("@ReferenceID", referenceID);
                    cmd.Parameters.AddWithValue("@Description", (object)description ?? DBNull.Value);
                    transactionID = Convert.ToInt32(cmd.ExecuteScalar());
                }

                string insertEntryQuery = @"
                    INSERT INTO JOURNALENTRIES 
                    (TRANSACTIONID, ACCOUNTID, DEBITAMOUNT, CREDITAMOUNT, DESCRIPTION)
                    VALUES (@TransactionID, @AccountID, @DebitAmount, @CreditAmount, @Description)";

                foreach (var entry in entries)
                {
                    using (FbCommand cmd = new FbCommand(insertEntryQuery, conn, transaction))
                    {
                        cmd.Parameters.AddWithValue("@TransactionID", transactionID);
                        cmd.Parameters.AddWithValue("@AccountID", entry.AccountID);
                        cmd.Parameters.AddWithValue("@DebitAmount", entry.DebitAmount);
                        cmd.Parameters.AddWithValue("@CreditAmount", entry.CreditAmount);
                        cmd.Parameters.AddWithValue("@Description", (object)entry.Description ?? DBNull.Value);
                        cmd.ExecuteNonQuery();
                    }
                }

                using (FbCommand postCmd = new FbCommand(
                    "UPDATE ACCOUNTINGTRANSACTIONS SET STATUS = 'Posted', POSTEDAT = CURRENT_TIMESTAMP WHERE TRANSACTIONID = @Id",
                    conn, transaction))
                {
                    postCmd.Parameters.AddWithValue("@Id", transactionID);
                    postCmd.ExecuteNonQuery();
                }

                if (!useExternal)
                {
                    transaction.Commit();
                    conn.Dispose();
                }
                return transactionID;
            }
            catch
            {
                if (!useExternal && transaction != null)
                    transaction.Rollback();
                if (!useExternal && conn != null)
                    conn.Dispose();
                throw;
            }
        }

        /// <summary>
        /// الحصول على رصيد حساب
        /// </summary>
        public decimal GetAccountBalance(int accountID)
        {
            using (FbConnection conn = new FbConnection(FirebirdConnection.GetConnectionString()))
            {
                string query = @"
                    SELECT COALESCE(SUM(je.DEBITAMOUNT - je.CREDITAMOUNT), 0)
                    FROM JOURNALENTRIES je
                    JOIN ACCOUNTINGTRANSACTIONS t ON t.TRANSACTIONID = je.TRANSACTIONID
                    WHERE je.ACCOUNTID = @AccountID AND t.STATUS IN ('Posted','مكتمل')";
                using (FbCommand cmd = new FbCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@AccountID", accountID);
                    conn.Open();
                    object result = cmd.ExecuteScalar();
                    return result != null && result != DBNull.Value ? Convert.ToDecimal(result) : 0;
                }
            }
        }

        /// <summary>
        /// الحصول على معرف الحساب من الكود
        /// </summary>
        public int GetAccountIDByCode(string accountCode)
        {
            using (FbConnection conn = new FbConnection(FirebirdConnection.GetConnectionString()))
            {
                string query = "SELECT ACCOUNTID FROM CHARTOFACCOUNTS WHERE ACCOUNTCODE = @AccountCode AND COALESCE(ISACTIVE, 1) = 1";
                using (FbCommand cmd = new FbCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@AccountCode", accountCode);
                    conn.Open();
                    object result = cmd.ExecuteScalar();
                    if (result == null || result == DBNull.Value)
                    {
                        throw new InvalidOperationException($"الحساب {accountCode} غير موجود");
                    }
                    return Convert.ToInt32(result);
                }
            }
        }

        /// <summary>
        /// الحصول على معرف الحساب من الكود إن وُجد (بدون رفع استثناء).
        /// </summary>
        public int? TryGetAccountIDByCode(string accountCode)
        {
            using (FbConnection conn = new FbConnection(FirebirdConnection.GetConnectionString()))
            {
                string query = "SELECT ACCOUNTID FROM CHARTOFACCOUNTS WHERE ACCOUNTCODE = @AccountCode AND COALESCE(ISACTIVE, 1) = 1";
                using (FbCommand cmd = new FbCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@AccountCode", accountCode);
                    conn.Open();
                    object result = cmd.ExecuteScalar();
                    return (result != null && result != DBNull.Value) ? (int?)Convert.ToInt32(result) : null;
                }
            }
        }

        /// <summary>
        /// توليد رقم قيد فريد
        /// </summary>
        private string GenerateTransactionNumber()
        {
            return $"JE-{DateTime.Now:yyyyMMdd}-{DateTime.Now:HHmmssfff}";
        }

        /// <summary>
        /// إلغاء قيد محاسبي (Soft Delete). يُسمح فقط بتغيير الحالة إلى Void للقيود المرحّلة.
        /// لا يُسمح بحذف (DELETE) أو تعديل مبالغ القيود المرحّلة للحفاظ على أثر المراجعة.
        /// </summary>
        public bool VoidTransaction(int transactionID)
        {
            using (FbConnection conn = new FbConnection(FirebirdConnection.GetConnectionString()))
            {
                conn.Open();
                string checkQuery = "SELECT STATUS FROM ACCOUNTINGTRANSACTIONS WHERE TRANSACTIONID = @TransactionID";
                using (FbCommand checkCmd = new FbCommand(checkQuery, conn))
                {
                    checkCmd.Parameters.AddWithValue("@TransactionID", transactionID);
                    object status = checkCmd.ExecuteScalar();
                    if (status == null || status == DBNull.Value)
                        return false;
                    string s = status.ToString();
                    if (s != "Posted" && s != "مكتمل")
                        return false; // لا إلغاء إلا للقيود المرحّلة
                }
                string query = "UPDATE ACCOUNTINGTRANSACTIONS SET STATUS = 'Cancelled' WHERE TRANSACTIONID = @TransactionID";
                using (FbCommand cmd = new FbCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@TransactionID", transactionID);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        /// <summary>الحصول على معرف قيد محاسبي من نوع المستند ورقمه (لربط الإلغاء بالقيد). يُرجع القيد المرحّل فقط.</summary>
        public int? GetTransactionIdByReference(string referenceType, int referenceID)
        {
            using (FbConnection conn = new FbConnection(FirebirdConnection.GetConnectionString()))
            {
                conn.Open();
                string query = "SELECT TRANSACTIONID FROM ACCOUNTINGTRANSACTIONS WHERE REFERENCETYPE = @RefType AND REFERENCEID = @RefId AND STATUS IN ('Posted', 'مكتمل') ORDER BY TRANSACTIONID DESC";
                using (FbCommand cmd = new FbCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@RefType", referenceType);
                    cmd.Parameters.AddWithValue("@RefId", referenceID);
                    object o = cmd.ExecuteScalar();
                    return (o != null && o != DBNull.Value) ? (int?)Convert.ToInt32(o) : null;
                }
            }
        }

        /// <summary>هل وُجد قيد (مرحّل أو ملغى) لنفس المستند؟ لاستخدامه في منع الترحيل المزدوج.</summary>
        public bool HasTransactionByReference(string referenceType, int referenceID)
        {
            using (FbConnection conn = new FbConnection(FirebirdConnection.GetConnectionString()))
            {
                conn.Open();
                string query = "SELECT 1 FROM ACCOUNTINGTRANSACTIONS WHERE REFERENCETYPE = @RefType AND REFERENCEID = @RefId";
                using (FbCommand cmd = new FbCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@RefType", referenceType);
                    cmd.Parameters.AddWithValue("@RefId", referenceID);
                    object o = cmd.ExecuteScalar();
                    return o != null;
                }
            }
        }

        /// <summary>تاريخ المعاملة للتحقق من قفل الفترة عند الإلغاء.</summary>
        public DateTime? GetTransactionDate(int transactionID)
        {
            using (FbConnection conn = new FbConnection(FirebirdConnection.GetConnectionString()))
            {
                conn.Open();
                using (var cmd = new FbCommand("SELECT TRANSACTIONDATE FROM ACCOUNTINGTRANSACTIONS WHERE TRANSACTIONID = @Id", conn))
                {
                    cmd.Parameters.AddWithValue("@Id", transactionID);
                    object o = cmd.ExecuteScalar();
                    return (o != null && o != DBNull.Value) ? (DateTime?)Convert.ToDateTime(o) : null;
                }
            }
        }

        /// <summary>جلب بنود قيد يومية لمعاملة معينة (لإنشاء القيد العكسي).</summary>
        public List<JournalEntryData> GetJournalEntriesByTransactionId(int transactionID)
        {
            var list = new List<JournalEntryData>();
            using (FbConnection conn = new FbConnection(FirebirdConnection.GetConnectionString()))
            {
                conn.Open();
                string query = "SELECT ACCOUNTID, DEBITAMOUNT, CREDITAMOUNT, DESCRIPTION FROM JOURNALENTRIES WHERE TRANSACTIONID = @TransactionID ORDER BY ENTRYID";
                using (FbCommand cmd = new FbCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@TransactionID", transactionID);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new JournalEntryData
                            {
                                AccountID = Convert.ToInt32(reader["ACCOUNTID"]),
                                DebitAmount = Convert.ToDecimal(reader["DEBITAMOUNT"]),
                                CreditAmount = Convert.ToDecimal(reader["CREDITAMOUNT"]),
                                Description = reader["DESCRIPTION"]?.ToString()
                            });
                        }
                    }
                }
            }
            return list;
        }

        /// <summary>الحصول على بيانات معاملة للوصف والربط.</summary>
        public bool GetTransactionInfo(int transactionID, out string transactionType, out string referenceType, out int referenceID, out string description)
        {
            transactionType = null;
            referenceType = null;
            referenceID = 0;
            description = null;
            using (FbConnection conn = new FbConnection(FirebirdConnection.GetConnectionString()))
            {
                conn.Open();
                string query = "SELECT TRANSACTIONTYPE, REFERENCETYPE, REFERENCEID, DESCRIPTION FROM ACCOUNTINGTRANSACTIONS WHERE TRANSACTIONID = @Id";
                using (FbCommand cmd = new FbCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", transactionID);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (!reader.Read()) return false;
                        transactionType = reader["TRANSACTIONTYPE"]?.ToString();
                        referenceType = reader["REFERENCETYPE"]?.ToString();
                        referenceID = reader["REFERENCEID"] != null && reader["REFERENCEID"] != DBNull.Value ? Convert.ToInt32(reader["REFERENCEID"]) : 0;
                        description = reader["DESCRIPTION"]?.ToString();
                        return true;
                    }
                }
            }
        }

        /// <summary>
        /// التحقق من وجود قيد عكسي مسبقاً لهذه المعاملة (لتجنب التكرار).
        /// </summary>
        public bool HasReversingTransaction(int originalTransactionID)
        {
            using (FbConnection conn = new FbConnection(FirebirdConnection.GetConnectionString()))
            {
                conn.Open();
                string query = "SELECT 1 FROM ACCOUNTINGTRANSACTIONS WHERE REFERENCETYPE = 'ReversedTransaction' AND REFERENCEID = @OriginalID AND STATUS IN ('Posted', 'مكتمل')";
                using (FbCommand cmd = new FbCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@OriginalID", originalTransactionID);
                    object o = cmd.ExecuteScalar();
                    return o != null;
                }
            }
        }

        /// <summary>
        /// إنشاء قيد عكسي لمعاملة مرحّلة: نفس الحسابات مع قلب المدين والدائن.
        /// ترتيب البنود: مدينون أولاً ثم دائنون. يُخزّن الربط بالأصل: REFERENCETYPE = 'ReversedTransaction', REFERENCEID = معرف القيد الأصلي.
        /// </summary>
        public int CreateReversingTransaction(int originalTransactionID, DateTime? reversalDate = null)
        {
            if (HasReversingTransaction(originalTransactionID))
                throw new InvalidOperationException("يوجد بالفعل قيد عكسي لهذه المعاملة.");

            using (FbConnection conn = new FbConnection(FirebirdConnection.GetConnectionString()))
            {
                conn.Open();
                string statusQuery = "SELECT STATUS FROM ACCOUNTINGTRANSACTIONS WHERE TRANSACTIONID = @Id";
                using (FbCommand statusCmd = new FbCommand(statusQuery, conn))
                {
                    statusCmd.Parameters.AddWithValue("@Id", originalTransactionID);
                    object statusObj = statusCmd.ExecuteScalar();
                    if (statusObj == null || statusObj == DBNull.Value)
                        throw new InvalidOperationException("المعاملة غير موجودة.");
                    string status = statusObj.ToString();
                    if (status != "Posted" && status != "مكتمل")
                        throw new InvalidOperationException("لا يمكن عكس قيد غير مرحّل (الحالة: " + status + ").");
                }
            }

            if (!GetTransactionInfo(originalTransactionID, out string transactionType, out string referenceType, out int referenceID, out string description))
                throw new InvalidOperationException("المعاملة غير موجودة.");

            var entries = GetJournalEntriesByTransactionId(originalTransactionID);
            if (entries == null || entries.Count == 0)
                throw new InvalidOperationException("لا توجد بنود للقيد.");

            // بناء القيد العكسي بترتيب قياسي: كل المدينين أولاً ثم كل الدائنين
            var reversedEntries = new List<JournalEntryData>();
            foreach (var e in entries)
            {
                decimal newDebit = e.CreditAmount;
                decimal newCredit = e.DebitAmount;
                if (newDebit == 0 && newCredit == 0) continue;
                reversedEntries.Add(new JournalEntryData
                {
                    AccountID = e.AccountID,
                    DebitAmount = newDebit,
                    CreditAmount = newCredit,
                    Description = $"قيد عكسي - {e.Description ?? ""}"
                });
            }
            reversedEntries.Sort((a, b) =>
            {
                int aIsDebit = a.DebitAmount > 0 ? 0 : 1;
                int bIsDebit = b.DebitAmount > 0 ? 0 : 1;
                return aIsDebit.CompareTo(bIsDebit);
            });

            string reverseType = transactionType + "Reverse";
            string reverseDesc = $"قيد عكسي لـ: {description ?? reverseType}";
            DateTime txDate = reversalDate ?? DateTime.Now;

            return CreateAccountingTransaction(
                reverseType,
                "ReversedTransaction",
                originalTransactionID,
                reversedEntries,
                reverseDesc,
                txDate);
        }
    }

    /// <summary>
    /// بيانات قيد يومية
    /// </summary>
    public class JournalEntryData
    {
        public int AccountID { get; set; }
        public decimal DebitAmount { get; set; }
        public decimal CreditAmount { get; set; }
        public string Description { get; set; }
    }
}
