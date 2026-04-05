using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace NotifyPropertychangedTest2
{
    public class Status : INotifyPropertyChanged
    {
        private string _info;
        public string Info
        {
            get => _info;
            set
            {
                if (_info != value)
                {
                    _info = value;
                    OnPropertyChanged(nameof(Info));
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string name )
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }

        public void SimulateChange(string test)
        {
            Info = test;
        }

        public Status() { }
        public Status(bool info)
        {
            Task.Run(() =>
            {
                while (info)
                {
                    Random r = new Random();
                    Info = r.Next(1, 100).ToString();
                    Debug.WriteLine($"Name : {Info}");
                    Thread.Sleep(500);
                }
            });
        }
    }
}
