using System;
using Smart.ValueTypes.Types.Units;
using Smart.ValueTypes.UnitTests.TestData;
using Xunit;

namespace Smart.ValueTypes.UnitTests.Units
{
    public class SpeedTest
    {
        #region constructor

        [Fact]
        public void Constructor_NoInput_ShouldReturnDefaultObject()
        {
            // arrange
            var expected = default(Speed);
            
            // act
            var result = new Speed();
            
            // assert
            Assert.Equal(expected, result);
            Assert.Equal(0m, result.CentimetersPerSecond);
            Assert.Equal(0m, result.DecimetersPerSecond);
            Assert.Equal(0m, result.MetersPerSecond);
            Assert.Equal(0m, result.KilometersPerSecond);
            Assert.Equal(0m, result.KilometersPerHour);
            Assert.Equal(0m, result.FeetPerSecond);
            Assert.Equal(0m, result.FeetPerMinute);
            Assert.Equal(0m, result.MilesPerSecond);
            Assert.Equal(0m, result.MilesPerHour);
            Assert.Equal(0m, result.Knots);
        }

        [Theory]
        [MemberData(nameof(SpeedTestData.ExtremeValues), MemberType = typeof(SpeedTestData))]
        [MemberData(nameof(SpeedTestData.ValidValues), MemberType = typeof(SpeedTestData))]
        public void Constructor_ValidInput_ShouldReturnObject(ValidSpeedTestCase testCase)
        {
            // act
            var result = new Speed(testCase.MillimetersPerSecond);
            
            // assert
            Assert.Equal(testCase.MillimetersPerSecond, (decimal)result);
            Assert.InRange(result.CentimetersPerSecond, testCase.CentimetersPerSecond - 0.000000000001m, testCase.CentimetersPerSecond);
            Assert.InRange(result.DecimetersPerSecond, testCase.DecimetersPerSecond - 0.000000000001m, testCase.DecimetersPerSecond);
            Assert.InRange(result.MetersPerSecond, testCase.MetersPerSecond - 0.000000000001m, testCase.MetersPerSecond);
            Assert.InRange(result.KilometersPerSecond, testCase.KilometersPerSecond - 0.000000000001m, testCase.KilometersPerSecond);
            Assert.InRange(result.KilometersPerHour, testCase.KilometersPerHour - 0.000000000001m, testCase.KilometersPerHour);
            Assert.InRange(result.FeetPerSecond, testCase.FeetPerSecond - 0.000000000001m, testCase.FeetPerSecond);
            Assert.InRange(result.FeetPerMinute, testCase.FeetPerMinute - 0.000000000001m, testCase.FeetPerMinute);
            Assert.InRange(result.MilesPerSecond , testCase.MilesPerSecond - 0.000000000001m, testCase.MilesPerSecond);
            Assert.InRange(result.MilesPerHour , testCase.MilesPerHour - 0.000000000001m, testCase.MilesPerHour);
            Assert.InRange(result.Knots , testCase.Knots - 0.000000000001m, testCase.Knots);
        }
        
        #endregion
        
        #region From

        [Theory]
        [MemberData(nameof(SpeedTestData.ValidValues), MemberType = typeof(SpeedTestData))]
        public void FromCentimetersPerSecond_ValidInput_ShouldReturnObject(ValidSpeedTestCase testCase)
        {
            // act
            var result = Speed.FromCentimetersPerSecond(testCase.CentimetersPerSecond);
            
            // assert
            Assert.Equal(testCase.MillimetersPerSecond, (decimal)result);
        }

        [Theory]
        [MemberData(nameof(SpeedTestData.InvalidValues), MemberType = typeof(SpeedTestData))]
        public void FromCentimetersPerSecond_WrongInput_ShouldThrowException(WrongSpeedTestCase testCase)
        {
            // act
            var result = Record.Exception(() => Speed.FromCentimetersPerSecond(testCase.Value));
            
            // assert
            Assert.Equal(typeof(ArgumentOutOfRangeException), result?.GetType());
        }

        [Theory]
        [MemberData(nameof(SpeedTestData.ValidValues), MemberType = typeof(SpeedTestData))]
        public void FromDecimetersPerSecond_ValidInput_ShouldReturnObject(ValidSpeedTestCase testCase)
        {
            // act
            var result = Speed.FromDecimetersPerSecond(testCase.DecimetersPerSecond);
            
            // assert
            Assert.Equal(testCase.MillimetersPerSecond, (decimal)result);
        }
        
