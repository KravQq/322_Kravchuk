using _322_Kravchuk.Data;
using _322_Kravchuk.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace _322_Kravchuk.Pages
{
    public partial class DiagrammPage : Page
    {
        public DiagrammPage()
        {
            InitializeComponent();
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            LoadUsers();
            LoadChartTypes();
        }

        private void LoadUsers()
        {
            try
            {
                using (var context = new PaymentDbContext())
                {
                    var users = context.Users.ToList();
                    users.Insert(0, new User { Id = 0, FIO = "Все пользователи" });
                    UserComboBox.ItemsSource = users;
                    UserComboBox.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки пользователей: {ex.Message}",
                              "Ошибка",
                              MessageBoxButton.OK,
                              MessageBoxImage.Error);
            }
        }

        private void LoadChartTypes()
        {
            var chartTypes = new List<string>
            {
                "Столбчатая", "Круговая", "Линейная"
            };

            ChartTypeComboBox.ItemsSource = chartTypes;
            ChartTypeComboBox.SelectedIndex = 0;
        }

        private void ComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // Здесь будет обновление диаграммы
        }

        private void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            // Здесь будет обновление диаграммы
        }
    }
}