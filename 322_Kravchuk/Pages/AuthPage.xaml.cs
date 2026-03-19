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
    /// <summary>
    /// Логика взаимодействия для AuthPage.xaml
    /// </summary>
    public partial class AuthPage : Page
    {
        private int failedAttempts = 0;
        private Random random = new Random();

        public AuthPage()
        {
            InitializeComponent();
        }

        private void CaptchaSwitch()
        {
            bool isAuthVisible = AuthStackPanel.Visibility == Visibility.Visible;

            AuthStackPanel.Visibility = isAuthVisible ? Visibility.Collapsed : Visibility.Visible;
            CaptchaStackPanel.Visibility = isAuthVisible ? Visibility.Visible : Visibility.Collapsed;

            if (CaptchaStackPanel.Visibility == Visibility.Visible)
            {
                CaptchaChange();
                captchaInput.Clear();
                CaptchaErrorTextBlock.Visibility = Visibility.Collapsed;
            }
        }

        private void CaptchaChange()
        {
            const string chars = "ABCDEFGHJKLMNPQRSTUVWXYZabcdefghijkmnpqrstuvwxyz23456789";
            StringBuilder result = new StringBuilder(6);

            for (int i = 0; i < 6; i++)
            {
                result.Append(chars[random.Next(chars.Length)]);
            }

            captcha.Text = result.ToString();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            ErrorTextBlock.Visibility = Visibility.Collapsed;

            if (string.IsNullOrWhiteSpace(LoginTextBox.Text) ||
                PasswordBox.SecurePassword.Length == 0)
            {
                ShowError("Заполните логин и пароль!");
                return;
            }

            string login = LoginTextBox.Text.Trim();
            string password = PasswordBox.Password;
            string hashedPassword = PasswordHelper.GetHash(password);

            try
            {
                using (var context = new PaymentDbContext())
                {
                    var user = context.Users
                        .FirstOrDefault(u => u.Login == login && u.Password == hashedPassword);

                    if (user != null)
                    {
                        failedAttempts = 0;
                        MessageBox.Show($"Добро пожаловать, {user.FIO}!",
                                      "Успешный вход",
                                      MessageBoxButton.OK,
                                      MessageBoxImage.Information);

                        if (user.Role == "Admin")
                            NavigationService?.Navigate(new AdminPage());
                        else
                            NavigationService?.Navigate(new UserPage());
                    }
                    else
                    {
                        failedAttempts++;
                        ShowError("Неверный логин или пароль!");

                        if (failedAttempts >= 3)
                        {
                            CaptchaSwitch();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowError($"Ошибка подключения к базе: {ex.Message}");
            }
        }

        private void SubmitCaptcha_Click(object sender, RoutedEventArgs e)
        {
            CaptchaErrorTextBlock.Visibility = Visibility.Collapsed;

            if (string.IsNullOrWhiteSpace(captchaInput.Text))
            {
                CaptchaErrorTextBlock.Text = "Введите код с картинки!";
                CaptchaErrorTextBlock.Visibility = Visibility.Visible;
                return;
            }

            if (captchaInput.Text.Trim().ToUpper() == captcha.Text.ToUpper())
            {
                failedAttempts = 0;
                CaptchaSwitch();
                LoginTextBox.Clear();
                PasswordBox.Clear();
                ErrorTextBlock.Visibility = Visibility.Collapsed;
            }
            else
            {
                CaptchaChange();
                captchaInput.Clear();
                CaptchaErrorTextBlock.Text = "Неверный код! Попробуйте снова.";
                CaptchaErrorTextBlock.Visibility = Visibility.Visible;
            }
        }

        private void RefreshCaptcha_Click(object sender, RoutedEventArgs e)
        {
            CaptchaChange();
            captchaInput.Clear();
            CaptchaErrorTextBlock.Visibility = Visibility.Collapsed;
        }

        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new RegPage());
        }

        private void ChangePasswordButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new ChangePassPage());
        }

        private void ShowError(string message)
        {
            ErrorTextBlock.Text = message;
            ErrorTextBlock.Visibility = Visibility.Visible;
        }
    }
}