        [Theory]
        [MemberData(nameof(SpeedTestData.InvalidValues), MemberType = typeof(SpeedTestData))]
        public void FromDecimetersPerSecond_WrongInput_ShouldThrowException(WrongSpeedTestCase testCase)
        {
            // act
            var result = Record.Exception(() => Speed.FromDecimetersPerSecond(testCase.Value));
            
            // assert
            Assert.Equal(typeof(ArgumentOutOfRangeException), result?.GetType());
        }
        
        [Theory]
        [MemberData(nameof(SpeedTestData.ValidValues), MemberType = typeof(SpeedTestData))]
        public void FromMetersPerSecond_ValidInput_ShouldReturnObject(ValidSpeedTestCase testCase)
        {
            // act
            var result = Speed.FromMetersPerSecond(testCase.MetersPerSecond);
            
            // assert
            Assert.Equal(testCase.MillimetersPerSecond, (decimal)result);
        }
        
        [Theory]
        [MemberData(nameof(SpeedTestData.InvalidValues), MemberType = typeof(SpeedTestData))]
        public void FromMetersPerSecond_WrongInput_ShouldThrowException(WrongSpeedTestCase testCase)
        {
            // act
            var result = Record.Exception(() => Speed.FromMetersPerSecond(testCase.Value));
            
            // assert
            Assert.Equal(typeof(ArgumentOutOfRangeException), result?.GetType());
        }
        
        [Theory]
        [MemberData(nameof(SpeedTestData.ValidValues), MemberType = typeof(SpeedTestData))]
        public void FromKilometersPerSecond_ValidInput_ShouldReturnObject(ValidSpeedTestCase testCase)
        {
            // act
            var result = Speed.FromKilometersPerSecond(testCase.KilometersPerSecond);
            
            // assert
            Assert.Equal(testCase.MillimetersPerSecond, (decimal)result);
        }

        [Theory]
        [MemberData(nameof(SpeedTestData.InvalidValues), MemberType = typeof(SpeedTestData))]
        public void FromKilometersPerSecond_WrongInput_ShouldThrowException(WrongSpeedTestCase testCase)
        {
            // act
            var result = Record.Exception(() => Speed.FromKilometersPerSecond(testCase.Value));
            
            // assert
            Assert.Equal(typeof(ArgumentOutOfRangeException), result?.GetType());
        }
        
        [Theory]
        [MemberData(nameof(SpeedTestData.ValidValues), MemberType = typeof(SpeedTestData))]
        public void FromKilometersPerHour_ValidInput_ShouldReturnObject(ValidSpeedTestCase testCase)
        {
            // act
            var result = Speed.FromKilometersPerHour(testCase.KilometersPerHour);
            
            // assert
            Assert.Equal(testCase.MillimetersPerSecond, (decimal)result);
        }

        [Theory]
        [MemberData(nameof(SpeedTestData.InvalidValues), MemberType = typeof(SpeedTestData))]
        public void FromKilometersPerHour_WrongInput_ShouldThrowException(WrongSpeedTestCase testCase)
        {
            // act
            var result = Record.Exception(() => Speed.FromKilometersPerHour(testCase.Value));
            
            // assert
            Assert.Equal(typeof(ArgumentOutOfRangeException), result?.GetType());
        }
        
        [Theory]
        [MemberData(nameof(SpeedTestData.ValidValues), MemberType = typeof(SpeedTestData))]
        public void FromFeetPerSecond_ValidInput_ShouldReturnObject(ValidSpeedTestCase testCase)
        {
            // act
            var result = Speed.FromFeetPerSecond(testCase.FeetPerSecond);
            
            // assert
            Assert.Equal(testCase.MillimetersPerSecond, (decimal)result);
        }
        
        [Theory]
        [MemberData(nameof(SpeedTestData.InvalidValues), MemberType = typeof(SpeedTestData))]
        public void FromFeetPerSecond_WrongInput_ShouldThrowException(WrongSpeedTestCase testCase)
        {
            // act
            var result = Record.Exception(() => Speed.FromFeetPerSecond(testCase.Value));
            
            // assert
            Assert.Equal(typeof(ArgumentOutOfRangeException), result?.GetType());
        }
        
