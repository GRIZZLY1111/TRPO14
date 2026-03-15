using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace TRPO12.ValidationRules
{
    class DataValidation : ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            if (value == null || value == DependencyProperty.UnsetValue)
            {
                return new ValidationResult(false, "Выберите дату");
            }
            DateTime selectedDate = Convert.ToDateTime(value);
            if (selectedDate > DateTime.Now)
            {
                return new ValidationResult(false, "Дата не может быть в будущем");
            }
            if (selectedDate.Year < 1908)
            {
                return new ValidationResult(false, "Недопустимый год");
            }

            return ValidationResult.ValidResult;
        }
    }
}
