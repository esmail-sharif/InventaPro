using System;
using System.Security.Cryptography;
using System.Text;
using InventaPro.Models;
using InventaPro.DAL;

namespace InventaPro.BLL
{
    public class UserBLL
    {
        private UserDAL userDAL = new UserDAL();
        private const int PBKDF2_ITERATIONS = 10000;
        private const int SALT_SIZE = 16;
        private const int HASH_SIZE = 32;

        public User AuthenticateUser(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username))
                throw new ArgumentException("Username is required");
            
            if (string.IsNullOrWhiteSpace(password))
                throw new ArgumentException("Password is required");
            
            User user = userDAL.AuthenticateUser(username);
            if (user == null)
                return null;
            
            if (!VerifyPassword(password, user.PasswordHash))
                return null;
            
            userDAL.UpdateLastLogin(user.UserID);
            user.PasswordHash = null; // لا نُرجع الـhash للأمان
            return user;
        }

        public bool CheckUserPermission(int userId, string permissionCode)
        {
            if (userId <= 0)
                return false;
            
            if (string.IsNullOrWhiteSpace(permissionCode))
                return false;
            
            return userDAL.CheckUserPermission(userId, permissionCode);
        }

        public bool HasAnyUser() => userDAL.HasAnyUser();

        public void CreateFirstAdmin(string fullName, string username, string password)
        {
            if (string.IsNullOrWhiteSpace(fullName)) throw new Exception("اسم المسؤول مطلوب");
            if (string.IsNullOrWhiteSpace(username)) throw new Exception("اسم المستخدم مطلوب");
            if (string.IsNullOrWhiteSpace(password)) throw new Exception("كلمة المرور مطلوبة");

            string hash = HashPassword(password);
            userDAL.CreateAdminUser(fullName, username, hash);
        }

        /// <summary>
        /// تشفير كلمة المرور باستخدام PBKDF2 مع ملح عشوائي (آمن للمستخدمين الجدد).
        /// الصيغة المخزنة: PBKDF2$iterations$base64salt$base64hash
        /// </summary>
        public string HashPassword(string password)
        {
            if (string.IsNullOrWhiteSpace(password))
                throw new ArgumentException("Password is required");
            
            byte[] salt = new byte[SALT_SIZE];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(salt);
            }
            
            byte[] hash = Pbkdf2(password, salt, PBKDF2_ITERATIONS, HASH_SIZE);
            return "PBKDF2$" + PBKDF2_ITERATIONS + "$" + 
                   Convert.ToBase64String(salt) + "$" + 
                   Convert.ToBase64String(hash);
        }

        /// <summary>
        /// التحقق من كلمة المرور: يدعم PBKDF2 الجديد و SHA256 القديم للتوافق.
        /// </summary>
        public bool VerifyPassword(string password, string storedHash)
        {
            if (string.IsNullOrEmpty(password) || string.IsNullOrEmpty(storedHash))
                return false;
            
            if (storedHash.StartsWith("PBKDF2$"))
            {
                string[] parts = storedHash.Split('$');
                if (parts.Length != 4) return false;
                int iterations = int.Parse(parts[1]);
                byte[] salt = Convert.FromBase64String(parts[2]);
                byte[] expectedHash = Convert.FromBase64String(parts[3]);
                byte[] actualHash = Pbkdf2(password, salt, iterations, expectedHash.Length);
                return SecureCompare(expectedHash, actualHash);
            }
            
            // توافق مع التشفير القديم SHA256
            string legacyHash = LegacyHashPassword(password);
            return string.Equals(legacyHash, storedHash, StringComparison.OrdinalIgnoreCase);
        }

        private byte[] Pbkdf2(string password, byte[] salt, int iterations, int outputBytes)
        {
            using (var pbkdf2 = new Rfc2898DeriveBytes(
                Encoding.UTF8.GetBytes(password), salt, iterations, HashAlgorithmName.SHA256))
            {
                return pbkdf2.GetBytes(outputBytes);
            }
        }

        private static bool SecureCompare(byte[] a, byte[] b)
        {
            if (a == null || b == null || a.Length != b.Length) return false;
            int diff = 0;
            for (int i = 0; i < a.Length; i++) diff |= a[i] ^ b[i];
            return diff == 0;
        }

        private string LegacyHashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder builder = new StringBuilder();
                foreach (byte b in bytes)
                    builder.Append(b.ToString("X2"));
                return builder.ToString();
            }
        }

        public bool ValidatePassword(string password)
        {
            if (string.IsNullOrWhiteSpace(password))
                return false;
            if (password.Length < 6)
                return false;
            return true;
        }
    }
}