        [Theory]
        [MemberData(nameof(SpeedTestData.ValidValues), MemberType = typeof(SpeedTestData))]
        public void FromFeetPerMinute_ValidInput_ShouldReturnObject(ValidSpeedTestCase testCase)
        {
            // act
            var result = Speed.FromFeetPerMinute(testCase.FeetPerMinute);
            
            // assert
            Assert.Equal(testCase.MillimetersPerSecond, (decimal)result);
        }
        
        [Theory]
        [MemberData(nameof(SpeedTestData.InvalidValues), MemberType = typeof(SpeedTestData))]
        public void FromFeetPerMinute_WrongInput_ShouldThrowException(WrongSpeedTestCase testCase)
        {
            // act
            var result = Record.Exception(() => Speed.FromFeetPerMinute(testCase.Value));
            
            // assert
            Assert.Equal(typeof(ArgumentOutOfRangeException), result?.GetType());
        }
        
        [Theory]
        [MemberData(nameof(SpeedTestData.ValidValues), MemberType = typeof(SpeedTestData))]
        public void FromMilesPerSecond_ValidInput_ShouldReturnObject(ValidSpeedTestCase testCase)
        {
            // act
            var result = Speed.FromMilesPerSecond(testCase.MilesPerSecond);
            
            // assert
            Assert.Equal(testCase.MillimetersPerSecond, (decimal)result);
        }
        
        [Theory]
        [MemberData(nameof(SpeedTestData.InvalidValues), MemberType = typeof(SpeedTestData))]
        public void FromMilesPerSecond_WrongInput_ShouldThrowException(WrongSpeedTestCase testCase)
        {
            // act
            var result = Record.Exception(() => Speed.FromMilesPerSecond(testCase.Value));
            
            // assert
            Assert.Equal(typeof(ArgumentOutOfRangeException), result?.GetType());
        }
        
        [Theory]
        [MemberData(nameof(SpeedTestData.ValidValues), MemberType = typeof(SpeedTestData))]
        public void FromMilesPerHour_ValidInput_ShouldReturnObject(ValidSpeedTestCase testCase)
        {
            // act
            var result = Speed.FromMilesPerHour(testCase.MilesPerHour);
            
            // assert
            Assert.Equal(testCase.MillimetersPerSecond, (decimal)result);
        }
        
        [Theory]
        [MemberData(nameof(SpeedTestData.InvalidValues), MemberType = typeof(SpeedTestData))]
        public void FromMilesPerHour_WrongInput_ShouldThrowException(WrongSpeedTestCase testCase)
        {
            // act
            var result = Record.Exception(() => Speed.FromMilesPerHour(testCase.Value));
            
            // assert
            Assert.Equal(typeof(ArgumentOutOfRangeException), result?.GetType());
        }
        
        [Theory]
        [MemberData(nameof(SpeedTestData.ValidValues), MemberType = typeof(SpeedTestData))]
        public void FromKnots_ValidInput_ShouldReturnObject(ValidSpeedTestCase testCase)
        {
            // act
            var result = Speed.FromKnots(testCase.Knots);
            
            // assert
            Assert.Equal(testCase.MillimetersPerSecond, (decimal)result);
        }
        
        [Theory]
        [MemberData(nameof(SpeedTestData.InvalidValues), MemberType = typeof(SpeedTestData))]
        public void FromKnots_WrongInput_ShouldThrowException(WrongSpeedTestCase testCase)
        {
            // act
            var result = Record.Exception(() => Speed.FromKnots(testCase.Value));
            
            // assert
            Assert.Equal(typeof(ArgumentOutOfRangeException), result?.GetType());
        }
        
        #endregion
        
        #region TryFrom

        [Theory]
        [MemberData(nameof(SpeedTestData.ValidValues), MemberType = typeof(SpeedTestData))]
        public void TryFromCentimetersPerSecond_ValidInput_ShouldReturnObject(ValidSpeedTestCase testCase)
        {
            // act
            var result = Speed.TryFromCentimetersPerSecond(testCase.CentimetersPerSecond, out var speed);
            
            // assert
            Assert.True(result);
            Assert.Equal(testCase.MillimetersPerSecond, (decimal)speed);
        }

        [Theory]
        [MemberData(nameof(SpeedTestData.InvalidValues), MemberType = typeof(SpeedTestData))]
        public void TryFromCentimetersPerSecond_WrongInput_ShouldReturnFalse(WrongSpeedTestCase testCase)
        {
            // act
            var result = Speed.TryFromCentimetersPerSecond(testCase.Value, out var speed);
            
            // assert
            Assert.False(result);
            Assert.Equal(default, speed);
        }
        
