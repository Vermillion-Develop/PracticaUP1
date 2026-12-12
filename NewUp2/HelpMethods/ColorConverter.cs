using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Windows.Data;
using System.Windows.Media;

namespace NewUp2.HelpMethods
{
    internal class ColorConverter : IValueConverter
    {
        private SolidColorBrush brush = (SolidColorBrush) new BrushConverter().ConvertFromString("#FF8080");
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if(value is int count)
            {
                if (count <= 3) 
                {
                    return brush;
                }
            }
            return Brushes.Transparent;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
