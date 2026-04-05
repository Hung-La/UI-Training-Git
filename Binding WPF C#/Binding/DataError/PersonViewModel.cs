using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataError
{
    public class PersonViewModel : IDataErrorInfo, INotifyPropertyChanged
    {
        private string _name;
        private int _age;


        public string Name
        {
            get => _name;
            set { _name = value; OnPropertyChanged(nameof(Name)); }
        }

        public int Age
        {
            get => _age;
            set { _age = value; OnPropertyChanged(nameof(Age)); }
        }

        //IDataErrorInfo implementation
        public string this[string columnName]
        {
            get
            {
                if (columnName == nameof(Name))
                {
                    if (string.IsNullOrWhiteSpace(Name))
                        return "Name is required.";
                }
                if (columnName == nameof(Age))
                {
                    if (Age < 0 || Age > 120)
                        return "Age must be between 0 and 120.";
                }
                return null;
            }
        }

        public string Error => null;

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propName)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
    }
}
