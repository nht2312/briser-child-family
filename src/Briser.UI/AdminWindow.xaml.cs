using Briser.Common;
using System.Windows;

namespace Briser.UI
{
    public partial class AdminWindow : Window
    {
        public AdminWindow()
        {
            InitializeComponent();
            LoadSettings();
        }

        private void LoadSettings()
        {
            var config = ConfigManager.Load();
            BotTokenBox.Text = config.TelegramBotToken;
            ChatIdBox.Text = config.TelegramChatId;
            MaxUsageBox.Text = config.MaxDailyUsageMinutes.ToString();
            ScreenshotIntervalBox.Text = config.ScreenshotIntervalSeconds.ToString();
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (int.TryParse(MaxUsageBox.Text, out int maxUsage) && 
                int.TryParse(ScreenshotIntervalBox.Text, out int interval))
            {
                var config = ConfigManager.Load();
                config.TelegramBotToken = BotTokenBox.Text;
                config.TelegramChatId = ChatIdBox.Text;
                config.MaxDailyUsageMinutes = maxUsage;
                config.ScreenshotIntervalSeconds = interval;

                ConfigManager.Save(config);
                MessageBox.Show("Settings Saved Successfully!");
            }
            else
            {
                MessageBox.Show("Invalid numeric values for Usage or Interval.");
            }
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
