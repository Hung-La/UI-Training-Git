using ComboBox;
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

namespace ComboBox_IndexTest
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        List<HocSinh> hocSinhs;
        Index Index;
        public MainWindow()
        {
            InitializeComponent();
            hocSinhs = new List<HocSinh>()
            {
            new HocSinh() { Name = "HocSinh1", Age = 1 },
            new HocSinh() { Name = "HocSinh2", Age = 2 },
            new HocSinh() { Name = "HocSinh3", Age = 3 },
            };

            ComboBox_HocSinh.ItemsSource = hocSinhs;
            ComboBox_HocSinh.DisplayMemberPath = "Name";

            Index = new Index();
            Index.IndexChanged += Index_IndexChanged;

        }

        private void Index_IndexChanged(object? sender, EventArgs e)
        {
            Task.Run(() =>
            {
                Index_Change();
                TextBlock_Index.Text  = Index.index.ToString();
            });
            TextBlock_Index.Text = Index.index.ToString();
        }

        private void Button_Index_Click(object sender, RoutedEventArgs e)
        {
            Index.index = 0;
        }

        private async Task Index_Change()
        {
            for (int i = 0; i < hocSinhs.Count; i++)
            {
                this.Index.index = i;
                Task.Delay(1000).Wait();
            }

        }
    }

}
