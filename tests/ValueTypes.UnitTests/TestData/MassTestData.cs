using Xunit;

namespace Smart.ValueTypes.UnitTests.TestData;

public record ValidMassTestCase(decimal Grams, decimal Kilograms, decimal Tonnes, decimal Ounces, decimal Pounds, 
    decimal Stones, decimal UsShortTons, decimal UkLongTons);

public record WrongMassTestCase(decimal Value);

public static class MassTestData
{
    public static TheoryData<ValidMassTestCase> ExtremeValues =>
    [
        new(decimal.MinValue, decimal.MinValue / 1_000m, decimal.MinValue / 1_000_000m,
            decimal.MinValue / 28.3495m, decimal.MinValue / 453.592m, decimal.MinValue / 6350.29m,
            decimal.MinValue / 907_185m, decimal.MinValue / 1_016_047m),
        new(decimal.MaxValue, decimal.MaxValue / 1_000m, decimal.MaxValue / 1_000_000m,
            decimal.MaxValue / 28.3495m, decimal.MaxValue / 453.592m, decimal.MaxValue / 6350.29m,
            decimal.MaxValue / 907_185m, decimal.MaxValue / 1_016_047m),
    ];
    
    public static TheoryData<ValidMassTestCase> ValidValues =>
    [
        new(0, 0, 0,0, 0, 0, 0, 0),
        new(1.5m, 1.5m / 1_000m, 1.5m / 1_000_000m,
            1.5m / 28.3495m, 1.5m / 453.592m, 1.5m / 6350.29m,
            1.5m / 907_185m, 1.5m / 1_016_047m),
        new(1_000m, 1_000m / 1_000m, 1_000m / 1_000_000m,
            1_000m / 28.3495m, 1_000m / 453.592m, 1_000m / 6350.29m,
            1_000m / 907_185m, 1_000m / 1_016_047m),
        new(1_234_567_890m, 1_234_567_890m / 1_000m, 1_234_567_890m / 1_000_000m,
            1_234_567_890m / 28.3495m, 1_234_567_890m / 453.592m, 1_234_567_890m / 6350.29m,
            1_234_567_890m / 907_185m, 1_234_567_890m / 1_016_047m),
        new(-123_456m, -123_456m / 1_000m, -123_456m / 1_000_000m,
            -123_456m / 28.3495m, -123_456m / 453.592m, -123_456m / 6350.29m,
            -123_456m / 907_185m, -123_456m / 1_016_047m),
        new(-123_456_789m, -123_456_789m / 1_000m, -123_456_789m / 1_000_000m,
            -123_456_789m / 28.3495m, -123_456_789m / 453.592m, -123_456_789m / 6350.29m,
            -123_456_789m / 907_185m, -123_456_789m / 1_016_047m),
        new(-123.456m, -123.456m / 1_000m, -123.456m / 1_000_000m,
            -123.456m / 28.3495m, -123.456m / 453.592m, -123.456m / 6350.29m,
            -123.456m / 907_185m, -123.456m / 1_016_047m),
    ];

    public static TheoryData<WrongMassTestCase> InvalidValues =>
    [
        new(decimal.MinValue),
        new(decimal.MaxValue),
    ];
}