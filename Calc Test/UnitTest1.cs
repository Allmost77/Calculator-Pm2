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
        }

        [Test]
        public void MinusUnitTest()
        {
            var result = _calcEngine.Minus(5, 3);
            Assert.That(result, Is.EqualTo(2));
        }
    }
}
