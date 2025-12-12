using SecurePassLite.Services;
using System.Windows;
using System.Windows.Controls;

namespace SecurePassLite.Views
{
    public partial class PasswordGeneratorWindow : Window
    {
        private readonly PasswordGenerator _passwordGenerator;
        private string _generatedPassword = string.Empty;

        public PasswordGeneratorWindow()
        {
            InitializeComponent();
            _passwordGenerator = new PasswordGenerator();
            GeneratePassword();
        }

        private void GeneratePassword()
        {
            int length = (int)LengthSlider.Value;
            bool uppercase = UppercaseCheckBox.IsChecked ?? false;
            bool lowercase = LowercaseCheckBox.IsChecked ?? false;
            bool digits = DigitsCheckBox.IsChecked ?? false;
            bool special = SpecialCharsCheckBox.IsChecked ?? false;

            // If nothing selected, use minimum set
            if (!uppercase && !lowercase && !digits && !special)
            {
                lowercase = true;
            }

            _generatedPassword = _passwordGenerator.GeneratePassword(length, uppercase, lowercase, digits, special);
            GeneratedPasswordBox.Text = _generatedPassword;
            LengthText.Text = length.ToString();
            UpdatePasswordStrength();
        }

        private void UpdatePasswordStrength()
        {
            int length = _generatedPassword.Length;
            int strength = 0;

            // Evaluate length
            if (length >= 8) strength += 20;
            if (length >= 12) strength += 20;
            if (length >= 16) strength += 10;

            // Evaluate character variety
            bool hasUpper = false;
            bool hasLower = false;
            bool hasDigit = false;
            bool hasSpecial = false;

            foreach (char c in _generatedPassword)
            {
                if (char.IsUpper(c)) hasUpper = true;
                else if (char.IsLower(c)) hasLower = true;
                else if (char.IsDigit(c)) hasDigit = true;
                else hasSpecial = true;
            }

            if (hasUpper) strength += 15;
            if (hasLower) strength += 15;
            if (hasDigit) strength += 15;
            if (hasSpecial) strength += 10;

            StrengthProgressBar.Value = strength;

            string strengthText;
            if (strength >= 80) strengthText = "Excellent";
            else if (strength >= 60) strengthText = "Good";
            else if (strength >= 40) strengthText = "Medium";
            else strengthText = "Weak";

            StrengthText.Text = $"{strengthText} ({strength}%)";
        }

        private void GenerateButton_Click(object sender, RoutedEventArgs e)
        {
            GeneratePassword();
        }

        private void CopyButton_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrEmpty(_generatedPassword))
            {
                Clipboard.SetText(_generatedPassword);
                MessageBox.Show("Password copied to clipboard", "Success",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = true;
            this.Close();
        }

        private void LengthSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (IsLoaded)
            {
                GeneratePassword();
            }
        }

        private void CheckBox_CheckedChanged(object sender, RoutedEventArgs e)
        {
            if (IsLoaded)
            {
                GeneratePassword();
            }
        }
    }
}