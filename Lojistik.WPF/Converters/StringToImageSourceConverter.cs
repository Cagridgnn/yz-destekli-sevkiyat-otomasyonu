using System;
using System.Globalization;
using System.IO;
using System.Windows.Data;
using System.Windows.Media.Imaging;

namespace Lojistik.WPF.Converters
{
    public class StringToImageSourceConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var path = value as string;

            if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
            {
                // Varsayılan resmi döndür (Project Resource)
                return new BitmapImage(new Uri("pack://application:,,,/Lojistik.WPF;component/Images/default_taxi.png"));
            }

            try
            {
                var bitmap = new BitmapImage();
                bitmap.BeginInit();
                bitmap.CacheOption = BitmapCacheOption.OnLoad;
                bitmap.UriSource = new Uri(path);
                bitmap.EndInit();
                return bitmap;
            }
            catch
            {
                // Hata durumunda varsayılan resim
                return new BitmapImage(new Uri("pack://application:,,,/Lojistik.WPF;component/Images/default_taxi.png"));
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
