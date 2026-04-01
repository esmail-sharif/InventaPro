using System;
using FirebirdSql.Data.FirebirdClient;
using InventaPro.DAL;

namespace InventaPro.Helpers
{
    public static class AccountingPeriodGuard
    {
        public static bool IsDateInOpenPeriod(FbConnection conn, FbTransaction tran, DateTime date)
        {
            try
            {
                string q = @"
                    SELECT COUNT(*) 
                    FROM ACCOUNTINGPERIODS 
                    WHERE STATUS = 'Open'
                      AND @D BETWEEN STARTDATE AND ENDDATE";
                using (var cmd = new FbCommand(q, conn, tran))
                {
                    cmd.Parameters.AddWithValue("@D", date.Date);
                    int c = Convert.ToInt32(cmd.ExecuteScalar());
                    return c > 0;
                }
            }
            catch
            {
                return true;
            }
        }

        public static void ValidateOrThrow(FbConnection conn, FbTransaction tran, DateTime date)
        {
            if (!IsDateInOpenPeriod(conn, tran, date))
                throw new InvalidOperationException("التاريخ المحدد خارج فترة محاسبية مفتوحة. الرجاء فتح الفترة أو اختيار تاريخ ضمن فترة مفتوحة.");
        }
    }
}
