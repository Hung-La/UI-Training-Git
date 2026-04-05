using ComboBox;
using ComboBox_IndexTest;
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

namespace ComboBox_IndexTest2
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        List<HocSinh> hocSinhs;
        Index_Test Index_Test;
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

            Index_Test = new Index_Test();
            Index_Test.IndexChanged += Index_Test_IndexChanged;
            
        }

        private void Index_Test_IndexChanged(object? sender, EventArgs e)
        {
            TextBlock_Index.Text = "EventHandler Activate";
        }

        private void Button_Index_Click(object sender, RoutedEventArgs e)
        {
            Index_Test.Index_Change(this, EventArgs.Empty);
        }
    }
}