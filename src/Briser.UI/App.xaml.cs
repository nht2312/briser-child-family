using Briser.Common;
using System.Windows;

namespace Briser.UI
{
    public partial class App : System.Windows.Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            var config = ConfigManager.Load();
            if (string.IsNullOrEmpty(config.AdminPasswordHash))
            {
                // First time setup
                new PasswordSetupWindow().Show();
            }
            else
            {
                // Normal flow
                LaunchStartup();
            }
        }

        public static void LaunchStartup()
        {
            var startup = new StartupWindow();
            if (startup.ShowDialog() == true)
            {
                var mainWindow = new MainWindow();
                mainWindow.Show();
                mainWindow.Hide();
            }
            else
            {
                Application.Current.Shutdown();
            }
        }
    }
}
