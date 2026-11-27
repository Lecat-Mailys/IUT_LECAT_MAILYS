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
namespace Robot_Interface_Lecat_Morlet
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private bool colorbutton = false;
        public MainWindow()
        {
            InitializeComponent();
        }

      
        private void sendmessage()
        {
            if (textBoxEmission.Text == "\r\n")
            {
                textBoxEmission.Clear();
                return;
            }
            textBoxReception.Text += "Recu : " + textBoxEmission.Text + "\n";
            textBoxEmission.Clear();
        }

        private void buttonSend_Click(object sender, RoutedEventArgs e)
        {
            colorbutton = !colorbutton;
            if (colorbutton)
            {
                buttonSend.Background = Brushes.RoyalBlue;
            }
            else
            {
                buttonSend.Background = Brushes.Red;
            }
            sendmessage();
        }

        private void buttonClear_Click(object sender, RoutedEventArgs e)
        {
            textBoxEmission.Text = "";
            textBoxReception.Text = "";
        }

        private void buttonText_Click(object sender, RoutedEventArgs e)
        {

        }

      
        

   

        private void Enter(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                sendmessage();
            }
        }
    }
    }
