using System;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;

namespace UserRegistrationApp
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            RegisterEvents();
        }

        private void RegisterEvents()
        {
            FullNameTextBox.TextChanged += ValidateForm;
            EmailTextBox.TextChanged += ValidateForm;
            PasswordBox.PasswordChanged += ValidateForm;
            ConfirmPasswordBox.PasswordChanged += ValidateForm;
            AgeTextBox.TextChanged += ValidateForm;
            GenderComboBox.SelectionChanged += ValidateForm;
        }

        private void ValidateForm(object sender, EventArgs e)
        {
            bool isValid = true;

            // Full Name
            if (string.IsNullOrWhiteSpace(FullNameTextBox.Text))
            {
                FullNameError.Text = "Full Name is required.";
                isValid = false;
            }
            else
            {
                FullNameError.Text = "";
            }

            // Email
            if (!Regex.IsMatch(EmailTextBox.Text, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                EmailError.Text = "Invalid email format.";
                isValid = false;
            }
            else
            {
                EmailError.Text = "";
            }

            // Password
            if (PasswordBox.Password.Length < 6)
            {
                PasswordError.Text = "Password must be at least 6 characters.";
                isValid = false;
            }
            else
            {
                PasswordError.Text = "";
            }

            // Confirm Password
            if (ConfirmPasswordBox.Password != PasswordBox.Password)
            {
                ConfirmPasswordError.Text = "Passwords do not match.";
                isValid = false;
            }
            else
            {
                ConfirmPasswordError.Text = "";
            }

            // Age
            if (!int.TryParse(AgeTextBox.Text, out int age) || age < 18)
            {
                AgeError.Text = "You must be at least 18 years old.";
                isValid = false;
            }
            else
            {
                AgeError.Text = "";
            }

            // Gender
            if (GenderComboBox.SelectedItem == null)
            {
                GenderError.Text = "Please select a gender.";
                isValid = false;
            }
            else
            {
                GenderError.Text = "";
            }

            RegisterButton.IsEnabled = isValid;
        }

        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            string fullName = FullNameTextBox.Text;
            string email = EmailTextBox.Text;
            string age = AgeTextBox.Text;
            string gender = ((ComboBoxItem)GenderComboBox.SelectedItem).Content.ToString();

            MessageBox.Show(
                $"Registration Successful!\n\nName: {fullName}\nEmail: {email}\nAge: {age}\nGender: {gender}",
                "Success", MessageBoxButton.OK, MessageBoxImage.Information
            );

            ClearForm();
        }

        private void ClearButton_Click(object sender, RoutedEventArgs e)
        {
            ClearForm();
        }

        private void ClearForm()
        {
            FullNameTextBox.Text = "";
            EmailTextBox.Text = "";
            PasswordBox.Password = "";
            ConfirmPasswordBox.Password = "";
            AgeTextBox.Text = "";
            GenderComboBox.SelectedItem = null;

            FullNameError.Text = "";
            EmailError.Text = "";
            PasswordError.Text = "";
            ConfirmPasswordError.Text = "";
            AgeError.Text = "";
            GenderError.Text = "";

            RegisterButton.IsEnabled = false;
        }
    }
}