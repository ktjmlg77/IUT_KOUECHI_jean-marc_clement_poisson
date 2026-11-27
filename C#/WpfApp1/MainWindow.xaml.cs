using System.IO.Ports;
using System.Text;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using ExtendedSerialPort_NS;

namespace WpfApp1
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        byte[] bytelist = new byte[20];
        Robot robot = new Robot();
        ExtendedSerialPort serialPort1;
        DispatcherTimer timerAffichage;
        private bool colorbutton = false;

        public MainWindow()
        {
            // Les controles XAML doivent exister AVANT que le timer ou le port ne les utilisent
            InitializeComponent();

            serialPort1 = new ExtendedSerialPort("COM3", 115200, Parity.None, 8, StopBits.One);
            serialPort1.DataReceived += SerialPort1_DataReceived;
            serialPort1.Open(); // ne fait rien : l'ouverture reelle se fait en tache de fond dans ExtendedSerialPort

            timerAffichage = new DispatcherTimer();
            timerAffichage.Interval = new TimeSpan(0, 0, 0, 0, 100);
            timerAffichage.Tick += TimerAffichage_Tick;
            timerAffichage.Start();

            Closing += (s, e) =>
            {
                timerAffichage.Stop();
                try { serialPort1.Close(); } catch { }
            };
        }

        void TimerAffichage_Tick(object? sender, EventArgs e)
        {
            // ConcurrentQueue + TryDequeue : on vide la file sans risque de conflit avec le thread de reception
            if (robot.byteListReceived.IsEmpty)
                return;

            StringBuilder sb = new StringBuilder();
            while (robot.byteListReceived.TryDequeue(out byte b))
            {
                sb.Append("0x").Append(b.ToString("X2")).Append(' ');
            }
            RichTextBox.AppendText(sb.ToString()); // une seule mise a jour de l'affichage par tick
            RichTextBox.ScrollToEnd();
        }

        // Appele sur un thread du pool (pas le thread UI) : on ne touche JAMAIS aux controles ici
        private void SerialPort1_DataReceived(object? sender, DataReceivedArgs e)
        {
            foreach (byte b in e.Data)
            {
                robot.byteListReceived.Enqueue(b);
            }
        }

        // Point unique d'emission : verifie que le port est ouvert et intercepte les erreurs
        private bool EnvoyerSurPortSerie(Action ecriture)
        {
            if (!serialPort1.IsOpen)
            {
                MessageBox.Show("Le port " + serialPort1.PortName + " n'est pas ouvert.\n" +
                                "Verifie que le robot est branche et que le numero de port COM est le bon.\n" +
                                "Ports detectes : " + string.Join(", ", SerialPort.GetPortNames()),
                                "Envoi impossible", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }
            try
            {
                ecriture();
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur pendant l'envoi : " + ex.Message, "Envoi impossible",
                                MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }
        }

        private void SendMessage()
        {
            string message = textBoxEmission.Text.Trim();
            if (message.Length == 0)
            {
                textBoxEmission.Clear();
                return;
            }
            if (EnvoyerSurPortSerie(() => serialPort1.WriteLine(message)))
                textBoxEmission.Clear(); // on ne perd le texte que si l'envoi a reussi
        }

        private void boutonenvoy_Click(object sender, RoutedEventArgs e)
        {
            colorbutton = !colorbutton;
            if (colorbutton)
                boutonenvoy.Background = Brushes.Beige;
            else
                boutonenvoy.Background = Brushes.RoyalBlue;
            SendMessage();
        }

        private void textBoxEmission_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                SendMessage();
            }
        }

        private void clear_Click(object sender, RoutedEventArgs e)
        {
            RichTextBox.Clear();
        }

        private void Test_Click(object sender, RoutedEventArgs e)
        {
            for (int i = 0; i < bytelist.Length; i++)
            {
                bytelist[i] = (byte)(2 * i);
            }
            EnvoyerSurPortSerie(() => serialPort1.Write(bytelist, 0, bytelist.Length));
        }
    }
}
