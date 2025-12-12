using SecurePassLite.Services;
using System.Windows;
using System.Windows.Input;

namespace SecurePassLite.Views
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            AttemptLogin();
        }

        private void MasterPasswordBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                AttemptLogin();
            }
        }

        private void AttemptLogin()
        {
            string enteredPassword = MasterPasswordBox.Password;

            if (string.IsNullOrWhiteSpace(enteredPassword))
            {
                ShowError("Enter master password");
                return;
            }

            // Вызываем статический метод VerifyMasterPassword из EncryptionService
            bool isPasswordCorrect = EncryptionService.VerifyMasterPassword(enteredPassword);

            if (isPasswordCorrect)
            {
                OpenMainWindow();
            }
            else
            {
                ShowError("Incorrect master password.");
            }
        }

        private void ShowError(string message)
        {
            ErrorMessage.Text = message;
            ErrorMessage.Visibility = Visibility.Visible;
        }

        private void OpenMainWindow()
        {
            try
            {
                MainWindow mainWindow = new MainWindow();
                mainWindow.Show();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error opening main window: {ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}