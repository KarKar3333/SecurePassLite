using SecurePassLite.Models;
using SecurePassLite.Services;
using System.Windows;

namespace SecurePassLite.Views
{
    public partial class AddEditWindow : Window
    {
        private readonly DatabaseService _databaseService;
        private readonly EncryptionService _encryptionService;
        private readonly PasswordEntry? _originalEntry;
        private readonly bool _isEditMode;

        public AddEditWindow(PasswordEntry? entry = null)
        {
            InitializeComponent();

            _databaseService = new DatabaseService();
            _encryptionService = new EncryptionService();

            if (entry != null)
            {
                _originalEntry = entry;
                _isEditMode = true;
                Title = "Edit Entry";

                TitleTextBox.Text = entry.Title;
                UsernameTextBox.Text = entry.Username;
                PasswordTextBox.Text = _encryptionService.Decrypt(entry.EncryptedPassword);
            }
            else
            {
                _isEditMode = false;
                Title = "Add Entry";
            }

            InitializeCategories();
        }

        private void InitializeCategories()
        {
            CategoryComboBox.Items.Clear();

            var categories = new List<string>
            {
                "Social Networks",
                "Email",
                "Banking",
                "Work",
                "Games",
                "Other"
            };

            foreach (var category in categories)
            {
                CategoryComboBox.Items.Add(category);
            }

            if (_isEditMode && _originalEntry != null)
            {
                CategoryComboBox.SelectedItem = _originalEntry.Category;
            }
            else
            {
                CategoryComboBox.SelectedIndex = 0;
            }
        }

        private void GenerateButton_Click(object sender, RoutedEventArgs e)
        {
            var generator = new PasswordGenerator();
            PasswordTextBox.Text = generator.GeneratePassword(12, true, true, true);
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateInput())
                return;

            var entry = new PasswordEntry
            {
                Title = TitleTextBox.Text.Trim(),
                Username = UsernameTextBox.Text.Trim(),
                EncryptedPassword = _encryptionService.Encrypt(PasswordTextBox.Text),
                CreatedDate = _isEditMode ? _originalEntry!.CreatedDate : DateTime.Now,
                Category = CategoryComboBox.SelectedItem as string ?? string.Empty
            };

            if (_isEditMode)
            {
                entry.Id = _originalEntry!.Id;
                _databaseService.UpdatePasswordEntry(entry);
            }
            else
            {
                _databaseService.AddPasswordEntry(entry);
            }

            DialogResult = true;
            Close();
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(TitleTextBox.Text))
            {
                MessageBox.Show("Enter title", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }

            if (string.IsNullOrWhiteSpace(UsernameTextBox.Text))
            {
                MessageBox.Show("Enter login", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }

            if (string.IsNullOrWhiteSpace(PasswordTextBox.Text))
            {
                MessageBox.Show("Enter password", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }

            return true;
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}