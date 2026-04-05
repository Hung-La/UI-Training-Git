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

namespace LightDarkThemeMode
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

        private void ToggleButton_ChangeTheme_Click(object sender, RoutedEventArgs e)
        {
            if (ToggleButton_ChangeTheme.IsChecked == true)
            {
                AppTheme.ChangeTheme(new Uri("Themes/Dark.xaml", UriKind.Relative));
            }
            else { AppTheme.ChangeTheme(new Uri("Themes/Light.xaml", UriKind.Relative)); }
        }
    }
}