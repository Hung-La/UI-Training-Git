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

namespace ValueConverter
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        NotifyChanged NotifyChanged;
        public MainWindow()
        {
            InitializeComponent();
            NotifyChanged = new NotifyChanged();
        }

        private void TXT_Test2_TextChanged(object sender, TextChangedEventArgs e)
        {

            NotifyChanged.TestText2 = TXT_Test2.Text;
            this.DataContext = NotifyChanged;
        }
    }
}