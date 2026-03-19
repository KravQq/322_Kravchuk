using _322_Kravchuk.Data;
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
    public partial class PaymentsTabPage : Page
    {
        private List<Payment> _allPayments;

        public PaymentsTabPage()
        {
            InitializeComponent();
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            LoadFilters();
            LoadData();
        }

        private void LoadFilters()
        {
            try
            {
                using (var context = new PaymentDbContext())
                {
                    var users = context.Users.ToList();
                    users.Insert(0, new User { Id = 0, FIO = "Все пользователи" });
                    UserFilterComboBox.ItemsSource = users;
                    UserFilterComboBox.SelectedIndex = 0;

                    var categories = context.Categories.ToList();
                    categories.Insert(0, new Category { Id = 0, Name = "Все категории" });
                    CategoryFilterComboBox.ItemsSource = categories;
                    CategoryFilterComboBox.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки фильтров: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadData()
        {
            try
            {
                using (var context = new PaymentDbContext())
                {
                    _allPayments = context.Payments
                        .Include("User")
                        .Include("Category")
                        .ToList();

                    ApplyFilters();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ApplyFilters()
        {
            if (_allPayments == null) return;

            IEnumerable<Payment> filtered = _allPayments;

            string searchText = SearchTextBox.Text?.Trim().ToLower() ?? "";
            if (!string.IsNullOrWhiteSpace(searchText))
            {
                filtered = filtered.Where(p =>
                    p.Name.ToLower().Contains(searchText));
            }

            if (UserFilterComboBox.SelectedValue is int userId && userId > 0)
            {
                filtered = filtered.Where(p => p.UserId == userId);
            }

            if (CategoryFilterComboBox.SelectedValue is int categoryId && categoryId > 0)
            {
                filtered = filtered.Where(p => p.CategoryId == categoryId);
            }

            PaymentsDataGrid.ItemsSource = filtered.ToList();
        }

        private void Filter_Changed(object sender, RoutedEventArgs e)
        {
            ApplyFilters();
        }

        private void ClearFilter_Click(object sender, RoutedEventArgs e)
        {
            SearchTextBox.Text = "";
            UserFilterComboBox.SelectedIndex = 0;
            CategoryFilterComboBox.SelectedIndex = 0;
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new AddPaymentPage(null));
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            if (button?.Tag is int paymentId)
            {
                using (var context = new PaymentDbContext())
                {
                    var payment = context.Payments.Find(paymentId);
                    if (payment != null)
                    {
                        NavigationService?.Navigate(new AddPaymentPage(payment));
                    }
                }
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (PaymentsDataGrid.SelectedItem is Payment selectedPayment)
            {
                var result = MessageBox.Show($"Удалить платеж '{selectedPayment.Name}'?",
                                           "Подтверждение",
                                           MessageBoxButton.YesNo,
                                           MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        using (var context = new PaymentDbContext())
                        {
                            var payment = context.Payments.Find(selectedPayment.Id);
                            if (payment != null)
                            {
                                context.Payments.Remove(payment);
                                context.SaveChanges();
                                LoadData();
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка удаления: {ex.Message}", "Ошибка",
                                      MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите платеж для удаления", "Информация",
                              MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            LoadFilters();
            LoadData();
        }
    }
}