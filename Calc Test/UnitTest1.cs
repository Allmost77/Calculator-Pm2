using CalcEngine;
namespace Calc_Test
{
    public class Tests
    {
        private CalculatorEngine _calcEngine;
        [SetUp]
        public void Setup()
        {
          _calcEngine = new CalculatorEngine();
        }

        [Test]
        public void Test1()
        {
            Assert.Pass();

        [Test]
        public void MinusUnitTest()
        {
            var result = _calcEngine.Minus(5, 3);
            Assert.That(result, Is.EqualTo(2));
        }

        [Test]
        public void AddUnitTest()
        {
            var result = _calcEngine.Add(2, 3);
            Assert.That(result, Is.EqualTo(5));
        }

        [Test]
        public void MultiplyUnitTest()
        {
            var result = _calcEngine.Multiply(6, 3);
            Assert.That(result, Is.EqualTo(18));
        }
        [Test]
        public void PowerUnitTest()
        {
            double result = _calcEngine.Power(2, 3);
            Assert.That(result, Is.EqualTo(8));
        }
        [Test]
        public void SqrtUnitTest() 
        {
            var result = _calcEngine.Sqrt(4);
            Assert.That(result, Is.EqualTo(2));
        }

        [Test]
        public void Divide_ValidInputs_ReturnsQuotient()
        {
            var result = _calcEngine.Divide(6, 3);
            Assert.That(result, Is.EqualTo(2));
        }
    }
}
