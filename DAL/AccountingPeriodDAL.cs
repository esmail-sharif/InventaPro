using System;
using System.Collections.Generic;
using FirebirdSql.Data.FirebirdClient;
using InventaPro.Models;

namespace InventaPro.DAL
{
    /// <summary>وصول بيانات الفترات المحاسبية</summary>
    public class AccountingPeriodDAL
    {
        /// <summary>الحصول على الفترة التي يقع فيها التاريخ المحدد</summary>
        public AccountingPeriod GetPeriodByDate(DateTime date)
        {
            var d = date.Date;
            using (var conn = new FbConnection(FirebirdConnection.GetConnectionString()))
            {
                conn.Open();
                string query = @"
                    SELECT PERIODID, PERIODNAME, STARTDATE, ENDDATE, STATUS,
                           COALESCE(ALLOWADMINOVERRIDE, 0) AS ALLOWADMINOVERRIDE,
                           CREATEDAT, CREATEDBY, CLOSEDAT, CLOSEDBY
                    FROM ACCOUNTINGPERIODS
                    WHERE CAST(@Date AS DATE) >= STARTDATE AND CAST(@Date AS DATE) <= ENDDATE
                    ORDER BY STARTDATE DESC";
                using (var cmd = new FbCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Date", d);
                    using (var r = cmd.ExecuteReader())
                    {
                        if (r.Read())
                            return Map(r);
                    }
                }
            }
            return null;
        }

        /// <summary>الحصول على الفترة بالمعرف</summary>
        public AccountingPeriod GetById(int periodId)
        {
            using (var conn = new FbConnection(FirebirdConnection.GetConnectionString()))
            {
                conn.Open();
                string query = "SELECT PERIODID, PERIODNAME, STARTDATE, ENDDATE, STATUS, COALESCE(ALLOWADMINOVERRIDE, 0), CREATEDAT, CREATEDBY, CLOSEDAT, CLOSEDBY FROM ACCOUNTINGPERIODS WHERE PERIODID = @Id";
                using (var cmd = new FbCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", periodId);
                    using (var r = cmd.ExecuteReader())
                    {
                        if (r.Read())
                            return Map(r);
                    }
                }
            }
            return null;
        }

        /// <summary>قائمة جميع الفترات مرتبة من الأحدث</summary>
        public List<AccountingPeriod> GetAll()
        {
            var list = new List<AccountingPeriod>();
            using (var conn = new FbConnection(FirebirdConnection.GetConnectionString()))
            {
                conn.Open();
                string query = "SELECT PERIODID, PERIODNAME, STARTDATE, ENDDATE, STATUS, COALESCE(ALLOWADMINOVERRIDE, 0), CREATEDAT, CREATEDBY, CLOSEDAT, CLOSEDBY FROM ACCOUNTINGPERIODS ORDER BY STARTDATE DESC";
                using (var cmd = new FbCommand(query, conn))
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                        list.Add(Map(r));
                }
            }
            return list;
        }

        /// <summary>إنشاء فترة جديدة</summary>
        public int Create(string periodName, DateTime startDate, DateTime endDate)
        {
            using (var conn = new FbConnection(FirebirdConnection.GetConnectionString()))
            {
                conn.Open();
                string query = @"
                    INSERT INTO ACCOUNTINGPERIODS (PERIODNAME, STARTDATE, ENDDATE, STATUS, ALLOWADMINOVERRIDE)
                    VALUES (@PeriodName, @StartDate, @EndDate, 'Open', 0)
                    RETURNING PERIODID";
                using (var cmd = new FbCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@PeriodName", (object)periodName ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@StartDate", startDate.Date);
                    cmd.Parameters.AddWithValue("@EndDate", endDate.Date);
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        /// <summary>إغلاق فترة</summary>
        public bool Close(int periodId, int closedBy)
        {
            using (var conn = new FbConnection(FirebirdConnection.GetConnectionString()))
            {
                conn.Open();
                string query = "UPDATE ACCOUNTINGPERIODS SET STATUS = 'Closed', CLOSEDAT = CURRENT_TIMESTAMP, CLOSEDBY = @ClosedBy WHERE PERIODID = @PeriodID AND STATUS = 'Open'";
                using (var cmd = new FbCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@PeriodID", periodId);
                    cmd.Parameters.AddWithValue("@ClosedBy", closedBy);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        /// <summary>إعادة فتح فترة (يُفترض أن يكون المستخدم مديراً أو لديه صلاحية)</summary>
        public bool Reopen(int periodId)
        {
            using (var conn = new FbConnection(FirebirdConnection.GetConnectionString()))
            {
                conn.Open();
                string query = "UPDATE ACCOUNTINGPERIODS SET STATUS = 'Open', CLOSEDAT = NULL, CLOSEDBY = NULL WHERE PERIODID = @PeriodID AND STATUS = 'Closed'";
                using (var cmd = new FbCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@PeriodID", periodId);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        /// <summary>أرشفة فترة (قفل دائم)</summary>
        public bool Archive(int periodId)
        {
            using (var conn = new FbConnection(FirebirdConnection.GetConnectionString()))
            {
                conn.Open();
                string query = "UPDATE ACCOUNTINGPERIODS SET STATUS = 'Archived' WHERE PERIODID = @PeriodID AND (STATUS = 'Open' OR STATUS = 'Closed')";
                using (var cmd = new FbCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@PeriodID", periodId);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        private static AccountingPeriod Map(FbDataReader r)
        {
            return new AccountingPeriod
            {
                PeriodID = r.GetInt32(0),
                PeriodName = r.IsDBNull(1) ? null : r.GetString(1),
                StartDate = r.GetDateTime(2).Date,
                EndDate = r.GetDateTime(3).Date,
                Status = r.IsDBNull(4) ? "Open" : r.GetString(4),
                AllowAdminOverride = r.GetInt32(5) != 0,
                CreatedAt = r.IsDBNull(6) ? (DateTime?)null : r.GetDateTime(6),
                CreatedBy = r.IsDBNull(7) ? (int?)null : r.GetInt32(7),
                ClosedAt = r.IsDBNull(8) ? (DateTime?)null : r.GetDateTime(8),
                ClosedBy = r.IsDBNull(9) ? (int?)null : r.GetInt32(9)
            };
        }
    }
}
