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

        private void Divide_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!double.TryParse(Box1.Text, out double num1)) throw new ArgumentException("Invalid input for the first number.");
                if (!double.TryParse(Box2.Text, out double num2)) throw new ArgumentException("Invalid input for the second number.");
                if (num2 == 0) throw new DivideByZeroException("Cannot divide by zero.");
                var result = _calc.Divide(num1, num2);
                Box3.Text = result.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}