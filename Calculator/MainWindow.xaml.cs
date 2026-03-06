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

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!double.TryParse(Box1.Text, out double a)) throw new ArgumentException("Цифры пожайлуста");
                if (!double.TryParse(Box2.Text, out double b)) throw new ArgumentException("Цифры пожайлуста");
                var result = _calc.Add(a, b);
                Box3.Text = result.ToString();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void Minus_Click(object sender, RoutedEventArgs e)
        {
        try
            {
                if (!double.TryParse(Box1.Text, out double a)) throw new ArgumentException("Цифры пожайлуста");
                if (!double.TryParse(Box2.Text, out double b)) throw new ArgumentException("Цифры пожайлуста");
                var result = _calc.Minus(a, b);
                Box3.Text = result.ToString();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void Multiply_Click(object sender, RoutedEventArgs e)
        {
            try 
            {
                if (!double.TryParse(Box1.Text, out double firstNum)) throw new Exception("Invalid input for the first number.");
                if (!double.TryParse(Box2.Text, out double secondNum)) throw new Exception("Invalid input for the second number.");
                var result = _calc.Multiply(firstNum, secondNum);
                Box3.Text = result.ToString();
            } 
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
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