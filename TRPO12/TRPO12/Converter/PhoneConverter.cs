using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace TRPO12.Converter
{
    public class PhoneConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter,
        CultureInfo culture)
        {
            string phone = (value ?? "").ToString().Trim();
            string[] phones;
            int i = 0;
            if (phone.StartsWith("+7"))
            {
                phone = phone.Insert(2, " (");
                phone = phone.Insert(7, ") ");
                phone = phone.Insert(12, " ");
                phone = phone.Insert(15, " ");
            }
            else if (phone.StartsWith("8"))
            {

                phone = phone.Insert(1, " (");
                phone = phone.Insert(6, ") ");
                phone = phone.Insert(11, " ");
                phone = phone.Insert(14, " ");
            }
            return phone;
        }
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
