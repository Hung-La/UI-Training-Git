using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace ValueConverter
{
    internal class NotifyChanged : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        public void OnPropertyChanged([CallerMemberName] string propertyname = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyname));
        }

        private string _TextTest;
        public string TextTest
        {
            get => _TextTest;
            set
            {
                _TextTest = value;
                OnPropertyChanged();
            }
        }

        private string _TestText2;

        public string TestText2
        {
            get => _TestText2;
            set { _TestText2 = value; OnPropertyChanged(); }
        }
    }
}
