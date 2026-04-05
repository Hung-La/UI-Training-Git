using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace DependencyProperty_UserControl
{
    public class MainWindowViewModel : BaseViewModel
    {
        public ICommand JoinGame {  get;  }

        public MainWindowViewModel() 
        {
            JoinGame = new RelayCommand<Window>((p) =>
            {
                return true;
            }, (p) =>
            {
                MessageBox.Show("Successfully join the game");
            });
        }
    }
}
