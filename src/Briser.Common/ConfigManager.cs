using Newtonsoft.Json;
using System.Runtime.Versioning;

namespace Briser.Common
{
    public class AppConfig
    {
        public string TelegramBotToken { get; set; } = "";
        public string TelegramChatId { get; set; } = "";
        public int MaxDailyUsageMinutes { get; set; } = 120; // 2 hours default
        public int ScreenshotIntervalSeconds { get; set; } = 30;
        public string AdminPasswordHash { get; set; } = ""; // SHA256 of admin password
    }

    [SupportedOSPlatform("windows")]
    public static class ConfigManager
    {
        private static readonly string ConfigPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "briser.cfg");
        private static AppConfig? _currentConfig;

        public static AppConfig Current => _currentConfig ?? Load();

        public static AppConfig Load()
        {
            if (!File.Exists(ConfigPath))
            {
                _currentConfig = new AppConfig();
                Save(_currentConfig);
                return _currentConfig;
            }

            try
            {
                string encrypted = File.ReadAllText(ConfigPath);
                string json = EncryptionHelper.Decrypt(encrypted, MachineInfo.GetMachineId());
                _currentConfig = JsonConvert.DeserializeObject<AppConfig>(json) ?? new AppConfig();
            }
            catch
            {
                _currentConfig = new AppConfig(); // Reset if corrupted/tampered
            }

            return _currentConfig;
        }

        public static void Save(AppConfig config)
        {
            _currentConfig = config;
            string json = JsonConvert.SerializeObject(config);
            string encrypted = EncryptionHelper.Encrypt(json, MachineInfo.GetMachineId());
            File.WriteAllText(ConfigPath, encrypted);
        }
    }
}
