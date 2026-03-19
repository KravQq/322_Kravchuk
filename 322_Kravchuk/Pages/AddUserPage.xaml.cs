using _322_Kravchuk.Data;
using _322_Kravchuk.Helpers;
using _322_Kravchuk.Models;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace _322_Kravchuk.Pages
{
    public partial class AddUserPage : Page
    {
        private User _currentUser;
        private bool _isEditMode;

        public AddUserPage(User user = null)
        {
            InitializeComponent();
            _currentUser = user;
            _isEditMode = user != null;

            if (_isEditMode)
            {
                TitleTextBlock.Text = "Редактирование пользователя";
                PasswordLabel.Visibility = Visibility.Collapsed;
                PasswordBox.Visibility = Visibility.Collapsed;
                ConfirmPasswordLabel.Visibility = Visibility.Collapsed;
                ConfirmPasswordBox.Visibility = Visibility.Collapsed;

                LoginTextBox.Text = _currentUser.Login;
                FIOTextBox.Text = _currentUser.FIO;
                PhotoTextBox.Text = _currentUser.Photo;

                foreach (ComboBoxItem item in RoleComboBox.Items)
                {
                    if (item.Content.ToString() == _currentUser.Role)
                    {
                        RoleComboBox.SelectedItem = item;
                        break;
                    }
                }
            }
            else
            {
                TitleTextBlock.Text = "Добавление нового пользователя";
            }
        }

        private bool IsPasswordValid(string password, out string errorMessage)
        {
            errorMessage = "";

            if (password.Length < 6)
            {
                errorMessage = "Пароль должен содержать минимум 6 символов";
                return false;
            }

            bool hasDigit = false;
            bool hasLatin = false;

            foreach (char c in password)
            {
                if (char.IsDigit(c))
                    hasDigit = true;
                else if ((c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z'))
                    hasLatin = true;
                else
                {
                    errorMessage = "Пароль должен содержать только латинские буквы и цифры";
                    return false;
                }
            }

            if (!hasDigit)
            {
                errorMessage = "Пароль должен содержать хотя бы одну цифру";
                return false;
            }

            if (!hasLatin)
            {
                errorMessage = "Пароль должен содержать хотя бы одну латинскую букву";
                return false;
            }

            return true;
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            ErrorTextBlock.Visibility = Visibility.Collapsed;

            if (string.IsNullOrWhiteSpace(LoginTextBox.Text))
            {
                ShowError("Введите логин!");
                return;
            }

            if (string.IsNullOrWhiteSpace(FIOTextBox.Text))
            {
                ShowError("Введите ФИО!");
                return;
            }

            if (!_isEditMode)
            {
                if (PasswordBox.Password.Length == 0)
                {
                    ShowError("Введите пароль!");
                    return;
                }

                if (PasswordBox.Password != ConfirmPasswordBox.Password)
                {
                    ShowError("Пароли не совпадают!");
                    return;
                }

                if (!IsPasswordValid(PasswordBox.Password, out string passwordError))
                {
                    ShowError(passwordError);
                    return;
                }
            }

            try
            {
                using (var context = new PaymentDbContext())
                {
                    var existingUser = context.Users
                        .FirstOrDefault(u => u.Login == LoginTextBox.Text.Trim());

                    if (existingUser != null &&
                        (!_isEditMode || existingUser.Id != _currentUser.Id))
                    {
                        ShowError("Пользователь с таким логином уже существует!");
                        return;
                    }

                    if (_isEditMode)
                    {
                        var user = context.Users.Find(_currentUser.Id);
                        if (user != null)
                        {
                            user.Login = LoginTextBox.Text.Trim();
                            user.FIO = FIOTextBox.Text.Trim();
                            user.Role = (RoleComboBox.SelectedItem as ComboBoxItem)?.Content.ToString();
                            user.Photo = string.IsNullOrWhiteSpace(PhotoTextBox.Text) ? null : PhotoTextBox.Text.Trim();

                            context.SaveChanges();
                        }
                    }
                    else
                    {
                        var newUser = new User
                        {
                            Login = LoginTextBox.Text.Trim(),
                            Password = PasswordHelper.GetHash(PasswordBox.Password),
                            FIO = FIOTextBox.Text.Trim(),
                            Role = (RoleComboBox.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "User",
                            Photo = string.IsNullOrWhiteSpace(PhotoTextBox.Text) ? null : PhotoTextBox.Text.Trim()
                        };

                        context.Users.Add(newUser);
                        context.SaveChanges();
                    }

                    if (NavigationService != null && NavigationService.CanGoBack)
                    {
                        NavigationService.GoBack();
                    }
                }
            }
            catch (Exception ex)
            {
                ShowError($"Ошибка сохранения: {ex.Message}");
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            if (NavigationService != null && NavigationService.CanGoBack)
            {
                NavigationService.GoBack();
            }
        }

        private void ShowError(string message)
        {
            ErrorTextBlock.Text = message;
            ErrorTextBlock.Visibility = Visibility.Visible;
        }
    }
}