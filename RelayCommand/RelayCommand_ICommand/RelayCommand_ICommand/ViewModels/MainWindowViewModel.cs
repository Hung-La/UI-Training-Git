using MUXTester.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace RelayCommand_ICommand.ViewModels
{
    public class MainWindowViewModel : BaseViewModel
    {
        public ICommand PressButton { get; set; }

        public ICommand LoadedWindow { get; set; }

        public Window MainWindow { get; set; }
        public bool IsChecked { get => _IsChecked; set { _IsChecked = value; OnPropertyChanged(); } }

        private bool _IsChecked;

        public MainWindowViewModel()
        {

            PressButton = new RelayCommand<object>((p) =>
            {
                if (MainWindow == p as Window)
                {
                    if (IsChecked) { return true; }
                    else { return false; }
                }
                else { return false; }

            }, (p) =>
            {
                MessageBox.Show("Operation process");
            });
        }
    }
}
