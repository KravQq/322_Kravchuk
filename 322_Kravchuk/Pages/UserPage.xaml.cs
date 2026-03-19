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
    public partial class UserPage : Page
    {
        private List<User> _allUsers;

        public UserPage()
        {
            InitializeComponent();
            LoadUsers();
        }

        private void LoadUsers()
        {
            try
            {
                using (var context = new PaymentDbContext())
                {
                    _allUsers = context.Users.ToList();
                    UpdateUsers();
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

        private void UpdateUsers()
        {
            if (_allUsers == null) return;

            IEnumerable<User> filteredUsers = _allUsers;

            string filterText = fioFilterTextBox.Text?.Trim().ToLower() ?? "";
            if (!string.IsNullOrWhiteSpace(filterText))
            {
                filteredUsers = filteredUsers.Where(u =>
                    u.FIO.ToLower().Contains(filterText));
            }

            if (onlyAdminCheckBox.IsChecked == true)
            {
                filteredUsers = filteredUsers.Where(u => u.Role == "Admin");
            }

            switch (sortComboBox.SelectedIndex)
            {
                case 0:
                    filteredUsers = filteredUsers.OrderBy(u => u.FIO);
                    break;
                case 1:
                    filteredUsers = filteredUsers.OrderByDescending(u => u.FIO);
                    break;
                case 2:
                    filteredUsers = filteredUsers
                        .OrderByDescending(u => u.Role == "Admin")
                        .ThenBy(u => u.FIO);
                    break;
                default:
                    filteredUsers = filteredUsers.OrderBy(u => u.FIO);
                    break;
            }

            UsersListView.ItemsSource = filteredUsers.ToList();
        }

        private void Filter_Changed(object sender, RoutedEventArgs e)
        {
            UpdateUsers();
        }

        private void ClearFilter_Click(object sender, RoutedEventArgs e)
        {
            fioFilterTextBox.Text = "";
            sortComboBox.SelectedIndex = 0;
            onlyAdminCheckBox.IsChecked = false;
        }

        private void UserPage_Loaded(object sender, RoutedEventArgs e)
        {
            LoadUsers();
        }
    }
}
