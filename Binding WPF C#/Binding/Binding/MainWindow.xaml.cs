using Microsoft.Win32;
using System.Net.Sockets;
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
using System.Diagnostics;
using OpenFileDialog = System.Windows.Forms.OpenFileDialog;
using MessageBox = System.Windows.Forms.MessageBox;
using System.Windows.Forms;

namespace Binding
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>

   
    
    public partial class MainWindow : Window
    {
        Person person = new Person()
        {
            Name = "Jamie",
            Email = "Jamie@123.net",
            Address = "Wall Street",
            Number = 12345,
        };
        public MainWindow()
        {
            InitializeComponent();

            this.MyGrid.DataContext = person;

        }

        private void Button_Show_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show($"{person.Name}");
        }

        private void Browse_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog OpenFile = new OpenFileDialog();
            if (OpenFile.ShowDialog() == System.Windows.Forms.DialogResult.OK);
            {
                //MessageBox.Show("Okay");
                File_Path.Text = OpenFile.FileName;
                System.Diagnostics.Process.Start(OpenFile.FileName);
            }

        }

        private void Folder_Browse_Click(object sender, RoutedEventArgs e)
        {
            //Console.OutputEncoding = Encoding.UTF8;
            FolderBrowserDialog OpenFolder = new FolderBrowserDialog();

            if( OpenFolder.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                Folder_Path.Text = OpenFolder.SelectedPath;
                MessageBox.Show ("Bạn đã chọn thư mục : " + OpenFolder.SelectedPath);
            }

        }
    }

}