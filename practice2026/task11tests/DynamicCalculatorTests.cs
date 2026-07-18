using System;
using Xunit;
using task11;

namespace task11tests
{
    public class DynamicCalculatorTests
    {
        [Fact]
        public void TestAdd()
        {
            var calc = new CalculatorWrapper();
            Assert.Equal(8, calc.Add(5, 3));
        }

        [Fact]
        public void TestMinus()
        {
            var calc = new CalculatorWrapper();
            Assert.Equal(6, calc.Minus(10, 4));
        }

        [Fact]
        public void TestMul()
        {
            var calc = new CalculatorWrapper();
            Assert.Equal(42, calc.Mul(6, 7));
        }

        [Fact]
        public void TestDiv()
        {
            var calc = new CalculatorWrapper();
            Assert.Equal(5, calc.Div(15, 3));
        }

        [Fact]
        public void TestDivByZero()
        {
            var calc = new CalculatorWrapper();
            Assert.Throws<DivideByZeroException>(() => calc.Div(10, 0));
        }

        [Fact]
        public void CreateCalculator_ShouldReturnNonNull()
        {
            var obj = DynamicClassGenerator.CreateCalculator();
            Assert.NotNull(obj);
        }
    }
}
