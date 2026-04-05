using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace AgeValidationRule
{
    public class AgeValidationRuleTest : ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            if (int.TryParse(value?.ToString(), out int age))
            {
                if (age >= 0 && age <= 120)
                    return ValidationResult.ValidResult;
                return new ValidationResult(false, "Age must be between 0 and 120.");
            }
            return new ValidationResult(false, "Invalid number.");
        }
    }
}
