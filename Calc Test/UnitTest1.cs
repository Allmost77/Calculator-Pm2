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
        public void AddUnitTest()
        {
            var result = _calcEngine.Add(2, 3);
            Assert.That(result, Is.EqualTo(5));
        }
    }
}
