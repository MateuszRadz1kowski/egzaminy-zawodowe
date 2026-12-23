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

namespace Poczta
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

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (pocztowka.IsChecked == true)
            {
                cena.Text = "Cena: 1 zł";
                zdjecie.Source = new BitmapImage(new Uri("/Images/pocztowka.png", UriKind.RelativeOrAbsolute));
            }
            else if(list.IsChecked == true)
            {
                cena.Text = "Cena: 1,5 zł";
                zdjecie.Source = new BitmapImage(new Uri("/Images/list.png", UriKind.RelativeOrAbsolute));
            }
            else
            {
                cena.Text = "Cena: 10 zł";
                zdjecie.Source = new BitmapImage(new Uri("/Images/poczta.png", UriKind.RelativeOrAbsolute));
            }
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            if (kodPocztowy.Text.Length != 5)
            {
                MessageBox.Show("Nieprawidłowa liczba cyfr w kodzie pocztowym");
            }
            else if (!kodPocztowy.Text.All(char.IsDigit))
            {
                MessageBox.Show("Kod pocztowy powinien się składać z samych cyfr");
            }
            else
            {
                MessageBox.Show("Dane przesyłki zostały wprowadzone");
            }
        }
    }
}