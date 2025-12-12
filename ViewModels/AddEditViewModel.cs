using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SecurePassLite.Models;
using SecurePassLite.Services;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;

namespace SecurePassLite.ViewModels
{
    public partial class AddEditViewModel : ObservableObject
    {
        private readonly DatabaseService _databaseService;
        private readonly EncryptionService _encryptionService;
        private readonly PasswordEntry? _originalEntry;

        [ObservableProperty]
        private string _title = string.Empty;

        [ObservableProperty]
        private string _username = string.Empty;

        [ObservableProperty]
        private string _password = string.Empty;

        [ObservableProperty]
        private string _selectedCategory = string.Empty;

        [ObservableProperty]
        private bool _isEditMode;

        [ObservableProperty]
        private string _windowTitle = "Добавить запись";

        public ObservableCollection<string> Categories { get; } = new ObservableCollection<string>
        {
            "Соцсети",
            "Почта",
            "Банки",
            "Работа",
            "Игры",
            "Другое"
        };

        public AddEditViewModel(PasswordEntry? entry = null)
        {
            _databaseService = new DatabaseService();
            _encryptionService = new EncryptionService();

            if (entry != null)
            {
                _originalEntry = entry;
                Title = entry.Title;
                Username = entry.Username;
                Password = _encryptionService.Decrypt(entry.EncryptedPassword);
                SelectedCategory = entry.Category;
                IsEditMode = true;
                WindowTitle = "Редактировать запись";
            }
        }

        [RelayCommand]
        private void GeneratePassword()
        {
            var generator = new PasswordGenerator();
            Password = generator.GeneratePassword(12, true, true, true);
        }

        [RelayCommand]
        private void Save()
        {
            if (!ValidateInput())
                return;

            var entry = new PasswordEntry
            {
                Title = Title.Trim(),
                Username = Username.Trim(),
                EncryptedPassword = _encryptionService.Encrypt(Password),
                CreatedDate = IsEditMode ? _originalEntry!.CreatedDate : DateTime.Now,
                Category = SelectedCategory
            };

            if (IsEditMode)
            {
                entry.Id = _originalEntry!.Id;
                _databaseService.UpdatePasswordEntry(entry);
            }
            else
            {
                _databaseService.AddPasswordEntry(entry);
            }

            CloseWindow(true);
        }

        [RelayCommand]
        private void Cancel()
        {
            CloseWindow(false);
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(Title))
            {
                MessageBox.Show("Введите название", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }

            if (string.IsNullOrWhiteSpace(Username))
            {
                MessageBox.Show("Введите логин", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }

            if (string.IsNullOrWhiteSpace(Password))
            {
                MessageBox.Show("Введите пароль", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }

            return true;
        }

        private void CloseWindow(bool dialogResult)
        {
            foreach (Window window in Application.Current.Windows)
            {
                if (window.DataContext == this)
                {
                    window.DialogResult = dialogResult;
                    window.Close();
                    break;
                }
            }
        }
    }
}