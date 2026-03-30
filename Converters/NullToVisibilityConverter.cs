using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media.Imaging;

namespace fitness_manager.Converters
{
    // null → Visibility (null = Collapsed)
    public class NullToVisibilityConverter : IValueConverter
    {
        /*public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            bool invert = parameter is string s && s == "invert";
            bool isNull = value == null;
            return (isNull ^ invert) ? Visibility.Collapsed : Visibility.Visible;
        }
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => Binding.DoNothing;
        */

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            // value == null → Collapsed; value != null → Visible
            bool isNotNull = value != null &&
                             !(value is string s && string.IsNullOrWhiteSpace(s));

            if (parameter as string == "invert") isNotNull = !isNotNull;
            return isNotNull ? Visibility.Visible : Visibility.Collapsed;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }
}
