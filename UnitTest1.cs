using Xunit;
using MauiApp1;
using System;


namespace MauiApp1.Tests;

public class CalculatorTests
{
    private object CellResolver(string cell)
    {
        return cell switch
        {
            "A1" => 10m,
            "B1" => 20m,
            "C1" => 5.5m,
            "D1" => "invalid",
            _ => 0m
        };
    }

    [Theory]
    [InlineData("1 + 2", 3)]
    [InlineData("10 - 4", 6)]
    [InlineData("3 * 5", 15)]
    [InlineData("20 / 4", 5)]
    [InlineData("1.5 + 2.5", 4)]
    [InlineData("10.5 - 0.5", 10)]
    public void Evaluate_BasicArithmetic_ReturnsCorrectValue(string expression, decimal expected)
    {
        var result = Calculator.Evaluate(expression, CellResolver);
        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData("2 + 3 * 4", 14)]
    [InlineData("(2 + 3) * 4", 20)]
    [InlineData("10 + 20 / 2", 20)]
    [InlineData("10 * 2 + 5", 25)]
    public void Evaluate_OrderOfOperations_ReturnsCorrectValue(string expression, decimal expected)
    {
        var result = Calculator.Evaluate(expression, CellResolver);
        Assert.Equal(expected, result);
    }


    [Theory]
    [InlineData("inc(10)", 11)]
    [InlineData("dec(10)", 9)]
    [InlineData("inc(A1)", 11)]
    [InlineData("dec(B1)", 19)]
    [InlineData("inc(inc(5))", 7)]
    public void Evaluate_IncDecFunctions_ReturnsCorrectValue(string expression, decimal expected)
    {
        var result = Calculator.Evaluate(expression, CellResolver);
        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData("A1 + B1", 30)]
    [InlineData("B1 - A1", 10)]
    [InlineData("A1 * 2", 20)]
    [InlineData("C1 * 2", 11)]
    public void Evaluate_CellReferences_ReturnsCorrectValue(string expression, decimal expected)
    {
        var result = Calculator.Evaluate(expression, CellResolver);
        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData("10 > 5", 1)]
    [InlineData("10 < 5", 0)]
    [InlineData("10 = 10", 1)]
    [InlineData("10 = 5", 0)]
    [InlineData("10 <> 5", 1)]
    [InlineData("10 >= 10", 1)]
    [InlineData("5 <= 6", 1)]
    public void Evaluate_ComparisonOperators_ReturnsBooleanAsDecimal(string expression, decimal expected)
    {
        var result = Calculator.Evaluate(expression, CellResolver);
        Assert.Equal(expected, result);
    }

    [Fact]
    public void Evaluate_DivideByZero_ThrowsException()
    {
        Assert.Throws<DivideByZeroException>(() => Calculator.Evaluate("10 / 0", CellResolver));
        Assert.Throws<DivideByZeroException>(() => Calculator.Evaluate("10 div 0", CellResolver));
        Assert.Throws<DivideByZeroException>(() => Calculator.Evaluate("10 mod 0", CellResolver));
    }

    [Theory]
    [InlineData("inc 5")]
    [InlineData("((1 + 2)")]
    [InlineData("1 + 2)")]
    [InlineData("1 + @")]
    [InlineData("1,,2 + 3")]
    public void Evaluate_InvalidSyntax_ThrowsArgumentException(string expression)
    {
        Assert.Throws<ArgumentException>(() => Calculator.Evaluate(expression, CellResolver));
    }

    [Fact]
    public void Evaluate_InvalidCellValue_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() => Calculator.Evaluate("D1 + 1", CellResolver));
    }

    [Fact]
    public void Evaluate_EmptyExpression_ReturnsZero()
    {
        var result = Calculator.Evaluate("", CellResolver);
        Assert.Equal(0m, result);
    }
}