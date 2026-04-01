using System;
using System.Management;
using System.Net.NetworkInformation;
using System.Security.Cryptography;
using System.Text;

namespace InventaPro.Helpers
{
    /// <summary>
    /// يولّد Machine ID فريد من CPU + HDD Serial + MAC Address.
    /// النتيجة: XXXX-XXXX-XXXX-XXXX
    /// </summary>
    public static class MachineIdHelper
    {
        private static string _cached;

        public static string GetMachineId()
        {
            if (_cached != null) return _cached;
            try
            {
                string cpu  = GetWmiValue("Win32_Processor",  "ProcessorId");
                string hdd  = GetWmiValue("Win32_DiskDrive",  "SerialNumber");
                string mac  = GetMacAddress();
                string raw  = $"{cpu}|{hdd}|{mac}";
                string hash = Sha256Short(raw);
                _cached = FormatId(hash);
            }
            catch
            {
                _cached = "0000-0000-0000-0000";
            }
            return _cached;
        }

        private static string GetWmiValue(string wmiClass, string property)
        {
            try
            {
                using (var searcher = new ManagementObjectSearcher($"SELECT {property} FROM {wmiClass}"))
                    foreach (ManagementObject obj in searcher.Get())
                    {
                        var val = obj[property]?.ToString().Trim();
                        if (!string.IsNullOrEmpty(val)) return val;
                    }
            }
            catch { }
            return "UNKNOWN";
        }

        private static string GetMacAddress()
        {
            try
            {
                foreach (var nic in NetworkInterface.GetAllNetworkInterfaces())
                {
                    if (nic.OperationalStatus == OperationalStatus.Up &&
                        nic.NetworkInterfaceType != NetworkInterfaceType.Loopback)
                    {
                        var mac = nic.GetPhysicalAddress().ToString();
                        if (!string.IsNullOrEmpty(mac) && mac != "000000000000")
                            return mac;
                    }
                }
            }
            catch { }
            return "UNKNOWN";
        }

        private static string Sha256Short(string input)
        {
            using (var sha = SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(input));
                return BitConverter.ToString(bytes).Replace("-", "").ToUpper();
            }
        }

        private static string FormatId(string hash)
        {
            // نأخذ أول 16 حرف ونقسمها 4-4-4-4
            string s = hash.Length >= 16 ? hash.Substring(0, 16) : hash.PadRight(16, '0');
            return $"{s.Substring(0,4)}-{s.Substring(4,4)}-{s.Substring(8,4)}-{s.Substring(12,4)}";
        }
    }
}
