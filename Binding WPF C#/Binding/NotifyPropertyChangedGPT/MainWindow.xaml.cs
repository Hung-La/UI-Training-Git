using System.ComponentModel;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace NotifyPropertyChangedGPT
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {

        Status Status;
        public MainWindow()
        {
            InitializeComponent();

            Status = new Status();
            this.DataContext = Status;

        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            Dispatcher.Invoke(new Action(() =>
            {
                Thread.Sleep(1000);
                Status.triggerupdate("Đã cập nhật");

                Thread.Sleep(1000);
                Status.triggerupdate("Đã cập nhật 1 lần nữa");
            }));

            }
    }
}