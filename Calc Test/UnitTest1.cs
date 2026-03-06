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
        public void Divide_ValidInputs_ReturnsQuotient()
        {
            var result = _calcEngine.Divide(6, 3);
            Assert.That(result, Is.EqualTo(2));
        }
    }
}