        [Theory]
        [MemberData(nameof(SpeedTestData.ValidValues), MemberType = typeof(SpeedTestData))]
        public void TryFromDecimetersPerSecond_ValidInput_ShouldReturnObject(ValidSpeedTestCase testCase)
        {
            // act
            var result = Speed.TryFromDecimetersPerSecond(testCase.DecimetersPerSecond, out var speed);
            
            // assert
            Assert.True(result);
            Assert.Equal(testCase.MillimetersPerSecond, (decimal)speed);
        }

        [Theory]
        [MemberData(nameof(SpeedTestData.InvalidValues), MemberType = typeof(SpeedTestData))]
        public void TryFromDecimetersPerSecond_WrongInput_ShouldReturnFalse(WrongSpeedTestCase testCase)
        {
            // act
            var result = Speed.TryFromDecimetersPerSecond(testCase.Value, out var speed);
            
            // assert
            Assert.False(result);
            Assert.Equal(default, speed);
        }
        
        [Theory]
        [MemberData(nameof(SpeedTestData.ValidValues), MemberType = typeof(SpeedTestData))]
        public void TryFromMetersPerSecond_ValidInput_ShouldReturnObject(ValidSpeedTestCase testCase)
        {
            // act
            var result = Speed.TryFromMetersPerSecond(testCase.MetersPerSecond, out var speed);
            
            // assert
            Assert.True(result);
            Assert.Equal(testCase.MillimetersPerSecond, (decimal)speed);
        }
        
        [Theory]
        [MemberData(nameof(SpeedTestData.InvalidValues), MemberType = typeof(SpeedTestData))]
        public void TryFromMetersPerSecond_WrongInput_ShouldReturnFalse(WrongSpeedTestCase testCase)
        {
            // act
            var result = Speed.TryFromMetersPerSecond(testCase.Value, out var speed);
            
            // assert
            Assert.False(result);
            Assert.Equal(default, speed);
        }
        
        [Theory]
        [MemberData(nameof(SpeedTestData.ValidValues), MemberType = typeof(SpeedTestData))]
        public void TryFromKilometersPerSecond_ValidInput_ShouldReturnObject(ValidSpeedTestCase testCase)
        {
            // act
            var result = Speed.TryFromKilometersPerSecond(testCase.KilometersPerSecond, out var speed);
            
            // assert
            Assert.True(result);
            Assert.Equal(testCase.MillimetersPerSecond, (decimal)speed);
        }
        
        [Theory]
        [MemberData(nameof(SpeedTestData.InvalidValues), MemberType = typeof(SpeedTestData))]
        public void TryFromKilometersPerSecond_WrongInput_ShouldReturnFalse(WrongSpeedTestCase testCase)
        {
            // act
            var result = Speed.TryFromKilometersPerSecond(testCase.Value, out var speed);
            
            // assert
            Assert.False(result);
            Assert.Equal(default, speed);
        }
        
        [Theory]
        [MemberData(nameof(SpeedTestData.ValidValues), MemberType = typeof(SpeedTestData))]
        public void TryFromKilometersPerHour_ValidInput_ShouldReturnObject(ValidSpeedTestCase testCase)
        {
            // act
            var result = Speed.TryFromKilometersPerHour(testCase.KilometersPerSecond, out var speed);
            
            // assert
            Assert.True(result);
            Assert.Equal(testCase.MillimetersPerSecond, (decimal)speed);
        }
        
        [Theory]
        [MemberData(nameof(SpeedTestData.InvalidValues), MemberType = typeof(SpeedTestData))]
        public void TryFromKilometersPerHour_WrongInput_ShouldReturnFalse(WrongSpeedTestCase testCase)
        {
            // act
            var result = Speed.TryFromKilometersPerHour(testCase.Value, out var speed);
            
            // assert
            Assert.False(result);
            Assert.Equal(default, speed);
        }
        
        [Theory]
        [MemberData(nameof(SpeedTestData.ValidValues), MemberType = typeof(SpeedTestData))]
        public void TryFromFeetPerSecond_ValidInput_ShouldReturnObject(ValidSpeedTestCase testCase)
        {
            // act
            var result = Speed.TryFromFeetPerSecond(testCase.FeetPerSecond, out var speed);
            
            // assert
            Assert.True(result);
            Assert.Equal(testCase.MillimetersPerSecond, (decimal)speed);
        }
        
