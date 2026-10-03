using Xunit;

namespace Smart.ValueTypes.UnitTests.TestData;

public record ValidLengthTestCase(decimal Millimeters, decimal Centimeters, decimal Decimeters, decimal Meters, 
    decimal Kilometers, decimal Inches, decimal Feet, decimal Yards, decimal Miles, decimal NauticalMiles);

public record WrongLengthTestCase(decimal Value);

public static class LengthTestData
{
    public static TheoryData<ValidLengthTestCase> ExtremeValues =>
    [
        new(decimal.MinValue, decimal.MinValue / 10m, decimal.MinValue / 100m,
            decimal.MinValue / 1_000m, decimal.MinValue / 1_000_000m, decimal.MinValue / 25.4m,
            decimal.MinValue / 304.8m, decimal.MinValue / 914.4m, decimal.MinValue / 1_609_344m,
            decimal.MinValue / 1_852_000m),
        
        new(decimal.MaxValue, decimal.MaxValue / 10m, decimal.MaxValue / 100m,
            decimal.MaxValue / 1_000m, decimal.MaxValue / 1_000_000m, decimal.MaxValue / 25.4m,
            decimal.MaxValue / 304.8m, decimal.MaxValue / 914.4m, decimal.MaxValue / 1_609_344m,
            decimal.MaxValue / 1_852_000m),
    ];
    
    public static TheoryData<ValidLengthTestCase> ValidValues =>
    [
        new(0, 0, 0,0, 0, 0, 0, 0, 0, 0),
        
        new(1.5m, 1.5m / 10m, 1.5m / 100m, 1.5m / 1_000m, 1.5m / 1_000_000m,
            1.5m / 25.4m, 1.5m / 304.8m, 1.5m / 914.4m, 1.5m / 1_609_344m, 1.5m / 1_852_000m),
        
        new(1_000m, 1_000m / 10m, 1_000m / 100m, 1_000m / 1_000m, 1_000m / 1_000_000m,
            1_000m / 25.4m, 1_000m / 304.8m, 1_000m / 914.4m, 1_000m / 1_609_344m, 1_000m / 1_852_000m),
        
        new(1_234_567_890m, 1_234_567_890m / 10m, 1_234_567_890m / 100m, 1_234_567_890m / 1_000m, 
            1_234_567_890m / 1_000_000m, 1_234_567_890m / 25.4m, 1_234_567_890m / 304.8m, 
            1_234_567_890m / 914.4m, 1_234_567_890m / 1_609_344m, 1_234_567_890m / 1_852_000m),
        
        new(-123_456m, -123_456m / 10m, -123_456m / 100m, -123_456m / 1_000m, 
            -123_456m / 1_000_000m, -123_456m / 25.4m, -123_456m / 304.8m, -123_456m / 914.4m, 
            -123_456m / 1_609_344m, -123_456m / 1_852_000m),
        
        new(-123_456_789m, -123_456_789m / 10m, -123_456_789m / 100m, -123_456_789m / 1_000m, 
            -123_456_789m / 1_000_000m, -123_456_789m / 25.4m, -123_456_789m / 304.8m, 
            -123_456_789m / 914.4m, -123_456_789m / 1_609_344m, -123_456_789m / 1_852_000m),
        
        new(-123.456m, -123.456m / 10m, -123.456m / 100m, -123.456m / 1_000m, 
            -123.456m / 1_000_000m, -123.456m / 25.4m, -123.456m / 304.8m, -123.456m / 914.4m, 
            -123.456m / 1_609_344m, -123.456m / 1_852_000m),
    ];

    public static TheoryData<WrongLengthTestCase> InvalidValues =>
    [
        new(decimal.MinValue),
        new(decimal.MaxValue),
    ];
}