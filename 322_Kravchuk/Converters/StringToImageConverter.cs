using System;
using System.Globalization;
using System.Windows.Data;

namespace _322_Kravchuk.Converters
{
    public class StringToImageConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            // Если путь пустой - возвращаем заглушку
            if (value == null || string.IsNullOrWhiteSpace(value.ToString()))
                return "/Images/default.png";

            return value.ToString();
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}