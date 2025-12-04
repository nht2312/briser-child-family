using Briser.Common;
using System.Windows;

namespace Briser.UI
{
    public partial class PasswordSetupWindow : Window
    {
        public PasswordSetupWindow()
        {
            InitializeComponent();
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            string password = PasswordBox.Password;
            string confirm = ConfirmPasswordBox.Password;

            if (string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Password cannot be empty.");
                return;
            }

            if (password != confirm)
            {
                MessageBox.Show("Passwords do not match.");
                return;
            }

            // Save Hash
            var config = ConfigManager.Load();
            config.AdminPasswordHash = EncryptionHelper.ComputeHash(password);
            ConfigManager.Save(config);

            MessageBox.Show("Admin Password Set Successfully!");

            // Open Admin Window
            new AdminWindow().Show();
            this.Close();
        }
    }
}
