using System.Diagnostics;

namespace Briser.Watchdog
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            Console.WriteLine("Briser Watchdog Started.");
            
            string serviceName = "Briser.Service"; // Process name without .exe
            string uiName = "Briser.UI";
            
            // Paths (Assuming they are in the same folder for simplicity in this dev environment)
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string servicePath = Path.Combine(baseDir, "Briser.Service.exe");
            string uiPath = Path.Combine(baseDir, "Briser.UI.exe");

            while (true)
            {
                EnsureProcess(serviceName, servicePath);
                EnsureProcess(uiName, uiPath);
                
                await Task.Delay(5000);
            }
        }

        static void EnsureProcess(string name, string path)
        {
            var processes = Process.GetProcessesByName(name);
            if (processes.Length == 0)
            {
                Console.WriteLine($"Restarting {name}...");
                try
                {
                    if (File.Exists(path))
                    {
                        Process.Start(new ProcessStartInfo
                        {
                            FileName = path,
                            UseShellExecute = true,
                            CreateNoWindow = true
                        });
                    }
                }
                catch
                {
                    // Log error
                }
            }
        }
    }
}
