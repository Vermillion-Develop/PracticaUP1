using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media.Imaging;

namespace NewUp2.HelpMethods
{
    internal class ImagesConverter : IValueConverter
    {
        object IValueConverter.Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if(value is string path && !string.IsNullOrWhiteSpace(path))
            {
                try
                {
                    BitmapImage img = new BitmapImage();
                    img.BeginInit();

                    img.UriSource = new Uri(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "..", "Images", path));

                    img.EndInit();
                    return img;
                }
                catch
                {
                    return null;
                }
            }
            return null;
        }

        object IValueConverter.ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
