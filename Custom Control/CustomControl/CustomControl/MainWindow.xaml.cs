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

namespace CustomUserControl
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void CustomUserControl_JoinBasicClick(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Successfully joined the Basic Tier","Success");
        }

        private void CustomUserControl_JoinProClick(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Successfully joined the Pro Tier", "Success");
        }

        private void CustomUserControl_JoinEnteriseClick(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Successfully joined the Enterise Tier", "Success");
        }
    }
}