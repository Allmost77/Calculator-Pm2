namespace CalcEngine
{
    public class CalculatorEngine
    {
        public double Sqrt(double baseValue) => Math.Sqrt(baseValue);
        public double Power(double a, double b) => Math.Pow(a, b);
        public double Multiply(double a, double b) => a * b;
        public double Add(double a, double b) => a + b;
        public double Minus(double a, double b) => a - b;
        public double Divide(double a, double b) => a / b;
    }
}
