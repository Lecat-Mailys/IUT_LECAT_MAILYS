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
using System.Text.RegularExpressions;

namespace Robot_Interface_Lecat_Morlet
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    /// 

    
    public partial class MainWindow : Window
    {
        private bool colorbutton = false;
        ExtendedSerialPort serialPort1;
        
        Robot robot= new Robot();

        public MainWindow()
        {
            InitializeComponent();
            serialPort1 = new ExtendedSerialPort("COM6", 115200, System.IO.Ports.Parity.None, 8, System.IO.Ports.StopBits.One);
            serialPort1.DataReceived += SerialPort1_DataReceived;
            serialPort1.Open();         
        DispatcherTimer timerAffichage;

            timerAffichage = new DispatcherTimer();
            timerAffichage.Interval = new TimeSpan(0, 0, 0, 0, 100);
            timerAffichage.Tick += TimerAffichage_Tick;
            timerAffichage.Start();   
        }

        
        private void TimerAffichage_Tick(object? sender, EventArgs e)
        {
            while(robot.byteListReceived.Count>0)
            {   
                byte alv = robot.byteListReceived.Dequeue();
                textBoxReception.Text += alv.ToString("X2") + " ";
            }
            
            
            //if (robot.receivedText != "")
            //{ 
            //     robot.receivedText;
            //    robot.receivedText = "";
            //}

        }

        private void SerialPort1_DataReceived(object? sender, DataReceivedArgs e)
        {   
            for (int i = 0; i < e.Data.Length; i++)
            {
                robot.byteListReceived.Enqueue(e.Data[i]);
            }
            
            //robot.receivedText += Encoding.UTF8.GetString(e.Data, 0, e.Data.Length);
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

        private void buttonTest_Click(object sender, RoutedEventArgs e)
        {

            byte[] byteList = new byte[20];
            for (int i = 0; i < 20; i++)
            {
                byteList[i] = (byte)(2 * i);
                
            }
            serialPort1.Write(byteList, 0, 20);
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
