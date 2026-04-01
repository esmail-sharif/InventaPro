using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace InventaPro.Helpers
{
    /// <summary>
    /// نظام الترخيص: License = SHA256(MachineID + SecretKey) مقطوع وبصيغة INV-XXXX-XXXX-XXXX-XXXX
    /// </summary>
    public static class LicenseManager
    {
        private const string SecretKey = "InventaPro@780036970";
        private const int TrialDays = 10;

        public enum LicenseStatus { Valid, Invalid, NotFound, Expired, Trial }

        /// <summary>توليد كود الترخيص لجهاز معين (للمطوّر).</summary>
        public static string GenerateLicense(string machineId)
        {
            string raw  = $"{machineId}|{SecretKey}";
            string hash = Sha256Short(raw);
            // صيغة: INV-XXXX-XXXX-XXXX-XXXX
            return $"INV-{hash.Substring(0,4)}-{hash.Substring(4,4)}-{hash.Substring(8,4)}-{hash.Substring(12,4)}";
        }

        /// <summary>التحقق من صحة الترخيص المحفوظ في license.dat.</summary>
        public static LicenseStatus Validate()
        {
            string licFile = AppPaths.LicenseFile;
            
            // إذا وجد ملف الترخيص، نتحقق منه أولاً
            if (File.Exists(licFile))
            {
                try
                {
                    string stored  = File.ReadAllText(licFile).Trim();
                    string machineId = MachineIdHelper.GetMachineId();
                    string expected  = GenerateLicense(machineId);
                    if (string.Equals(stored, expected, StringComparison.OrdinalIgnoreCase))
                        return LicenseStatus.Valid;
                }
                catch { }
            }

            // إذا لم يوجد ترخيص، نتحقق من الفترة التجريبية
            if (IsTrialActive())
            {
                int remaining = GetRemainingTrialDays();
                return remaining >= 0 ? LicenseStatus.Trial : LicenseStatus.Expired;
            }

            return LicenseStatus.NotFound;
        }

        /// <summary>بدء الفترة التجريبية لمدة 10 أيام.</summary>
        public static void StartTrial()
        {
            string trialFile = Path.Combine(AppPaths.DataFolder, "trial.dat");
            if (File.Exists(trialFile)) return;

            string startDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            string encrypted = Encrypt(startDate);
            File.WriteAllText(trialFile, encrypted);
        }

        public static bool IsTrialActive()
        {
            string trialFile = Path.Combine(AppPaths.DataFolder, "trial.dat");
            return File.Exists(trialFile);
        }

        public static int GetRemainingTrialDays()
        {
            string trialFile = Path.Combine(AppPaths.DataFolder, "trial.dat");
            if (!File.Exists(trialFile)) return -1;

            try
            {
                string encrypted = File.ReadAllText(trialFile);
                string decrypted = Decrypt(encrypted);
                DateTime start = DateTime.Parse(decrypted);
                int used = (DateTime.Now.Date - start.Date).Days;
                return Math.Max(0, TrialDays - used);
            }
            catch { return -1; }
        }

        /// <summary>حفظ كود الترخيص في license.dat.</summary>
        public static void SaveLicense(string licenseCode)
        {
            File.WriteAllText(AppPaths.LicenseFile, licenseCode.Trim(), Encoding.UTF8);
        }

        private static string Sha256Short(string input)
        {
            using (var sha = SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(input));
                return BitConverter.ToString(bytes).Replace("-", "").ToUpper();
            }
        }

        private static string Encrypt(string text)
        {
            byte[] bytes = Encoding.UTF8.GetBytes(text);
            for (int i = 0; i < bytes.Length; i++) bytes[i] = (byte)(bytes[i] ^ 0x5A);
            return Convert.ToBase64String(bytes);
        }

        private static string Decrypt(string encrypted)
        {
            byte[] bytes = Convert.FromBase64String(encrypted);
            for (int i = 0; i < bytes.Length; i++) bytes[i] = (byte)(bytes[i] ^ 0x5A);
            return Encoding.UTF8.GetString(bytes);
        }
    }
}
