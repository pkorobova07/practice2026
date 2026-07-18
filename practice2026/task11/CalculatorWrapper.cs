using System;

namespace task11
{
    public class CalculatorWrapper : ICalculator
    {
        private readonly dynamic _calculator;

        public CalculatorWrapper()
        {
            _calculator = DynamicClassGenerator.CreateCalculator();
        }

        public int Add(int a, int b) => _calculator.Add(a, b);
        public int Minus(int a, int b) => _calculator.Minus(a, b);
        public int Mul(int a, int b) => _calculator.Mul(a, b);
        public int Div(int a, int b) => _calculator.Div(a, b);
    }
}