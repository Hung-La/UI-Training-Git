using System.Collections.ObjectModel;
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

namespace IValueConverter_Test
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        ObservableCollection<string> Sourcelist;
        public MainWindow()
        {
            InitializeComponent();

            Sourcelist = new ObservableCollection<string>();
            ComboBox_Source.ItemsSource = Sourcelist;

            Sourcelist.Add("Higher than (>)");
            Sourcelist.Add("Lower than (<)");

        }

    }
}