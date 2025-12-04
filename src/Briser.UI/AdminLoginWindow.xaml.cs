using Briser.Common;
using System.Windows;

namespace Briser.UI
{
    public partial class AdminLoginWindow : Window
    {
        public AdminLoginWindow()
        {
            InitializeComponent();
        }

        private void Login_Click(object sender, RoutedEventArgs e)
        {
            string password = PasswordBox.Password;
            string hash = EncryptionHelper.ComputeHash(password);
            var config = ConfigManager.Load();

            if (hash == config.AdminPasswordHash)
            {
                new AdminWindow().Show();
                this.Close();
            }
            else
            {
                MessageBox.Show("Invalid Password");
                PasswordBox.Clear();
            }
        }
    }
}
