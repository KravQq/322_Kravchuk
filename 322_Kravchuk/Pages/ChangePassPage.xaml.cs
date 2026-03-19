using _322_Kravchuk.Data;
using _322_Kravchuk.Helpers;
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
    public partial class ChangePassPage : Page
    {
        public ChangePassPage()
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

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            ErrorTextBlock.Visibility = Visibility.Collapsed;
            SuccessTextBlock.Visibility = Visibility.Collapsed;

            if (string.IsNullOrWhiteSpace(LoginTextBox.Text))
            {
                ShowError("Введите логин!");
                return;
            }

            if (CurrentPasswordBox.Password.Length == 0)
            {
                ShowError("Введите текущий пароль!");
                return;
            }

            if (NewPasswordBox.Password.Length == 0)
            {
                ShowError("Введите новый пароль!");
                return;
            }

            if (ConfirmPasswordBox.Password.Length == 0)
            {
                ShowError("Подтвердите новый пароль!");
                return;
            }

            string login = LoginTextBox.Text.Trim();
            string currentPassword = CurrentPasswordBox.Password;
            string newPassword = NewPasswordBox.Password;
            string confirmPassword = ConfirmPasswordBox.Password;

            if (newPassword != confirmPassword)
            {
                ShowError("Новый пароль и подтверждение не совпадают!");
                return;
            }

            if (newPassword == currentPassword)
            {
                ShowError("Новый пароль должен отличаться от текущего!");
                return;
            }

            if (!IsPasswordValid(newPassword, out string passwordError))
            {
                ShowError(passwordError);
                return;
            }

            try
            {
                using (var context = new PaymentDbContext())
                {
                    string currentPasswordHash = PasswordHelper.GetHash(currentPassword);

                    var user = context.Users
                        .FirstOrDefault(u => u.Login == login &&
                                           u.Password == currentPasswordHash);

                    if (user == null)
                    {
                        ShowError("Неверный логин или текущий пароль!");
                        return;
                    }

                    user.Password = PasswordHelper.GetHash(newPassword);
                    context.SaveChanges();

                    SuccessTextBlock.Text = "Пароль успешно изменен! Через 2 секунды вы будете перенаправлены на страницу входа.";
                    SuccessTextBlock.Visibility = Visibility.Visible;

                    CurrentPasswordBox.Clear();
                    NewPasswordBox.Clear();
                    ConfirmPasswordBox.Clear();

                    var timer = new System.Windows.Threading.DispatcherTimer();
                    timer.Interval = TimeSpan.FromSeconds(2);
                    timer.Tick += (s, args) =>
                    {
                        timer.Stop();
                        NavigationService?.Navigate(new AuthPage());
                    };
                    timer.Start();
                }
            }
            catch (Exception ex)
            {
                ShowError($"Ошибка при смене пароля: {ex.Message}");
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.GoBack();
        }

        private void ShowError(string message)
        {
            ErrorTextBlock.Text = message;
            ErrorTextBlock.Visibility = Visibility.Visible;
        }
    }
}
