using System.ComponentModel;
using System.Runtime.CompilerServices;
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

namespace IValidation_Test
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window, INotifyPropertyChanged, IDataErrorInfo
    {

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName]string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public MainWindow()
        {
            InitializeComponent();
            DataContext = this;
        }

        private string _UserName;

        public string UserName 
        { get => _UserName; 
            set 
            { 
                //if (string.IsNullOrEmpty(value))
                //    throw new Exception("UserName can not be empty");
                _UserName = value; 
                OnPropertyChanged(); 
            } 
        }

        public string Error { get => null; }

        public string this[string columnName]
        {
            get
            {
                string res = null;
                switch (columnName)
                {
                    case "UserName":
                        {
                            if (string.IsNullOrEmpty(_UserName))
                            {
                                res = "UserName can not be empty";
                            }
                            else if(UserName.Contains("@"))
                            {
                                res = "UserName can not contain @";
                            }
                            break;
                        }
                }

                return res;
            }
        }
    }
}