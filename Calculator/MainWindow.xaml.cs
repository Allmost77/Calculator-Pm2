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
using CalcEngine;
namespace Calculator
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly CalculatorEngine _calc = new CalculatorEngine();
        public MainWindow()
        {
            InitializeComponent();
        }

        private void SquareRoot_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!double.TryParse(Box1.Text, out double a)) throw new FormatException("Invalid input. Please enter a valid number.");
     
                var result = _calc.Sqrt(a);
                Box3.Text = result.ToString();
            }
            catch (FormatException ex)
            {
                MessageBox.Show(ex.Message, "Input Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}