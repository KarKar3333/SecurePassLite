using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SecurePassLite.Models;
using SecurePassLite.Services;
using System.Collections.ObjectModel;
using System.Windows;

namespace SecurePassLite.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        private readonly DatabaseService _databaseService;
        private readonly EncryptionService _encryptionService;

        [ObservableProperty]
        private ObservableCollection<PasswordEntry> _passwordEntries = new();

        [ObservableProperty]
        private ObservableCollection<PasswordEntry> _filteredEntries = new();

        [ObservableProperty]
        private PasswordEntry? _selectedEntry;

        [ObservableProperty]
        private string _searchText = string.Empty;

        [ObservableProperty]
        private string _selectedCategory = "Все";

        [ObservableProperty]
        private bool _showPassword;

        [ObservableProperty]
        private string _showHideButtonText = "Показать пароли";

        private ObservableCollection<string>? _categories;

        public ObservableCollection<string> Categories
        {
            get
            {
                if (_categories == null)
                {
                    LoadCategories();
                }
                return _categories ?? new ObservableCollection<string> { "Все" };
            }
        }

        public MainViewModel()
        {
            _databaseService = new DatabaseService();
            _encryptionService = new EncryptionService();
            LoadData();
        }

        private void LoadCategories()
        {
            _categories = new ObservableCollection<string> { "Все" };

            if (PasswordEntries != null)
            {
                var uniqueCategories = PasswordEntries
                    .Select(e => e.Category)
                    .Where(c => !string.IsNullOrEmpty(c))
                    .Distinct()
                    .OrderBy(c => c);

                foreach (var category in uniqueCategories)
                {
                    _categories.Add(category);
                }
            }

            OnPropertyChanged(nameof(Categories));
        }

        private void LoadData()
        {
            PasswordEntries = _databaseService.GetAllPasswordEntries();
            ApplyFilters();
            LoadCategories();
        }

        partial void OnShowPasswordChanged(bool value)
        {
            ShowHideButtonText = value ? "Скрыть пароли" : "Показать пароли";
            OnPropertyChanged(nameof(FilteredEntries));
        }

        partial void OnSearchTextChanged(string value)
        {
            ApplyFilters();
        }

        partial void OnSelectedCategoryChanged(string value)
        {
            ApplyFilters();
        }

        private void ApplyFilters()
        {
            if (PasswordEntries == null) return;

            var filtered = PasswordEntries.AsEnumerable();

            if (!string.IsNullOrEmpty(SelectedCategory) && SelectedCategory != "Все")
            {
                filtered = filtered.Where(entry => entry.Category == SelectedCategory);
            }

            if (!string.IsNullOrWhiteSpace(SearchText))
            {
                filtered = filtered.Where(entry =>
                    (entry.Title?.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ?? false) ||
                    (entry.Username?.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ?? false) ||
                    (entry.Category?.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ?? false));
            }

            FilteredEntries = new ObservableCollection<PasswordEntry>(filtered);
        }

        [RelayCommand]
        private void Search()
        {
            ApplyFilters();
        }

        [RelayCommand]
        private void ClearFilters()
        {
            SearchText = string.Empty;
            SelectedCategory = "Все";
            ApplyFilters();
            ShowMessage("Фильтры сброшены", MessageType.Success);
        }

        [RelayCommand]
        private void Refresh()
        {
            LoadData();
            ShowMessage("Данные обновлены", MessageType.Success);
        }

        [RelayCommand]
        private void AddEntry()
        {
            var addEditWindow = new Views.AddEditWindow();
            if (addEditWindow.ShowDialog() == true)
            {
                LoadData();
                ShowMessage("Запись успешно добавлена", MessageType.Success);
            }
        }

        [RelayCommand]
        private void EditEntry()
        {
            if (SelectedEntry == null)
            {
                ShowMessage("Выберите запись для редактирования", MessageType.Warning);
                return;
            }

            var addEditWindow = new Views.AddEditWindow(SelectedEntry);
            if (addEditWindow.ShowDialog() == true)
            {
                LoadData();
                ShowMessage("Запись успешно обновлена", MessageType.Success);
            }
        }

        [RelayCommand]
        private void DeleteEntry()
        {
            if (SelectedEntry == null)
            {
                ShowMessage("Выберите запись для удаления", MessageType.Warning);
                return;
            }

            var result = MessageBox.Show(
                $"Вы уверены, что хотите удалить запись '{SelectedEntry.Title}'?\n\nЭто действие нельзя отменить.",
                "Подтверждение удаления",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning,
                MessageBoxResult.No);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    _databaseService.DeletePasswordEntry(SelectedEntry.Id);
                    LoadData();
                    ShowMessage("Запись успешно удалена", MessageType.Success);
                }
                catch (Exception ex)
                {
                    ShowMessage($"Ошибка при удалении: {ex.Message}", MessageType.Error);
                }
            }
        }

        [RelayCommand]
        private void CopyPassword()
        {
            if (SelectedEntry == null)
            {
                ShowMessage("Выберите запись", MessageType.Warning);
                return;
            }

            try
            {
                var decryptedPassword = _encryptionService.Decrypt(SelectedEntry.EncryptedPassword);
                Clipboard.SetText(decryptedPassword);
                ShowMessage("Пароль скопирован в буфер обмена", MessageType.Success);
            }
            catch (Exception ex)
            {
                ShowMessage($"Ошибка: {ex.Message}", MessageType.Error);
            }
        }

        [RelayCommand]
        private void ShowHidePassword()
        {
            ShowPassword = !ShowPassword;
        }

        [RelayCommand]
        private void OpenPasswordGenerator()
        {
            var generatorWindow = new Views.PasswordGeneratorWindow();
            generatorWindow.ShowDialog();
        }

        [RelayCommand]
        private void ExportToCsv()
        {
            try
            {
                var exportService = new ExportService();
                bool success = exportService.ExportToCsv(PasswordEntries, _encryptionService);

                if (success)
                {
                    ShowMessage("Данные успешно экспортированы в CSV", MessageType.Success);
                }
            }
            catch (Exception ex)
            {
                ShowMessage($"Ошибка при экспорте: {ex.Message}", MessageType.Error);
            }
        }

        public string GetDisplayPassword(PasswordEntry entry)
        {
            if (entry == null) return string.Empty;

            if (ShowPassword)
            {
                try
                {
                    return _encryptionService.Decrypt(entry.EncryptedPassword);
                }
                catch
                {
                    return "*** ОШИБКА ***";
                }
            }
            else
            {
                return "••••••••";
            }
        }

        private enum MessageType { Info, Success, Error, Warning }

        private void ShowMessage(string message, MessageType type)
        {
            MessageBoxImage icon = MessageBoxImage.Information;
            string caption = "Информация";

            switch (type)
            {
                case MessageType.Success:
                    icon = MessageBoxImage.Information;
                    caption = "Успешно";
                    break;
                case MessageType.Error:
                    icon = MessageBoxImage.Error;
                    caption = "Ошибка";
                    break;
                case MessageType.Warning:
                    icon = MessageBoxImage.Warning;
                    caption = "Предупреждение";
                    break;
                case MessageType.Info:
                    icon = MessageBoxImage.Information;
                    caption = "Информация";
                    break;
            }

            MessageBox.Show(message, caption, MessageBoxButton.OK, icon);
        }
    }
}