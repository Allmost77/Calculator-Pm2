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
        public void MultiplyUnitTest()
        {
            var result = _calcEngine.Multiply(6, 3);
            Assert.That(result, Is.EqualTo(18));
        }
    }
}
