using _322_Kravchuk.Data;
using _322_Kravchuk.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace _322_Kravchuk.Pages
{

    public partial class AddPaymentPage : Page
    {
        private Payment _currentPayment;
        private bool _isEditMode;

        public AddPaymentPage(Payment payment = null)
        {
            InitializeComponent();
            _currentPayment = payment;
            _isEditMode = payment != null;

            if (_isEditMode)
            {
                TitleTextBlock.Text = "Редактирование платежа";
            }
            else
            {
                TitleTextBlock.Text = "Добавление платежа";
                DatePicker.SelectedDate = DateTime.Today;
            }
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            LoadComboBoxes();

            if (_isEditMode)
            {
                UserComboBox.SelectedValue = _currentPayment.UserId;
                CategoryComboBox.SelectedValue = _currentPayment.CategoryId;
                DatePicker.SelectedDate = _currentPayment.Date;
                NameTextBox.Text = _currentPayment.Name;
                NumTextBox.Text = _currentPayment.Num.ToString();
                PriceTextBox.Text = _currentPayment.Price.ToString();
            }
        }

        private void LoadComboBoxes()
        {
            try
            {
                using (var context = new PaymentDbContext())
                {
                    UserComboBox.ItemsSource = context.Users.ToList();
                    CategoryComboBox.ItemsSource = context.Categories.ToList();
                }
            }
            catch (Exception ex)
            {
                ShowError($"Ошибка загрузки данных: {ex.Message}");
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            ErrorTextBlock.Visibility = Visibility.Collapsed;

            if (UserComboBox.SelectedValue == null)
            {
                ShowError("Выберите пользователя!");
                return;
            }

            if (CategoryComboBox.SelectedValue == null)
            {
                ShowError("Выберите категорию!");
                return;
            }

            if (DatePicker.SelectedDate == null)
            {
                ShowError("Выберите дату!");
                return;
            }

            if (string.IsNullOrWhiteSpace(NameTextBox.Text))
            {
                ShowError("Введите название платежа!");
                return;
            }

            if (!int.TryParse(NumTextBox.Text, out int num) || num <= 0)
            {
                ShowError("Введите корректное количество (целое положительное число)!");
                return;
            }

            if (!decimal.TryParse(PriceTextBox.Text, out decimal price) || price <= 0)
            {
                ShowError("Введите корректную цену (положительное число)!");
                return;
            }

            try
            {
                using (var context = new PaymentDbContext())
                {
                    if (_isEditMode)
                    {
                        var payment = context.Payments.Find(_currentPayment.Id);
                        if (payment != null)
                        {
                            payment.UserId = (int)UserComboBox.SelectedValue;
                            payment.CategoryId = (int)CategoryComboBox.SelectedValue;
                            payment.Date = DatePicker.SelectedDate.Value;
                            payment.Name = NameTextBox.Text.Trim();
                            payment.Num = num;
                            payment.Price = price;

                            context.SaveChanges();
                        }
                    }
                    else
                    {
                        var newPayment = new Payment
                        {
                            UserId = (int)UserComboBox.SelectedValue,
                            CategoryId = (int)CategoryComboBox.SelectedValue,
                            Date = DatePicker.SelectedDate.Value,
                            Name = NameTextBox.Text.Trim(),
                            Num = num,
                            Price = price
                        };

                        context.Payments.Add(newPayment);
                        context.SaveChanges();
                    }

                    NavigationService.GoBack();
                }
            }
            catch (Exception ex)
            {
                ShowError($"Ошибка сохранения: {ex.Message}");
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

        private void NumberValidationTextBox(object sender, System.Windows.Input.TextCompositionEventArgs e)
        {
            Regex regex = new Regex("[^0-9]+");
            e.Handled = regex.IsMatch(e.Text);
        }

        private void DecimalValidationTextBox(object sender, System.Windows.Input.TextCompositionEventArgs e)
        {
            Regex regex = new Regex("[^0-9,]+");
            e.Handled = regex.IsMatch(e.Text);
        }

        private void ShowError(string message)
        {
            ErrorTextBlock.Text = message;
            ErrorTextBlock.Visibility = Visibility.Visible;
        }
    }
}
