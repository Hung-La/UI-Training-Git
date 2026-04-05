using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgeValidationRule
{
    public class AgeViewModel
    {
        private int _age;
        public int Age
        {
            get => _age;
            set
            {
                if (value < 0 || value > 120)
                    throw new Exception("Age must be between 0 and 120.");
                _age = value;
            }
        }
    }
}
