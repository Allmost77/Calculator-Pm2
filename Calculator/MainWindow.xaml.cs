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
         private void Power_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!double.TryParse(Box1.Text, out double a)) throw new ArgumentException("Invalid input for base.");
                if (!double.TryParse(Box2.Text, out double b)) throw new ArgumentException("Invalid input for exponent.");
                Box3.Text = _calc.Power(a, b).ToString();
            } catch(ArgumentException ex) { 
                MessageBox.Show(ex.Message, "Input Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}