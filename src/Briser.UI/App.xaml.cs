using System.Windows;

namespace Briser.UI
{
    public partial class App : System.Windows.Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // Show Startup Dialog
            var startup = new StartupWindow();
            if (startup.ShowDialog() == true)
            {
                // User provided reason/time
                var mainWindow = new MainWindow();
                // Keep it hidden until Lock command or manual show
                mainWindow.Show(); 
                mainWindow.Hide(); 
            }
            else
            {
                // User closed startup without input -> Shutdown or Force Lock?
                // For now, force shutdown of UI (Service will restart it via Watchdog/Launch)
                // Or better, just start MainWindow hidden so screenshots work.
                var mainWindow = new MainWindow();
                mainWindow.Show();
                mainWindow.Hide();
            }
        }
    }
}
