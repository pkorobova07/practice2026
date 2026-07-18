using System;
using Xunit;
using task14;

namespace task14tests
{
    public class IntegralTests
    {
        [Fact]
        public void Solve_LinearFunction_FromMinus1To1_Returns0()
        {
            double X(double x) => x;
            double result = DefiniteIntegral.Solve(-1, 1, X, 1e-4, 2);
            Assert.Equal(0, result, 1e-4);
        }

        [Fact]
        public void Solve_SinFunction_FromMinus1To1_Returns0()
        {
            double SIN(double x) => Math.Sin(x);
            double result = DefiniteIntegral.Solve(-1, 1, SIN, 1e-5, 8);
            Assert.Equal(0, result, 1e-4);
        }

        [Fact]
        public void Solve_LinearFunction_From0To5_Returns10()
        {
            double X(double x) => x;
            double result = DefiniteIntegral.Solve(0, 5, X, 1e-6, 8);
            Assert.Equal(12.5, result, 1e-5);
        }

        [Fact]
        public void Solve_ConstantFunction_ReturnsCorrectValue()
        {
            double CONST(double x) => 5;
            double result = DefiniteIntegral.Solve(0, 10, CONST, 1e-4, 4);
            Assert.Equal(50, result, 1e-4);
        }

        [Fact]
        public void Solve_QuadraticFunction_ReturnsCorrectValue()
        {
            double F(double x) => x * x;
            double result = DefiniteIntegral.Solve(0, 2, F, 1e-5, 4);
            double expected = 8.0 / 3.0;
            Assert.Equal(expected, result, 1e-4);
        }

        [Fact]
        public void Solve_WithOneThread_WorksCorrectly()
        {
            double X(double x) => x;
            double result = DefiniteIntegral.Solve(0, 5, X, 1e-4, 1);
            Assert.Equal(12.5, result, 1e-4);
        }

        [Fact]
        public void Solve_WithManyThreads_WorksCorrectly()
        {
            double X(double x) => x;
            double result = DefiniteIntegral.Solve(0, 5, X, 1e-4, 16);
            Assert.Equal(12.5, result, 1e-4);
        }

        [Fact]
        public void Solve_ThrowsException_WhenThreadsNumberIsZero()
        {
            double X(double x) => x;
            Assert.Throws<ArgumentException>(() => DefiniteIntegral.Solve(0, 5, X, 1e-4, 0));
        }

        [Fact]
        public void Solve_ThrowsException_WhenStepIsZero()
        {
            double X(double x) => x;
            Assert.Throws<ArgumentException>(() => DefiniteIntegral.Solve(0, 5, X, 0, 4));
        }

        [Fact]
        public void Solve_ThrowsException_WhenStepIsNegative()
        {
            double X(double x) => x;
            Assert.Throws<ArgumentException>(() => DefiniteIntegral.Solve(0, 5, X, -0.1, 4));
        }

        [Fact]
        public void Solve_ThrowsException_WhenAIsGreaterThanB()
        {
            double X(double x) => x;
            Assert.Throws<ArgumentException>(() => DefiniteIntegral.Solve(5, 0, X, 1e-4, 4));
        }

        [Fact]
        public void SolveSingleThread_ReturnsSameAsSolveWithOneThread()
        {
            double X(double x) => x;
            double result1 = DefiniteIntegral.Solve(0, 5, X, 1e-4, 1);
            double result2 = DefiniteIntegral.SolveSingleThread(0, 5, X, 1e-4);
            Assert.Equal(result1, result2, 1e-9);
        }
    }
}
