using Briser.Common;
using System.Windows;

namespace Briser.UI
{
    public partial class StartupWindow : Window
    {
        public StartupWindow()
        {
            InitializeComponent();
        }

        private void Start_Click(object sender, RoutedEventArgs e)
        {
            if (int.TryParse(TimeBox.Text, out int minutes) && !string.IsNullOrWhiteSpace(ReasonBox.Text))
            {
                // Save config (optional) or just notify Service
                // For now, we just notify Telegram
                var config = ConfigManager.Load();
                var telegram = new TelegramHelper(config.TelegramBotToken, config.TelegramChatId);
                telegram.SendMessageAsync($"🚀 Session Started.\nTime: {minutes} min\nReason: {ReasonBox.Text}");

                this.DialogResult = true;
                this.Close();
            }
            else
            {
                System.Windows.MessageBox.Show("Please enter valid time and reason.");
            }
        }

        private void Admin_Click(object sender, RoutedEventArgs e)
        {
            new AdminLoginWindow().ShowDialog();
        }
    }
}
