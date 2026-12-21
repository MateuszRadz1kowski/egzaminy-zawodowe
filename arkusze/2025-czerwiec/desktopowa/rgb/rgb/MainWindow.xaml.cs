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

namespace rgb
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

        private void sliderR_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            rValue.Text = sliderR.Value.ToString();
            colorBox.Background = new SolidColorBrush(Color.FromRgb((byte)sliderR.Value, (byte)sliderG.Value, (byte)sliderB.Value));
        }

        private void sliderG_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            gValue.Text = sliderG.Value.ToString();
            colorBox.Background = new SolidColorBrush(Color.FromRgb((byte)sliderR.Value, (byte)sliderG.Value, (byte)sliderB.Value));
        }

        private void sliderB_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            bValue.Text = sliderB.Value.ToString();
            colorBox.Background = new SolidColorBrush(Color.FromRgb((byte)sliderR.Value, (byte)sliderG.Value, (byte)sliderB.Value));
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            rgbValue.Text = $"{sliderR.Value}, {sliderG.Value}, {sliderB.Value}";
            rgbValue.Background = new SolidColorBrush(Color.FromRgb((byte)sliderR.Value, (byte)sliderG.Value, (byte)sliderB.Value));

        }
    }
}