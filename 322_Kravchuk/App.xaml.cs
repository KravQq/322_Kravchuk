using System.Windows;
using _322_Kravchuk.Pages;

namespace _322_Kravchuk
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // Создаем главное окно
            MainWindow = new MainWindow();

            // Сразу открываем страницу авторизации
            (MainWindow as MainWindow)?.MainFrame.Navigate(new AuthPage());

            // Показываем окно
            MainWindow.Show();
        }
    }
}