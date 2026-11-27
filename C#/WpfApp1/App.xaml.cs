using System.Windows;
using System.Windows.Threading;

namespace WpfApp1
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        public App()
        {
            // Filet de securite : toute exception non geree sur le thread UI est affichee
            // au lieu de fermer brutalement la fenetre (utile pour diagnostiquer).
            DispatcherUnhandledException += (object s, DispatcherUnhandledExceptionEventArgs e) =>
            {
                MessageBox.Show(e.Exception.ToString(), "Erreur non geree", MessageBoxButton.OK, MessageBoxImage.Error);
                e.Handled = true;
            };
        }
    }
}
