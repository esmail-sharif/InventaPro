using System;
using System.Threading;
using FirebirdSql.Data.FirebirdClient;

namespace InventaPro.Helpers
{
    public static class DbRetryHelper
    {
        public static void ExecuteWithRetry(Action action, int maxRetries = 3, int delayMs = 200)
        {
            int attempt = 0;
            while (true)
            {
                try
                {
                    action();
                    return;
                }
                catch (FbException ex)
                {
                    var msg = ex.Message == null ? "" : ex.Message.ToLowerInvariant();
                    if (attempt < maxRetries - 1 && (msg.Contains("deadlock") || msg.Contains("lock conflict")))
                    {
                        Thread.Sleep(delayMs);
                        attempt++;
                        continue;
                    }
                    throw;
                }
                catch
                {
                    throw;
                }
            }
        }
    }
}
