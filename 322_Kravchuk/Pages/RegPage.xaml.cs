using _322_Kravchuk.Data;
using _322_Kravchuk.Helpers;
using _322_Kravchuk.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace _322_Kravchuk.Pages
{
    public partial class RegPage : Page
    {
        public RegPage()
        {
            InitializeComponent();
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

        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            ErrorTextBlock.Visibility = Visibility.Collapsed;

            if (string.IsNullOrWhiteSpace(LoginTextBox.Text) ||
                PasswordBox.Password.Length == 0 ||
                ConfirmPasswordBox.Password.Length == 0 ||
                string.IsNullOrWhiteSpace(FIOTextBox.Text))
            {
                ShowError("Все поля должны быть заполнены!");
                return;
            }

            string login = LoginTextBox.Text.Trim();
            string password = PasswordBox.Password;
            string confirmPassword = ConfirmPasswordBox.Password;
            string fio = FIOTextBox.Text.Trim();

            if (password != confirmPassword)
            {
                ShowError("Пароли не совпадают!");
                return;
            }

            if (!IsPasswordValid(password, out string passwordError))
            {
                ShowError(passwordError);
                return;
            }

            try
            {
                using (var context = new PaymentDbContext())
                {
                    var existingUser = context.Users.FirstOrDefault(u => u.Login == login);
                    if (existingUser != null)
                    {
                        ShowError("Пользователь с таким логином уже существует!");
                        return;
                    }

                    var newUser = new User
                    {
                        Login = login,
                        Password = PasswordHelper.GetHash(password),
                        FIO = fio,
                        Role = (RoleComboBox.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "User",
                        Photo = null
                    };

                    context.Users.Add(newUser);
                    context.SaveChanges();

                    MessageBox.Show($"Пользователь {fio} успешно зарегистрирован!",
                                  "Регистрация",
                                  MessageBoxButton.OK,
                                  MessageBoxImage.Information);

                    NavigationService?.Navigate(new AuthPage());
                }
            }
            catch (Exception ex)
            {
                ShowError($"Ошибка при регистрации: {ex.Message}");
            }
        }

        private void BackToLoginButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new AuthPage());
        }

        private void ShowError(string message)
        {
            ErrorTextBlock.Text = message;
            ErrorTextBlock.Visibility = Visibility.Visible;
        }
    }
}
