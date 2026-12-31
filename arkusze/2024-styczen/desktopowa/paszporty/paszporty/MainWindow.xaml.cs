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

namespace paszporty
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

        private void numer_LostFocus(object sender, RoutedEventArgs e)
        {

        }

        private void numer_event(object sender, TextChangedEventArgs e)
        {
            if (numer.Text == "000")
            {
                zdjecie.Source = new BitmapImage(new Uri("/Images/000-zdjecie.jpg", UriKind.RelativeOrAbsolute));
                odcisk.Source = new BitmapImage(new Uri("/Images/000-odcisk.jpg", UriKind.RelativeOrAbsolute));
                zdjecie.Opacity = 1;
                odcisk.Opacity = 1;
            }
            else if (numer.Text == "111")
            {
                zdjecie.Source = new BitmapImage(new Uri("/Images/111-zdjecie.jpg", UriKind.RelativeOrAbsolute));
                odcisk.Source = new BitmapImage(new Uri("/Images/111-odcisk.jpg", UriKind.RelativeOrAbsolute));
                zdjecie.Opacity = 1;
                odcisk.Opacity = 1;
            }
            else if (numer.Text == "333")
            {
                zdjecie.Source = new BitmapImage(new Uri("/Images/333-zdjecie.jpg", UriKind.RelativeOrAbsolute));
                odcisk.Source = new BitmapImage(new Uri("/Images/333-odcisk.jpg", UriKind.RelativeOrAbsolute));
                zdjecie.Opacity = 1;
                odcisk.Opacity = 1;
            }
            else
            {
                zdjecie.Opacity = 0;
                odcisk.Opacity = 0;
            }
        }

        private void button_Click(object sender, RoutedEventArgs e)
        {
            string wybrany_kolor_oczu = "";
            if (niebieskie.IsChecked == true)
            {
                wybrany_kolor_oczu = "niebieskie";
            }
            else if (zielone.IsChecked == true)
            {
                wybrany_kolor_oczu = "zielone";
            }
            else
            {
                wybrany_kolor_oczu = "piwne";
            }

            if (imie.Text=="" || nazwisko.Text == "")
            {
                MessageBox.Show("Wprowadż dane");
            }
            else
            {
                MessageBox.Show($"{imie.Text} {nazwisko.Text} kolor oczu {wybrany_kolor_oczu}");
            }
        }
    }
}