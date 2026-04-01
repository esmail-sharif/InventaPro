using System;
using FirebirdSql.Data.FirebirdClient;
using InventaPro.Models;

namespace InventaPro.DAL
{
    public class UserDAL
    {
        /// <summary>
        /// جلب بيانات المستخدم (بما في ذلك PasswordHash) حسب اسم المستخدم فقط.
        /// التحقق من كلمة المرور يتم في طبقة الـBLL.
        /// </summary>
        public User AuthenticateUser(string username)
        {
            string query = @"
                SELECT USERID, USERNAME, PASSWORDHASH, FULLNAME, EMAIL, PHONE, ISACTIVE
                FROM USERS
                WHERE USERNAME = @Username 
                  AND ISACTIVE = 1";
            
            using (FbConnection conn = new FbConnection(FirebirdConnection.GetConnectionString()))
            using (FbCommand cmd = new FbCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@Username", username);
                
                conn.Open();
                using (FbDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        User user = new User
                        {
                            UserID = Convert.ToInt32(reader["USERID"]),
                            Username = reader["USERNAME"].ToString(),
                            PasswordHash = reader["PASSWORDHASH"].ToString(),
                            FullName = reader["FULLNAME"] != DBNull.Value ? reader["FULLNAME"].ToString() : "",
                            Email = reader["EMAIL"] != DBNull.Value ? reader["EMAIL"].ToString() : "",
                            Phone = reader["PHONE"] != DBNull.Value ? reader["PHONE"].ToString() : "",
                            IsActive = Convert.ToInt32(reader["ISACTIVE"]) == 1
                        };
                        
                        return user;
                    }
                }
            }
            return null;
        }

        public bool CheckUserPermission(int userId, string permissionCode)
        {
            // أولاً: التحقق من أن المستخدم هو admin أو لديه دور Admin
            string adminCheckQuery = @"
                SELECT COUNT(*) 
                FROM USERS u
                INNER JOIN USERROLES ur ON u.USERID = ur.USERID
                INNER JOIN ROLES r ON ur.ROLEID = r.ROLEID
                WHERE u.USERID = @UserID 
                  AND (u.USERNAME = 'admin' OR r.ROLENAME = 'Admin')
                  AND u.ISACTIVE = 1";
            
            using (FbConnection conn = new FbConnection(FirebirdConnection.GetConnectionString()))
            {
                conn.Open();
                
                // إذا كان المستخدم admin، أعطه صلاحيات كاملة
                using (FbCommand adminCmd = new FbCommand(adminCheckQuery, conn))
                {
                    adminCmd.Parameters.AddWithValue("@UserID", userId);
                    object adminResult = adminCmd.ExecuteScalar();
                    if (adminResult != null && Convert.ToInt32(adminResult) > 0)
                    {
                        return true; // admin لديه صلاحيات كاملة
                    }
                }
                
                // للمستخدمين الآخرين، تحقق من الصلاحيات
                string query = @"
                    SELECT COUNT(*) AS HasPermission
                    FROM USERROLES ur
                    INNER JOIN ROLEPERMISSIONS rp ON ur.ROLEID = rp.ROLEID
                    INNER JOIN PERMISSIONS p ON rp.PERMISSIONID = p.PERMISSIONID
                    WHERE ur.USERID = @UserID 
                      AND p.PERMISSIONCODE = @PermissionCode
                      AND p.ISACTIVE = 1";
                
                using (FbCommand cmd = new FbCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@UserID", userId);
                    cmd.Parameters.AddWithValue("@PermissionCode", permissionCode);
                    
                    object result = cmd.ExecuteScalar();
                    return result != null && Convert.ToInt32(result) > 0;
                }
            }
        }

        public void UpdateLastLogin(int userId)
        {
            string query = "UPDATE USERS SET LASTLOGIN = CURRENT_TIMESTAMP WHERE USERID = @UserID";
            
            using (FbConnection conn = new FbConnection(FirebirdConnection.GetConnectionString()))
            using (FbCommand cmd = new FbCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@UserID", userId);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public bool HasAnyUser()
        {
            string query = "SELECT COUNT(*) FROM USERS";
            using (FbConnection conn = new FbConnection(FirebirdConnection.GetConnectionString()))
            using (FbCommand cmd = new FbCommand(query, conn))
            {
                conn.Open();
                object res = cmd.ExecuteScalar();
                return res != null && Convert.ToInt32(res) > 0;
            }
        }

        public int CreateAdminUser(string fullName, string username, string passwordHash)
        {
            using (FbConnection conn = new FbConnection(FirebirdConnection.GetConnectionString()))
            {
                conn.Open();
                using (FbTransaction tx = conn.BeginTransaction())
                {
                    try
                    {
                        // 1. إنشاء المستخدم
                        int userId;
                        string insertUser = @"
                            INSERT INTO USERS (FULLNAME, USERNAME, PASSWORDHASH, ISACTIVE, CREATEDAT)
                            VALUES (@FullName, @Username, @PasswordHash, 1, CURRENT_TIMESTAMP)
                            RETURNING USERID";
                        using (FbCommand cmd = new FbCommand(insertUser, conn, tx))
                        {
                            cmd.Parameters.AddWithValue("@FullName", fullName);
                            cmd.Parameters.AddWithValue("@Username", username);
                            cmd.Parameters.AddWithValue("@PasswordHash", passwordHash);
                            userId = Convert.ToInt32(cmd.ExecuteScalar());
                        }

                        // 2. جلب ROLEID لدور Admin (أو إنشاؤه إن لم يكن موجوداً)
                        int roleId;
                        string getRoleId = "SELECT FIRST 1 ROLEID FROM ROLES WHERE ROLENAME = 'Admin'";
                        using (FbCommand cmd = new FbCommand(getRoleId, conn, tx))
                        {
                            object result = cmd.ExecuteScalar();
                            if (result == null || result == DBNull.Value)
                            {
                                // إنشاء دور Admin إن لم يكن موجوداً
                                string insertRole = @"
                                    INSERT INTO ROLES (ROLENAME, DESCRIPTION, ISACTIVE, CREATEDAT)
                                    VALUES ('Admin', 'مدير النظام - صلاحيات كاملة', 1, CURRENT_TIMESTAMP)
                                    RETURNING ROLEID";
                                using (FbCommand roleCmd = new FbCommand(insertRole, conn, tx))
                                    roleId = Convert.ToInt32(roleCmd.ExecuteScalar());
                            }
                            else
                            {
                                roleId = Convert.ToInt32(result);
                            }
                        }

                        // 3. ربط المستخدم بدور Admin
                        string assignRole = @"
                            INSERT INTO USERROLES (USERID, ROLEID, ASSIGNEDAT)
                            VALUES (@UserId, @RoleId, CURRENT_TIMESTAMP)";
                        using (FbCommand cmd = new FbCommand(assignRole, conn, tx))
                        {
                            cmd.Parameters.AddWithValue("@UserId", userId);
                            cmd.Parameters.AddWithValue("@RoleId", roleId);
                            cmd.ExecuteNonQuery();
                        }

                        tx.Commit();
                        return userId;
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }
    }
}
