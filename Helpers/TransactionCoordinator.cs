using System;
using FirebirdSql.Data.FirebirdClient;
using InventaPro.DAL;

namespace InventaPro.Helpers
{
    /// <summary>
    /// منسق المعاملات: تنفيذ عملية كوحدة واحدة (Atomic).
    /// عند النجاح يتم Commit؛ عند أي استثناء يتم Rollback كامل.
    /// العملية تستلم الـ Connection والـ Transaction لتمريرهما لأي DAL (مثل AccountingDAL.CreateAccountingTransaction مع externalConn/externalTran).
    /// </summary>
    public static class TransactionCoordinator
    {
        /// <summary>
        /// تنفيذ العملية داخل معاملة واحدة. عند النجاح Commit؛ عند استثناء Rollback ثم إعادة رمي الاستثناء.
        /// </summary>
        /// <param name="action">العملية المراد تنفيذها؛ تستلم (FbConnection conn, FbTransaction transaction) لاستخدامهما في استدعاءات DAL.</param>
        public static void Execute(Action<FbConnection, FbTransaction> action, System.Data.IsolationLevel? isolationLevel = null)
        {
            if (action == null)
                throw new ArgumentNullException(nameof(action));

            FbConnection conn = null;
            FbTransaction transaction = null;
            try
            {
                conn = new FbConnection(FirebirdConnection.GetConnectionString());
                conn.Open();
                transaction = isolationLevel.HasValue ? conn.BeginTransaction(isolationLevel.Value) : conn.BeginTransaction();
                action(conn, transaction);
                transaction.Commit();
            }
            catch
            {
                try
                {
                    transaction?.Rollback();
                }
                catch
                {
                }
                throw;
            }
            finally
            {
                transaction?.Dispose();
                conn?.Dispose();
            }
        }
    }
}
