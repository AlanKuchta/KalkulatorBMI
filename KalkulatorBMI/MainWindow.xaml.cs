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

namespace KalkulatorBMI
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
            if(double.TryParse(CM.Text, out double wzrost) && double.TryParse(KG.Text, out double waga))
            {
                double wzrostCM = wzrost / 100;
                double bmi = waga / (wzrostCM * wzrostCM);
                string wynikBMI = $"{bmi:F1}";
                
                if (bmi < 18.5)
                {
                    BMI.Content = $"{wynikBMI} - Niedowaga";
                    BMI.Background = Brushes.LightGreen;
                }
                else if (bmi < 25)
                {
                    BMI.Content = $"{wynikBMI} - Dobra waga";
                    BMI.Background = Brushes.Green;
                }
                else if (bmi > 30)
                {
                    BMI.Content = $"{wynikBMI} - Otyłość";
                    BMI.Background = Brushes.Red;
                }
                else if (bmi > 25 || bmi < 30)
                {
                    BMI.Content = $"{wynikBMI} - Nadwaga";
                    BMI.Background = Brushes.Orange;
                }
            }
        }
    }
}