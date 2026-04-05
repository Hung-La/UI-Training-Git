using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace DependencyProperty_UserControl
{
    /// <summary>
    /// Interaction logic for CustomUserControl.xaml
    /// </summary>
    public partial class CustomUserControl : UserControl
    {
        public CustomUserControl()
        {
            InitializeComponent();
        }


        public object Title
        {
            get { return (object)GetValue(TitleProperty); }
            set { SetValue(TitleProperty, value); }
        }

        // Using a DependencyProperty as the backing store for Title.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty TitleProperty =
            DependencyProperty.Register(nameof(Title), typeof(object), typeof(CustomUserControl), new PropertyMetadata(string.Empty));


        public static readonly RoutedEvent JoinClickEvent = EventManager.RegisterRoutedEvent("JoinClick", RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(CustomUserControl));

        public event RoutedEventHandler JoinClick
        {
            add { AddHandler(JoinClickEvent, value); }
            remove { RemoveHandler(JoinClickEvent, value); }
        }

        private void OnJoinClick(object sender, RoutedEventArgs e)
        {
            RaiseEvent(new RoutedEventArgs(JoinClickEvent));
        }



        public ICommand JoinCommand
        {
            get { return (ICommand)GetValue(JoinCommandproperty); }
            set { SetValue(JoinCommandproperty, value); }
        }

        // Using a DependencyProperty as the backing store for JointCommand This enables animation, styling, binding, etc...
        public static readonly DependencyProperty JoinCommandproperty =
            DependencyProperty.Register(nameof(JoinCommand), typeof(ICommand), typeof(CustomUserControl), new PropertyMetadata(null));

        

    }
}
    