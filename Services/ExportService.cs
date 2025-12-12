using SecurePassLite.Models;
using System.Collections.ObjectModel;
using System.IO;
using System.Text;
using System.Windows;

namespace SecurePassLite.Services
{
    public class ExportService
    {
        public bool ExportToCsv(ObservableCollection<PasswordEntry> entries, EncryptionService encryptionService)
        {
            if (entries == null || entries.Count == 0)
            {
                MessageBox.Show("Нет данных для экспорта", "Информация",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return false;
            }

            var saveDialog = new Microsoft.Win32.SaveFileDialog
            {
                FileName = $"passwords_export_{DateTime.Now:yyyyMMdd_HHmmss}.csv",
                DefaultExt = ".csv",
                Filter = "CSV файлы (*.csv)|*.csv|Все файлы (*.*)|*.*",
                InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments)
            };

            if (saveDialog.ShowDialog() != true)
            {
                return false;
            }

            try
            {
                StringBuilder csvContent = new StringBuilder();

                // Заголовок CSV
                csvContent.AppendLine("Название;Логин;Пароль;Категория;Дата создания");

                // Данные
                foreach (var entry in entries)
                {
                    string decryptedPassword;
                    try
                    {
                        decryptedPassword = encryptionService.Decrypt(entry.EncryptedPassword);
                    }
                    catch
                    {
                        decryptedPassword = "***ОШИБКА***";
                    }

                    // Экранируем специальные символы для CSV
                    string title = EscapeCsvField(entry.Title ?? "");
                    string username = EscapeCsvField(entry.Username ?? "");
                    string password = EscapeCsvField(decryptedPassword);
                    string category = EscapeCsvField(entry.Category ?? "");
                    string createdDate = entry.CreatedDate.ToString("yyyy-MM-dd HH:mm:ss");

                    csvContent.AppendLine($"{title};{username};{password};{category};{createdDate}");
                }

                // Сохраняем файл
                File.WriteAllText(saveDialog.FileName, csvContent.ToString(), Encoding.UTF8);

                // Показываем диалог успеха
                var result = MessageBox.Show(
                    $"Экспорт завершен успешно!\n\nФайл сохранен: {saveDialog.FileName}\n\nОткрыть папку с файлом?",
                    "Экспорт завершен",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Information);

                if (result == MessageBoxResult.Yes)
                {
                    System.Diagnostics.Process.Start("explorer.exe", $"/select,\"{saveDialog.FileName}\"");
                }

                return true;
            }
            catch (UnauthorizedAccessException)
            {
                MessageBox.Show("Ошибка доступа к файлу. Убедитесь, что у вас есть права на запись в выбранную папку.",
                    "Ошибка доступа", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }
            catch (IOException ex)
            {
                MessageBox.Show($"Ошибка ввода-вывода: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при экспорте: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }
        }

        private string EscapeCsvField(string field)
        {
            if (string.IsNullOrEmpty(field))
                return field;

            // Если поле содержит точку с запятой, кавычки или перенос строки, обрамляем кавычками
            if (field.Contains(";") || field.Contains("\"") || field.Contains("\n") || field.Contains("\r"))
            {
                // Заменяем двойные кавычки на две двойные кавычки
                field = field.Replace("\"", "\"\"");
                return $"\"{field}\"";
            }

            return field;
        }
    }
}