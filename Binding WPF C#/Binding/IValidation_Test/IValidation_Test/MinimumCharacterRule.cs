using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace IValidation_Test
{
    public class MinimumCharacterRule : ValidationRule
    {
        public int MinimumCharacter { get; set; }

        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            var charstring = value as string;

            if (charstring.Length < MinimumCharacter)
            {
                return new ValidationResult(false, $"UserName at least {MinimumCharacter} characters");
            }
            return new ValidationResult(true, null);
        }
    }
}
