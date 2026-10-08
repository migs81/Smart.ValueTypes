using Xunit;

namespace Smart.ValueTypes.UnitTests.TestData;

public record ValidSpeedTestCase(decimal MillimetersPerSecond, decimal CentimetersPerSecond, decimal DecimetersPerSecond,
    decimal MetersPerSecond, decimal KilometersPerSecond, decimal KilometersPerHour, decimal FeetPerSecond,
    decimal FeetPerMinute, decimal MilesPerSecond, decimal MilesPerHour, decimal Knots)
{
    public decimal MillimetersPerSecond
    {
        get => decimal.Round(field, 12);
        init => field = value;
    }

    public decimal CentimetersPerSecond
    {
        get => decimal.Round(field, 12);
        init => field = value;
    }

    public decimal DecimetersPerSecond
    {
        get => decimal.Round(field, 12);
        init => field = value;
    }

    public decimal MetersPerSecond
    {
        get => decimal.Round(field, 12);
        init => field = value;
    }

    public decimal KilometersPerSecond
    {
        get => decimal.Round(field, 12);
        init => field = value;
    }

    public decimal KilometersPerHour
    {
        get => decimal.Round(field, 12);
        init => field = value;
    }

    public decimal FeetPerSecond
    {
        get => decimal.Round(field, 12);
        init => field = value;
    }

    public decimal FeetPerMinute
    {
        get => decimal.Round(field, 12);
        init => field = value;
    }

    public decimal MilesPerSecond
    {
        get => decimal.Round(field, 12);
        init => field = value;
    }

    public decimal MilesPerHour
    {
        get => decimal.Round(field, 12);
        init => field = value;
    }

    public decimal Knots
    {
        get => decimal.Round(field, 12);
        init => field = value;
    }
    
    
}

public record WrongSpeedTestCase(decimal Value);

public static class SpeedTestData
{
    public static TheoryData<ValidSpeedTestCase> ExtremeValues =>
    [
        new(decimal.MinValue, decimal.MinValue / 10m, 
            decimal.MinValue / 100m, decimal.MinValue / 1_000m, 
            decimal.MinValue / 1_000_000m, decimal.MinValue / (1_000_000m / 3_600m), 
            decimal.MinValue / 304.8m, decimal.MinValue / (304.8m / 60m), 
            decimal.MinValue / 1_609_344m, decimal.MinValue / (1_609_344m / 3_600m), 
            decimal.MinValue / (1_852_000m / 3_600m)),
       
        new(decimal.MaxValue, decimal.MaxValue / 10m, 
            decimal.MaxValue / 100m, decimal.MaxValue / 1_000m, 
            decimal.MaxValue / 1_000_000m, decimal.MaxValue / (1_000_000m / 3_600m), 
            decimal.MaxValue / 304.8m, decimal.MaxValue / (304.8m / 60m), 
            decimal.MaxValue / 1_609_344m, decimal.MaxValue / (1_609_344m / 3_600m), 
            decimal.MaxValue / (1_852_000m / 3_600m)),
    ];
    
    public static TheoryData<ValidSpeedTestCase> ValidValues =>
    [
        new(0m, 0m, 0m,0m, 0m, 
            0m, 0m, 0m, 0m, 0m, 0m),
        
        new(1.5m, 1.5m / 10m, 
            1.5m / 100m, 1.5m / 1_000m, 
            1.5m / 1_000_000m, 1.5m / (1_000_000m / 3_600m), 
            1.5m / 304.8m, 1.5m / (304.8m / 60m), 
            1.5m / 1_609_344m, 1.5m / (1_609_344m / 3_600m), 
            1.5m / (1_852_000m / 3_600m)),
        
        new(1_000m, 1_000m / 10m, 
            1_000m / 100m, 1_000m / 1_000m, 
            1_000m / 1_000_000m, 1_000m / (1_000_000m / 3_600m), 
            1_000m / 304.8m, 1_000m / (304.8m / 60m), 
            1_000m / 1_609_344m, 1_000m / (1_609_344m / 3_600m), 
            1_000m / (1_852_000m / 3_600m)),
        
        new(1_234_567_890m, 1_234_567_890m / 10m, 
            1_234_567_890m / 100m, 1_234_567_890m / 1_000m, 
            1_234_567_890m / 1_000_000m, 1_234_567_890m / (1_000_000m / 3_600m), 
            1_234_567_890m / 304.8m, 1_234_567_890m / (304.8m / 60m), 
            1_234_567_890m / 1_609_344m, 1_234_567_890m / (1_609_344m / 3_600m), 
            1_234_567_890m / (1_852_000m / 3_600m)),
        
        new(-123_456m, -123_456m / 10m, 
            -123_456m / 100m, -123_456m / 1_000m, 
            -123_456m / 1_000_000m, -123_456m / (1_000_000m / 3_600m), 
            -123_456m / 304.8m, -123_456m / (304.8m / 60m), 
            -123_456m / 1_609_344m, -123_456m / (1_609_344m / 3_600m), 
            -123_456m / (1_852_000m / 3_600m)),
        
        new(-123_456_789m, -123_456_789m / 10m, 
            -123_456_789m / 100m, -123_456_789m / 1_000m, 
            -123_456_789m / 1_000_000m, -123_456_789m / (1_000_000m / 3_600m), 
            -123_456_789m / 304.8m, -123_456_789m / (304.8m / 60m), 
            -123_456_789m / 1_609_344m, -123_456_789m / (1_609_344m / 3_600m), 
            -123_456_789m / (1_852_000m / 3_600m)),
        
        new(-123.456m, -123.456m / 10m, 
            -123.456m / 100m, -123.456m / 1_000m, 
            -123.456m / 1_000_000m, -123.456m / (1_000_000m / 3_600m), 
            -123.456m / 304.8m, -123.456m / (304.8m / 60m), 
            -123.456m / 1_609_344m, -123.456m / (1_609_344m / 3_600m), 
            -123.456m / (1_852_000m / 3_600m)),
    ];

    public static TheoryData<WrongSpeedTestCase> InvalidValues =>
    [
        new(decimal.MinValue),
        new(decimal.MaxValue),
    ];
}