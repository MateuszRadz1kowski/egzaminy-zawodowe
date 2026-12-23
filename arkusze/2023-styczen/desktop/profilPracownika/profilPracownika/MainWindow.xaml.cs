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

namespace profilPracownika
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

        string getHaslo()
        {
            var maleLitery = "abcdefghijklmnoprstuwyz";
            var duzeLitery = "ABCDEFGHIJKLMNOPRSTUWYZ";
            var cyfryString = "0123456789";
            var znakiSpecjalne = "!@#$%^&*()_+-=";
            var haslo = "";
            var random = new Random();
            int ile = int.Parse(ileZnakow.Text);

            if (cyfry.IsChecked == true && haslo.Length < ile)
            {
                haslo += cyfryString[random.Next(cyfryString.Length)];
            }

            if (specjalne.IsChecked == true && haslo.Length < ile)
            {
                haslo += znakiSpecjalne[random.Next(znakiSpecjalne.Length)];
            }

            if (wielkie.IsChecked == true && haslo.Length < ile)
            {
                haslo += duzeLitery[random.Next(duzeLitery.Length)];
            }

            for (int i = haslo.Length; i < ile; i++)
            {
                haslo += maleLitery[random.Next(maleLitery.Length)];
            }

            return haslo;
        }

        private void GenerujHaslo(object sender, RoutedEventArgs e)
        {
            MessageBox.Show(getHaslo());
        }

        private void Zatwierdz(object sender, RoutedEventArgs e)

        {
            var selectedStanowisko = "";
            if (stanowisko.SelectedIndex == 1) selectedStanowisko = "Kierownik";
            else if (stanowisko.SelectedIndex == 2) selectedStanowisko = "Starszy programista";
            else if (stanowisko.SelectedIndex == 3) selectedStanowisko = "Młodszy programista";
            else selectedStanowisko = "Tester";



                MessageBox.Show($"Dane pracownika: {imie.Text} {nazwisko.Text} {selectedStanowisko} Haslo {getHaslo()}");
        }
    }
}