        [Theory]
        [MemberData(nameof(SpeedTestData.InvalidValues), MemberType = typeof(SpeedTestData))]
        public void TryFromFeetPerSecond_WrongInput_ShouldReturnFalse(WrongSpeedTestCase testCase)
        {
            // act
            var result = Speed.TryFromFeetPerSecond(testCase.Value, out var speed);
            
            // assert
            Assert.False(result);
            Assert.Equal(default, speed);
        }
        
        [Theory]
        [MemberData(nameof(SpeedTestData.ValidValues), MemberType = typeof(SpeedTestData))]
        public void TryFromFeetPerMinute_ValidInput_ShouldReturnObject(ValidSpeedTestCase testCase)
        {
            // act
            var result = Speed.TryFromFeetPerMinute(testCase.FeetPerMinute, out var speed);
            
            // assert
            Assert.True(result);
            Assert.Equal(testCase.MillimetersPerSecond, (decimal)speed);
        }
        
        [Theory]
        [MemberData(nameof(SpeedTestData.InvalidValues), MemberType = typeof(SpeedTestData))]
        public void TryFromFeetPerMinute_WrongInput_ShouldReturnFalse(WrongSpeedTestCase testCase)
        {
            // act
            var result = Speed.TryFromFeetPerMinute(testCase.Value, out var speed);
            
            // assert
            Assert.False(result);
            Assert.Equal(default, speed);
        }
        
        [Theory]
        [MemberData(nameof(SpeedTestData.ValidValues), MemberType = typeof(SpeedTestData))]
        public void TryFromMilesPerSecond_ValidInput_ShouldReturnObject(ValidSpeedTestCase testCase)
        {
            // act
            var result = Speed.TryFromMilesPerSecond(testCase.MilesPerSecond, out var speed);
            
            // assert
            Assert.True(result);
            Assert.Equal(testCase.MillimetersPerSecond, (decimal)speed);
        }
        
        [Theory]
        [MemberData(nameof(SpeedTestData.InvalidValues), MemberType = typeof(SpeedTestData))]
        public void TryFromMilesPerSecond_WrongInput_ShouldReturnFalse(WrongSpeedTestCase testCase)
        {
            // act
            var result = Speed.TryFromMilesPerSecond(testCase.Value, out var speed);
            
            // assert
            Assert.False(result);
            Assert.Equal(default, speed);
        }
        
        [Theory]
        [MemberData(nameof(SpeedTestData.ValidValues), MemberType = typeof(SpeedTestData))]
        public void TryFromMilesPerHour_ValidInput_ShouldReturnObject(ValidSpeedTestCase testCase)
        {
            // act
            var result = Speed.TryFromMilesPerHour(testCase.MilesPerHour, out var speed);
            
            // assert
            Assert.True(result);
            Assert.Equal(testCase.MillimetersPerSecond, (decimal)speed);
        }
        
        [Theory]
        [MemberData(nameof(SpeedTestData.InvalidValues), MemberType = typeof(SpeedTestData))]
        public void TryFromMilesPerHour_WrongInput_ShouldReturnFalse(WrongSpeedTestCase testCase)
        {
            // act
            var result = Speed.TryFromMilesPerHour(testCase.Value, out var speed);
            
            // assert
            Assert.False(result);
            Assert.Equal(default, speed);
        }
        
        [Theory]
        [MemberData(nameof(SpeedTestData.ValidValues), MemberType = typeof(SpeedTestData))]
        public void TryFromKnots_ValidInput_ShouldReturnObject(ValidSpeedTestCase testCase)
        {
            // act
            var result = Speed.TryFromKnots(testCase.Knots, out var speed);
            
            // assert
            Assert.True(result);
            Assert.Equal(testCase.MillimetersPerSecond, (decimal)speed);
        }
        
        [Theory]
        [MemberData(nameof(SpeedTestData.InvalidValues), MemberType = typeof(SpeedTestData))]
        public void TryFromKnots_WrongInput_ShouldReturnFalse(WrongSpeedTestCase testCase)
        {
            // act
            var result = Speed.TryFromKnots(testCase.Value, out var speed);
            
            // assert
            Assert.False(result);
            Assert.Equal(default, speed);
        }
        
        #endregion
    }
}
