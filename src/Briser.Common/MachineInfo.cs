using System.Management;
using System.Runtime.Versioning;

namespace Briser.Common
{
    [SupportedOSPlatform("windows")]
    public static class MachineInfo
    {
        public static string GetMachineId()
        {
            try
            {
                string cpuId = string.Empty;
                string motherboardId = string.Empty;

                // Get CPU ID
                using (ManagementObjectSearcher mos = new ManagementObjectSearcher("SELECT ProcessorId FROM Win32_Processor"))
                {
                    foreach (ManagementObject mo in mos.Get())
                    {
                        cpuId = mo["ProcessorId"]?.ToString() ?? string.Empty;
                        break;
                    }
                }

                // Get Motherboard ID
                using (ManagementObjectSearcher mos = new ManagementObjectSearcher("SELECT SerialNumber FROM Win32_BaseBoard"))
                {
                    foreach (ManagementObject mo in mos.Get())
                    {
                        motherboardId = mo["SerialNumber"]?.ToString() ?? string.Empty;
                        break;
                    }
                }

                return $"{cpuId}-{motherboardId}";
            }
            catch
            {
                return "FALLBACK-MACHINE-ID";
            }
        }
    }
}
