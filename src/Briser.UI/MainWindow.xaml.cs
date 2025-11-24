using Briser.Common;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Windows;
using System.Windows.Threading;

namespace Briser.UI
{
    public partial class MainWindow : Window
    {
        private DispatcherTimer? _screenshotTimer;
        private TelegramHelper? _telegram;

        public MainWindow()
        {
            InitializeComponent();
            InitializeSystem();
        }

        private void InitializeSystem()
        {
            var config = ConfigManager.Load();
            _telegram = new TelegramHelper(config.TelegramBotToken, config.TelegramChatId);

            // Start Screenshot Timer
            _screenshotTimer = new DispatcherTimer();
            _screenshotTimer.Interval = TimeSpan.FromSeconds(config.ScreenshotIntervalSeconds);
            _screenshotTimer.Tick += ScreenshotTimer_Tick;
            _screenshotTimer.Start();

            // Start IPC Listener (to receive Lock commands from Service)
            Task.Run(() => StartIpcListener());
        }

        private async void ScreenshotTimer_Tick(object? sender, EventArgs e)
        {
            await CaptureAndSendScreenshot();
        }

        private async Task CaptureAndSendScreenshot()
        {
            try
            {
                // Capture Screen
                // Note: System.Drawing.Common is required for Bitmap
                // This is a simplified capture logic.
                
                var bounds = System.Windows.Forms.Screen.PrimaryScreen.Bounds;
                using (var bitmap = new Bitmap(bounds.Width, bounds.Height))
                {
                    using (var g = Graphics.FromImage(bitmap))
                    {
                        g.CopyFromScreen(System.Drawing.Point.Empty, System.Drawing.Point.Empty, bounds.Size);
                    }

                    string tempPath = Path.Combine(Path.GetTempPath(), $"screenshot_{DateTime.Now.Ticks}.png");
                    bitmap.Save(tempPath, ImageFormat.Png);

                    // Send to Telegram
                    if (_telegram != null)
                    {
                        await _telegram.SendPhotoAsync(tempPath, "📸 Auto-Screenshot");
                    }
                    
                    // Cleanup
                    File.Delete(tempPath);
                }
            }
            catch
            {
                // Ignore capture errors
            }
        }

        private async Task StartIpcListener()
        {
            await IpcHelper.StartServerAsync(async (command) =>
            {
                if (command == "LOCK")
                {
                    Dispatcher.Invoke(() =>
                    {
                        this.Show();
                        this.WindowState = WindowState.Maximized;
                        this.Topmost = true;
                    });
                }
            }, CancellationToken.None);
        }

        private async void Unlock_Click(object sender, RoutedEventArgs e)
        {
            // Validate Reason & Admin Password (TODO)
            string reason = ReasonBox.Text;
            if (!string.IsNullOrWhiteSpace(reason))
            {
                // Log reason
                if (_telegram != null)
                {
                    await _telegram.SendMessageAsync($"🔓 System Unlocked. Reason: {reason}");
                }
                
                // Hide Window
                this.Hide();
            }
        }
        protected override void OnClosing(System.ComponentModel.CancelEventArgs e)
        {
            // Prevent closing by user
            e.Cancel = true;
            this.Hide(); // Minimize to tray/hide instead of closing
            base.OnClosing(e);
        }
    }
}
