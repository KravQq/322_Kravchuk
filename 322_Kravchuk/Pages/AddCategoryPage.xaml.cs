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
    public partial class AddCategoryPage : Page
    {
        private Category _currentCategory;
        private bool _isEditMode;

        public AddCategoryPage(Category category = null)
        {
            InitializeComponent();
            _currentCategory = category;
            _isEditMode = category != null;

            if (_isEditMode)
            {
                TitleTextBlock.Text = "Редактирование категории";
                NameTextBox.Text = _currentCategory.Name;
            }
            else
            {
                TitleTextBlock.Text = "Добавление категории";
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            ErrorTextBlock.Visibility = Visibility.Collapsed;

            if (string.IsNullOrWhiteSpace(NameTextBox.Text))
            {
                ShowError("Введите название категории!");
                return;
            }

            try
            {
                using (var context = new PaymentDbContext())
                {
                    var existingCategory = context.Categories
                        .FirstOrDefault(c => c.Name == NameTextBox.Text.Trim());

                    if (existingCategory != null &&
                        (!_isEditMode || existingCategory.Id != _currentCategory.Id))
                    {
                        ShowError("Категория с таким названием уже существует!");
                        return;
                    }

                    if (_isEditMode)
                    {
                        var category = context.Categories.Find(_currentCategory.Id);
                        if (category != null)
                        {
                            category.Name = NameTextBox.Text.Trim();
                            context.SaveChanges();
                        }
                    }
                    else
                    {
                        var newCategory = new Category
                        {
                            Name = NameTextBox.Text.Trim()
                        };
                        context.Categories.Add(newCategory);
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

        private void ShowError(string message)
        {
            ErrorTextBlock.Text = message;
            ErrorTextBlock.Visibility = Visibility.Visible;
        }
    }
}
