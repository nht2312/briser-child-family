using Newtonsoft.Json.Linq;
using System.Diagnostics;
using System.IO.Compression;
using System.Net.Http.Headers;

namespace Briser.Common
{
    public class UpdateManager
    {
        private const string RepoOwner = "YourUser"; // TODO: Configure
        private const string RepoName = "Briser-Monitor";
        private const string CurrentVersion = "1.0.0";

        public async Task CheckForUpdatesAsync()
        {
            try
            {
                using (var client = new HttpClient())
                {
                    client.DefaultRequestHeaders.UserAgent.Add(new ProductInfoHeaderValue("BriserMonitor", CurrentVersion));
                    
                    // Get latest release
                    string url = $"https://api.github.com/repos/{RepoOwner}/{RepoName}/releases/latest";
                    var response = await client.GetStringAsync(url);
                    var json = JObject.Parse(response);
                    
                    string latestVersion = json["tag_name"]?.ToString() ?? CurrentVersion;
                    
                    if (IsNewer(latestVersion, CurrentVersion))
                    {
                        // Download asset
                        var assets = json["assets"] as JArray;
                        var asset = assets?.FirstOrDefault(a => a["name"]?.ToString().EndsWith(".zip") == true);
                        
                        if (asset != null)
                        {
                            string downloadUrl = asset["browser_download_url"]?.ToString() ?? "";
                            if (!string.IsNullOrEmpty(downloadUrl))
                            {
                                await PerformUpdateAsync(downloadUrl);
                            }
                        }
                    }
                }
            }
            catch
            {
                // Update check failed
            }
        }

        private bool IsNewer(string latest, string current)
        {
            // Simple string comparison or Version.Parse
            return string.Compare(latest, current, StringComparison.OrdinalIgnoreCase) > 0;
        }

        private async Task PerformUpdateAsync(string url)
        {
            // Download to temp
            string tempPath = Path.GetTempFileName();
            string zipPath = tempPath + ".zip";
            
            using (var client = new HttpClient())
            {
                var bytes = await client.GetByteArrayAsync(url);
                File.WriteAllBytes(zipPath, bytes);
            }

            // Extract and Overwrite (Requires separate updater process usually)
            // For now, we will just log it or simulate
            // In production: Extract to temp folder -> Run Updater.exe -> Kill Service/UI -> Copy files -> Restart
            
            // Placeholder
            Debug.WriteLine($"Update downloaded to {zipPath}");
        }
    }
}
