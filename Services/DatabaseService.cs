using Microsoft.Data.Sqlite;
using SecurePassLite.Models;
using System.Collections.ObjectModel;
using System.IO;
using System.Windows;

namespace SecurePassLite.Services
{
    public class DatabaseService
    {
        private readonly string _connectionString;
        private readonly string _databasePath;

        public DatabaseService()
        {
            _databasePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");
            Directory.CreateDirectory(_databasePath); // Создаем папку если не существует

            _connectionString = $"Data Source={Path.Combine(_databasePath, "passwords.db")}";
            InitializeDatabase();
        }

        private void InitializeDatabase()
        {
            try
            {
                using (var connection = new SqliteConnection(_connectionString))
                {
                    connection.Open();

                    var command = connection.CreateCommand();
                    command.CommandText = @"
                    CREATE TABLE IF NOT EXISTS PasswordEntries (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Title TEXT NOT NULL,
                        Username TEXT NOT NULL,
                        EncryptedPassword TEXT NOT NULL,
                        CreatedDate DATETIME NOT NULL,
                        Category TEXT
                    )";
                    command.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка инициализации базы данных: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        public void AddPasswordEntry(PasswordEntry entry)
        {
            try
            {
                using (var connection = new SqliteConnection(_connectionString))
                {
                    connection.Open();

                    var command = connection.CreateCommand();
                    command.CommandText = @"
                    INSERT INTO PasswordEntries (Title, Username, EncryptedPassword, CreatedDate, Category)
                    VALUES ($title, $username, $encryptedPassword, $createdDate, $category)";

                    command.Parameters.AddWithValue("$title", entry.Title ?? string.Empty);
                    command.Parameters.AddWithValue("$username", entry.Username ?? string.Empty);
                    command.Parameters.AddWithValue("$encryptedPassword", entry.EncryptedPassword ?? string.Empty);
                    command.Parameters.AddWithValue("$createdDate", entry.CreatedDate);
                    command.Parameters.AddWithValue("$category", entry.Category ?? string.Empty);

                    command.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при добавлении записи: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                throw;
            }
        }

        public ObservableCollection<PasswordEntry> GetAllPasswordEntries()
        {
            var entries = new ObservableCollection<PasswordEntry>();

            try
            {
                using (var connection = new SqliteConnection(_connectionString))
                {
                    connection.Open();

                    var command = connection.CreateCommand();
                    command.CommandText = "SELECT * FROM PasswordEntries ORDER BY Title";

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            entries.Add(new PasswordEntry
                            {
                                Id = reader.GetInt32(0),
                                Title = reader.IsDBNull(1) ? string.Empty : reader.GetString(1),
                                Username = reader.IsDBNull(2) ? string.Empty : reader.GetString(2),
                                EncryptedPassword = reader.IsDBNull(3) ? string.Empty : reader.GetString(3),
                                CreatedDate = reader.GetDateTime(4),
                                Category = reader.IsDBNull(5) ? string.Empty : reader.GetString(5)
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке записей: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }

            return entries;
        }

        public void UpdatePasswordEntry(PasswordEntry entry)
        {
            try
            {
                using (var connection = new SqliteConnection(_connectionString))
                {
                    connection.Open();

                    var command = connection.CreateCommand();
                    command.CommandText = @"
                    UPDATE PasswordEntries 
                    SET Title = $title, 
                        Username = $username, 
                        EncryptedPassword = $encryptedPassword,
                        Category = $category
                    WHERE Id = $id";

                    command.Parameters.AddWithValue("$title", entry.Title ?? string.Empty);
                    command.Parameters.AddWithValue("$username", entry.Username ?? string.Empty);
                    command.Parameters.AddWithValue("$encryptedPassword", entry.EncryptedPassword ?? string.Empty);
                    command.Parameters.AddWithValue("$category", entry.Category ?? string.Empty);
                    command.Parameters.AddWithValue("$id", entry.Id);

                    int rowsAffected = command.ExecuteNonQuery();

                    if (rowsAffected == 0)
                    {
                        MessageBox.Show("Запись не найдена", "Ошибка",
                            MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при обновлении записи: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                throw;
            }
        }

        public void DeletePasswordEntry(int id)
        {
            try
            {
                using (var connection = new SqliteConnection(_connectionString))
                {
                    connection.Open();

                    var command = connection.CreateCommand();
                    command.CommandText = "DELETE FROM PasswordEntries WHERE Id = $id";
                    command.Parameters.AddWithValue("$id", id);

                    int rowsAffected = command.ExecuteNonQuery();

                    if (rowsAffected == 0)
                    {
                        MessageBox.Show("Запись не найдена", "Ошибка",
                            MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при удалении записи: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                throw;
            }
        }

        public ObservableCollection<PasswordEntry> SearchPasswordEntries(string searchTerm)
        {
            var entries = new ObservableCollection<PasswordEntry>();

            try
            {
                using (var connection = new SqliteConnection(_connectionString))
                {
                    connection.Open();

                    var command = connection.CreateCommand();
                    command.CommandText = @"
                    SELECT * FROM PasswordEntries 
                    WHERE Title LIKE $search 
                       OR Username LIKE $search 
                       OR Category LIKE $search 
                    ORDER BY Title";

                    command.Parameters.AddWithValue("$search", $"%{searchTerm}%");

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            entries.Add(new PasswordEntry
                            {
                                Id = reader.GetInt32(0),
                                Title = reader.IsDBNull(1) ? string.Empty : reader.GetString(1),
                                Username = reader.IsDBNull(2) ? string.Empty : reader.GetString(2),
                                EncryptedPassword = reader.IsDBNull(3) ? string.Empty : reader.GetString(3),
                                CreatedDate = reader.GetDateTime(4),
                                Category = reader.IsDBNull(5) ? string.Empty : reader.GetString(5)
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при поиске: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }

            return entries;
        }

        public List<string> GetAllCategories()
        {
            var categories = new List<string> { "Все" };

            try
            {
                using (var connection = new SqliteConnection(_connectionString))
                {
                    connection.Open();

                    var command = connection.CreateCommand();
                    command.CommandText = "SELECT DISTINCT Category FROM PasswordEntries WHERE Category IS NOT NULL AND Category != ''";

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string category = reader.IsDBNull(0) ? string.Empty : reader.GetString(0);
                            if (!string.IsNullOrEmpty(category) && !categories.Contains(category))
                            {
                                categories.Add(category);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке категорий: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }

            return categories;
        }
    }
}