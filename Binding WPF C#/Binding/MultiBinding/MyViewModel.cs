using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MultiBinding
{
    public class MyViewModel : INotifyPropertyChanged
    {
        private bool _isStep1Passed;
        private bool _isStep2Passed;

        public bool IsStep1Passed
        {
            get => _isStep1Passed;
            set { _isStep1Passed = value; OnPropertyChanged(nameof(IsStep1Passed)); }
        }

        public bool IsStep2Passed
        {
            get => _isStep2Passed;
            set { _isStep2Passed = value; OnPropertyChanged(nameof(IsStep2Passed)); }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string name)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
