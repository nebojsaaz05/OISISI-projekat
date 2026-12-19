using System;
using System.Globalization;
using System.Windows.Data;
using Sajam_knjiga.Core.Model;

namespace GUI.Converters
{
    public class StatusPosetiocaConverter: IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is StatusPosetioca status)
            {
                return status switch
                {
                    StatusPosetioca.R => "Redovan",
                    StatusPosetioca.V => "VIP",
                    _ => status.ToString()
                };
            }
            return string.Empty;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
