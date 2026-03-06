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
        public void PowerUnitTest()
        {
            double result = _calcEngine.Power(2, 3);
            Assert.That(result, Is.EqualTo(8));
        }
    }
}
