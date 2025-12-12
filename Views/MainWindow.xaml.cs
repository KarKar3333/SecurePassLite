using SecurePassLite.Models;
using SecurePassLite.Services;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace SecurePassLite.Views
{
    public partial class MainWindow : Window
    {
        private readonly DatabaseService _databaseService;
        private readonly EncryptionService _encryptionService;
        private ObservableCollection<PasswordEntry> _passwordEntries = new();
        private ObservableCollection<PasswordEntry> _filteredEntries = new();
        private bool _showPassword = false;
        private PasswordEntry? _selectedEntry;

        public MainWindow()
        {
            InitializeComponent();

            _databaseService = new DatabaseService();
            _encryptionService = new EncryptionService();

            LoadData();
            InitializeCategories();

            // Update show/hide button text
            UpdateShowHideButtonText();
        }

        private void LoadData()
        {
            _passwordEntries = _databaseService.GetAllPasswordEntries();
            ApplyFilters();
            UpdateRecordsCount();
        }

        private void InitializeCategories()
        {
            if (CategoryComboBox == null) return;

            CategoryComboBox.Items.Clear();
            CategoryComboBox.Items.Add("All");

            var categories = _passwordEntries
                .Select(e => e.Category)
                .Where(c => !string.IsNullOrEmpty(c))
                .Distinct()
                .OrderBy(c => c);

            foreach (var category in categories)
            {
                CategoryComboBox.Items.Add(category);
            }

            CategoryComboBox.SelectedIndex = 0;
        }

        private void ApplyFilters()
        {
            var filtered = _passwordEntries.AsEnumerable();

            string selectedCategory = CategoryComboBox?.SelectedItem as string;
            if (!string.IsNullOrEmpty(selectedCategory) && selectedCategory != "All")
            {
                filtered = filtered.Where(entry => entry.Category == selectedCategory);
            }

            string searchText = SearchTextBox?.Text;
            if (!string.IsNullOrWhiteSpace(searchText))
            {
                filtered = filtered.Where(entry =>
                    (entry.Title?.Contains(searchText, StringComparison.OrdinalIgnoreCase) ?? false) ||
                    (entry.Username?.Contains(searchText, StringComparison.OrdinalIgnoreCase) ?? false) ||
                    (entry.Category?.Contains(searchText, StringComparison.OrdinalIgnoreCase) ?? false));
            }

            _filteredEntries = new ObservableCollection<PasswordEntry>(filtered);
            PasswordsDataGrid.ItemsSource = _filteredEntries;

            UpdateRecordsCount();
            UpdateCategoryText();
            UpdatePasswordColumnDisplay();
        }

        private void UpdateRecordsCount()
        {
            // Используем FindName для поиска элемента
            if (FindName("RecordsCountText") is TextBlock recordsCountText)
            {
                recordsCountText.Text = $"Records: {_filteredEntries.Count}/{_passwordEntries.Count}";
            }
        }

        private void UpdateCategoryText()
        {
            string selectedCategory = CategoryComboBox?.SelectedItem as string ?? "All";

            // Используем FindName для поиска элемента
            if (FindName("CategoryTextBlock") is TextBlock categoryTextBlock)
            {
                categoryTextBlock.Text = $"Category: {selectedCategory}";
            }
        }

        private void UpdateShowHideButtonText()
        {
            if (ShowHideButton != null)
            {
                ShowHideButton.Content = _showPassword ? "Hide passwords" : "Show passwords";
            }
        }

        private string GetDisplayPassword(PasswordEntry entry)
        {
            if (_showPassword)
            {
                try
                {
                    return _encryptionService.Decrypt(entry.EncryptedPassword);
                }
                catch
                {
                    return "*** ERROR ***";
                }
            }
            else
            {
                return "••••••••";
            }
        }

        private void UpdatePasswordColumnDisplay()
        {
            if (PasswordsDataGrid?.ItemsSource == null) return;

            foreach (var item in PasswordsDataGrid.Items)
            {
                if (item is PasswordEntry entry)
                {
                    var row = PasswordsDataGrid.ItemContainerGenerator.ContainerFromItem(item) as DataGridRow;
                    if (row != null)
                    {
                        // Get the password column (3rd column, index 2)
                        var cellContent = PasswordsDataGrid.Columns[2].GetCellContent(row);
                        if (cellContent is TextBlock textBlock)
                        {
                            textBlock.Text = GetDisplayPassword(entry);
                        }
                    }
                }
            }
        }

        // ========== EVENT HANDLERS ==========
        // Эти методы ДОЛЖНЫ совпадать с именами в XAML

        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void SearchButton_Click(object sender, RoutedEventArgs e)
        {
            ApplyFilters();
        }

        private void ClearFiltersButton_Click(object sender, RoutedEventArgs e)
        {
            if (SearchTextBox != null) SearchTextBox.Text = string.Empty;
            if (CategoryComboBox != null) CategoryComboBox.SelectedIndex = 0;
            ApplyFilters();

            MessageBox.Show("Filters cleared", "Success",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void CategoryComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            var addEditWindow = new AddEditWindow();
            if (addEditWindow.ShowDialog() == true)
            {
                LoadData();
                InitializeCategories();
                MessageBox.Show("Entry added successfully", "Success",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedEntry == null)
            {
                MessageBox.Show("Select an entry to edit", "Warning",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var addEditWindow = new AddEditWindow(_selectedEntry);
            if (addEditWindow.ShowDialog() == true)
            {
                LoadData();
                InitializeCategories();
                MessageBox.Show("Entry updated successfully", "Success",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedEntry == null)
            {
                MessageBox.Show("Select an entry to delete", "Warning",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var result = MessageBox.Show(
                $"Are you sure you want to delete entry '{_selectedEntry.Title}'?\n\nThis action cannot be undone.",
                "Confirm deletion",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning,
                MessageBoxResult.No);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    _databaseService.DeletePasswordEntry(_selectedEntry.Id);
                    LoadData();
                    InitializeCategories();
                    MessageBox.Show("Entry deleted successfully", "Success",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error deleting: {ex.Message}", "Error",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void CopyPasswordButton_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedEntry == null)
            {
                MessageBox.Show("Select an entry", "Warning",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var decryptedPassword = _encryptionService.Decrypt(_selectedEntry.EncryptedPassword);
                Clipboard.SetText(decryptedPassword);
                MessageBox.Show("Password copied to clipboard", "Success",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ShowHideButton_Click(object sender, RoutedEventArgs e)
        {
            _showPassword = !_showPassword;
            UpdateShowHideButtonText();
            UpdatePasswordColumnDisplay();
        }

        private void GeneratorButton_Click(object sender, RoutedEventArgs e)
        {
            var generatorWindow = new PasswordGeneratorWindow();
            generatorWindow.ShowDialog();
        }

        private void ExportButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var exportService = new ExportService();
                bool success = exportService.ExportToCsv(_passwordEntries, _encryptionService);

                if (success)
                {
                    MessageBox.Show("Data exported to CSV successfully", "Success",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Export error: {ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void PasswordsDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            _selectedEntry = PasswordsDataGrid.SelectedItem as PasswordEntry;
        }

        private void PasswordsDataGrid_Loaded(object sender, RoutedEventArgs e)
        {
            UpdatePasswordColumnDisplay();
        }
    }
}