using CalculatorApp;

namespace CalculatorApp.Tests;

public class CalculatorTests
{
    private readonly Calculator calc = new Calculator();

    [Fact]
    public void Add_TwoNumbers_ReturnsSum()
    {
        Assert.Equal(5, calc.Add(2, 3));
    }

    [Fact]
    public void Subtract_TwoNumbers_ReturnsDifference()
    {
        Assert.Equal(6, calc.Subtract(10, 4));
    }

    [Fact]
    public void Multiply_TwoNumbers_ReturnsProduct()
    {
        Assert.Equal(12, calc.Multiply(3, 4));
    }

    [Fact]
    public void Divide_TwoNumbers_ReturnsQuotient()
    {
        Assert.Equal(2.5, calc.Divide(5, 2));
    }

    [Fact]
    public void Divide_ByZero_ThrowsException()
    {
        Assert.Throws<DivideByZeroException>(() => calc.Divide(5, 0));
    }
}
