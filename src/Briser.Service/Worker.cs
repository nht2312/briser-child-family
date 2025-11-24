using Briser.Common;
using System.Diagnostics;

namespace Briser.Service
{
    public class Worker : BackgroundService
    {
        private readonly ILogger<Worker> _logger;
        private TelegramHelper? _telegram;
        private Stopwatch _usageTimer;

        public Worker(ILogger<Worker> logger)
        {
            _logger = logger;
            _usageTimer = new Stopwatch();
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Briser Service running at: {time}", DateTimeOffset.Now);
            
            // Initialize Config & Telegram
            var config = ConfigManager.Load();
            if (!string.IsNullOrEmpty(config.TelegramBotToken))
            {
                _telegram = new TelegramHelper(config.TelegramBotToken, config.TelegramChatId);
                await _telegram.SendMessageAsync($"💻 System Started: {Environment.MachineName}\nTime: {DateTime.Now}");
            }

            // Check for Updates
            var updater = new UpdateManager();
            await updater.CheckForUpdatesAsync();

            _usageTimer.Start();

            while (!stoppingToken.IsCancellationRequested)
            {
                // Check Limits
                if (_usageTimer.Elapsed.TotalMinutes > config.MaxDailyUsageMinutes)
                {
                    _logger.LogWarning("Time limit exceeded!");
                    if (_telegram != null)
                    {
                        await _telegram.SendMessageAsync($"⚠️ Time Limit Exceeded! Used: {_usageTimer.Elapsed.TotalMinutes:F1} min / Limit: {config.MaxDailyUsageMinutes} min");
                    }
                    
                    // Trigger Lock Screen via IPC
                    await IpcHelper.SendCommandAsync("LOCK");
                }

                // Screenshot Logic is handled by UI
                
                await Task.Delay(1000, stoppingToken);
            }
        }

        private void LaunchLockScreen()
        {
            // Launch UI in Lock Mode
            // Note: Launching GUI from Service (Session 0) to User Session (Session 1+) is complex.
            // For now, we will attempt a basic Process.Start, but in production this needs
            // CreateProcessAsUser with WTSQueryUserToken.
            
            try 
            {
                // Placeholder for simple launch (won't work reliably from Service to User Desktop without Interop)
                // We will implement a "Launcher" approach or use the Watchdog to bridge this.
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to launch lock screen");
            }
        }
    }
}
