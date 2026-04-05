using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Xml.Linq;

namespace NotifyPropertyChangedGPT
{
    internal class Status : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged(string name)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }

        private string _myStatus;
        public string MyStatus
        {
            get => _myStatus;
            set
            {
                if (_myStatus != value)
                {
                    _myStatus = value;
                    OnPropertyChanged(nameof(MyStatus));
                }
            }
        }

        public string A { get => a; set { a = value; triggerupdate(value); } }

        private string a = "ko cập nhật";
        public Status() 
        {
            //Task.Run(() =>
            //{
            //    while (true)
            //    {
            //        Random r = new Random();
            //        MyStatus = r.Next(1, 100).ToString();
            //        Debug.WriteLine($"Name : {MyStatus}");
            //        Thread.Sleep(500);
            //    }
            //});

            MyStatus = a;
           
        }
        
        public void triggerupdate( string A)
        {
            Application.Current.Dispatcher.Invoke(() =>
            {
                MyStatus = A;
            });
        }
    }
}
