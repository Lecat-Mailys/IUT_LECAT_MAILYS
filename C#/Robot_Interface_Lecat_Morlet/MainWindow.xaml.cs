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
using System.Windows.Threading;
using ExtendedSerialPort_NS;
using System.Windows.Threading;

namespace Robot_Interface_Lecat_Morlet
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private bool colorbutton = false;
        ExtendedSerialPort serialPort1;

        public MainWindow()
        {
            InitializeComponent();
            serialPort1 = new ExtendedSerialPort("COM6", 115200, System.IO.Ports.Parity.None, 8, System.IO.Ports.StopBits.One);
            serialPort1.DataReceived += SerialPort1_DataReceived;
            serialPort1.Open();
            String receivedText= textBoxReception.Text;
            
        DispatcherTimer timerAffichage;

            timerAffichage = new DispatcherTimer();
            timerAffichage.Interval = new TimeSpan(0, 0, 0, 0, 100);
            timerAffichage.Tick += TimerAffichage_Tick;
            timerAffichage.Start();
        }

        private void TimerAffichage_Tick(object? sender, EventArgs e)
        {
            if (receivedText != "")
            {

            }
        }

        private void SerialPort1_DataReceived(object? sender, DataReceivedArgs e)
        {
        }

        private void sendmessage()
        {
            serialPort1.WriteLine(textBoxEmission.Text);
            textBoxEmission.Text = " ";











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
