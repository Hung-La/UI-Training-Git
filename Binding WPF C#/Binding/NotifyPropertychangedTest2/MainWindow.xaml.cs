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

namespace NotifyPropertychangedTest2
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private Status status;

        public MainWindow()
        {
            InitializeComponent();

            // Tạo instance lớp riêng và gán làm DataContext
            status = new Status();
            this.DataContext = status;
            
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            //Dispatcher.BeginInvoke(new Action(() =>
            //{
                status.SimulateChange("Đã cập nhật"); // Gọi hàm để đổi dữ liệu

                //Thread.Sleep(5000);

                //status.SimulateChange("Đã cập nhật thêm 1 lần");
            //}));

        }

        private void Button2_Click(object sender, RoutedEventArgs e)
        {
            status = new Status(true);
            this.DataContext = status;
        }
    }
}