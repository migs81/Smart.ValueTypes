using System;
using Smart.ValueTypes.Types.Units;
using Smart.ValueTypes.UnitTests.TestData;
using Xunit;

namespace Smart.ValueTypes.UnitTests.Units
{
    public class LengthTest
    {
        #region constructor

        [Fact]
        public void Constructor_NoInput_ShouldReturnDefaultObject()
        {
            // arrange
            var expected = default(Length);
            
            // act
            var result = new Length();
            
            // assert
            Assert.Equal(expected, result);
            Assert.Equal(0m, result.Centimeters);
            Assert.Equal(0m, result.Decimeters);
            Assert.Equal(0m, result.Meters);
            Assert.Equal(0m, result.Kilometers);
            Assert.Equal(0m, result.Inches);
            Assert.Equal(0m, result.Foots);
            Assert.Equal(0m, result.Yards);
            Assert.Equal(0m, result.Miles);
            Assert.Equal(0m, result.NauticalMiles);
        }

        [Theory]
        [MemberData(nameof(LengthTestData.ExtremeValues), MemberType = typeof(LengthTestData))]
        [MemberData(nameof(LengthTestData.ValidValues), MemberType = typeof(LengthTestData))]
        public void Constructor_ValidInput_ShouldReturnObject(ValidLengthTestCase testCase)
        {
            // act
            var result = new Length(testCase.Millimeters);
            
            // assert
            Assert.Equal(testCase.Millimeters, (decimal)result);
            Assert.InRange(result.Centimeters, testCase.Centimeters - 0.000000000001m, result.Centimeters);
            Assert.InRange(result.Decimeters, testCase.Decimeters - 0.000000000001m, result.Decimeters);
            Assert.InRange(result.Meters, testCase.Meters - 0.000000000001m, result.Meters);
            Assert.InRange(result.Kilometers, testCase.Kilometers - 0.000000000001m, result.Kilometers);
            Assert.InRange(result.Inches, testCase.Inches - 0.000000000001m, result.Inches);
            Assert.InRange(result.Foots, testCase.Foots - 0.000000000001m, result.Foots);
            Assert.InRange(result.Yards , testCase.Yards - 0.000000000001m, result.Yards);
            Assert.InRange(result.Miles , testCase.Miles - 0.000000000001m, result.Miles);
            Assert.InRange(result.NauticalMiles , testCase.NauticalMiles - 0.000000000001m, result.NauticalMiles);
        }
        
        #endregion
        
        #region From

        [Theory]
        [MemberData(nameof(LengthTestData.ValidValues), MemberType = typeof(LengthTestData))]
        public void FromCentimeters_ValidInput_ShouldReturnObject(ValidLengthTestCase testCase)
        {
            // act
            var result = Length.FromCentimeters(testCase.Centimeters);
            
            // assert
            Assert.Equal(testCase.Millimeters, (decimal)result);
        }

        [Theory]
        [MemberData(nameof(LengthTestData.InvalidValues), MemberType = typeof(LengthTestData))]
        public void FromCentimeters_WrongInput_ShouldThrowException(WrongLengthTestCase testCase)
        {
            // act
            var result = Record.Exception(() => Length.FromCentimeters(testCase.Value));
            
            // assert
            Assert.Equal(typeof(ArgumentOutOfRangeException), result?.GetType());
        }

        [Theory]
        [MemberData(nameof(LengthTestData.ValidValues), MemberType = typeof(LengthTestData))]
        public void FromDecimeters_ValidInput_ShouldReturnObject(ValidLengthTestCase testCase)
        {
            // act
            var result = Length.FromDecimeters(testCase.Decimeters);
            
            // assert
            Assert.Equal(testCase.Millimeters, (decimal)result);
        }
        
        [Theory]
        [MemberData(nameof(LengthTestData.InvalidValues), MemberType = typeof(LengthTestData))]
        public void FromDecimeters_WrongInput_ShouldThrowException(WrongLengthTestCase testCase)
        {
            // act
            var result = Record.Exception(() => Length.FromDecimeters(testCase.Value));
            
            // assert
            Assert.Equal(typeof(ArgumentOutOfRangeException), result?.GetType());
        }
        
        [Theory]
        [MemberData(nameof(LengthTestData.ValidValues), MemberType = typeof(LengthTestData))]
        public void FromMeters_ValidInput_ShouldReturnObject(ValidLengthTestCase testCase)
        {
            // act
            var result = Length.FromMeters(testCase.Meters);
            
            // assert
            Assert.Equal(testCase.Millimeters, (decimal)result);
        }
        
        [Theory]
        [MemberData(nameof(LengthTestData.InvalidValues), MemberType = typeof(LengthTestData))]
        public void FromMeters_WrongInput_ShouldThrowException(WrongLengthTestCase testCase)
        {
            // act
            var result = Record.Exception(() => Length.FromMeters(testCase.Value));
            
            // assert
            Assert.Equal(typeof(ArgumentOutOfRangeException), result?.GetType());
        }
        
        [Theory]
        [MemberData(nameof(LengthTestData.ValidValues), MemberType = typeof(LengthTestData))]
        public void FromKilometers_ValidInput_ShouldReturnObject(ValidLengthTestCase testCase)
        {
            // act
            var result = Length.FromKilometers(testCase.Kilometers);
            
            // assert
            Assert.Equal(testCase.Millimeters, (decimal)result);
        }

        [Theory]
        [MemberData(nameof(LengthTestData.InvalidValues), MemberType = typeof(LengthTestData))]
        public void FromKilometers_WrongInput_ShouldThrowException(WrongLengthTestCase testCase)
        {
            // act
            var result = Record.Exception(() => Length.FromKilometers(testCase.Value));
            
            // assert
            Assert.Equal(typeof(ArgumentOutOfRangeException), result?.GetType());
        }
        
        [Theory]
        [MemberData(nameof(LengthTestData.ValidValues), MemberType = typeof(LengthTestData))]
        public void FromInches_ValidInput_ShouldReturnObject(ValidLengthTestCase testCase)
        {
            // act
            var result = Length.FromInches(testCase.Inches);
            
            // assert
            Assert.Equal(testCase.Millimeters, (decimal)result);
        }
        
        [Theory]
        [MemberData(nameof(LengthTestData.InvalidValues), MemberType = typeof(LengthTestData))]
        public void FromInches_WrongInput_ShouldThrowException(WrongLengthTestCase testCase)
        {
            // act
            var result = Record.Exception(() => Length.FromInches(testCase.Value));
            
            // assert
            Assert.Equal(typeof(ArgumentOutOfRangeException), result?.GetType());
        }
        
        [Theory]
        [MemberData(nameof(LengthTestData.ValidValues), MemberType = typeof(LengthTestData))]
        public void FromFoots_ValidInput_ShouldReturnObject(ValidLengthTestCase testCase)
        {
            // act
            var result = Length.FromFoots(testCase.Foots);
            
            // assert
            Assert.Equal(testCase.Millimeters, (decimal)result);
        }
        
        [Theory]
        [MemberData(nameof(LengthTestData.InvalidValues), MemberType = typeof(LengthTestData))]
        public void FromFoots_WrongInput_ShouldThrowException(WrongLengthTestCase testCase)
        {
            // act
            var result = Record.Exception(() => Length.FromFoots(testCase.Value));
            
            // assert
            Assert.Equal(typeof(ArgumentOutOfRangeException), result?.GetType());
        }
        
        [Theory]
        [MemberData(nameof(LengthTestData.ValidValues), MemberType = typeof(LengthTestData))]
        public void FromYards_ValidInput_ShouldReturnObject(ValidLengthTestCase testCase)
        {
            // act
            var result = Length.FromYards(testCase.Yards);
            
            // assert
            Assert.Equal(testCase.Millimeters, (decimal)result);
        }
        
        [Theory]
        [MemberData(nameof(LengthTestData.InvalidValues), MemberType = typeof(LengthTestData))]
        public void FromYards_WrongInput_ShouldThrowException(WrongLengthTestCase testCase)
        {
            // act
            var result = Record.Exception(() => Length.FromYards(testCase.Value));
            
            // assert
            Assert.Equal(typeof(ArgumentOutOfRangeException), result?.GetType());
        }
        
        [Theory]
        [MemberData(nameof(LengthTestData.ValidValues), MemberType = typeof(LengthTestData))]
        public void FromMiles_ValidInput_ShouldReturnObject(ValidLengthTestCase testCase)
        {
            // act
            var result = Length.FromMiles(testCase.Miles);
            
            // assert
            Assert.Equal(testCase.Millimeters, (decimal)result);
        }
        
        [Theory]
        [MemberData(nameof(LengthTestData.InvalidValues), MemberType = typeof(LengthTestData))]
        public void FromMiles_WrongInput_ShouldThrowException(WrongLengthTestCase testCase)
        {
            // act
            var result = Record.Exception(() => Length.FromMiles(testCase.Value));
            
            // assert
            Assert.Equal(typeof(ArgumentOutOfRangeException), result?.GetType());
        }
        
        [Theory]
        [MemberData(nameof(LengthTestData.ValidValues), MemberType = typeof(LengthTestData))]
        public void FromNauticalMiles_ValidInput_ShouldReturnObject(ValidLengthTestCase testCase)
        {
            // act
            var result = Length.FromNauticalMiles(testCase.NauticalMiles);
            
            // assert
            Assert.Equal(testCase.Millimeters, (decimal)result);
        }
        
        [Theory]
        [MemberData(nameof(LengthTestData.InvalidValues), MemberType = typeof(LengthTestData))]
        public void FromNauticalMiles_WrongInput_ShouldThrowException(WrongLengthTestCase testCase)
        {
            // act
            var result = Record.Exception(() => Length.FromNauticalMiles(testCase.Value));
            
            // assert
            Assert.Equal(typeof(ArgumentOutOfRangeException), result?.GetType());
        }
        
        #endregion
        
        #region TryFrom

        [Theory]
        [MemberData(nameof(LengthTestData.ValidValues), MemberType = typeof(LengthTestData))]
        public void TryFromCentimeters_ValidInput_ShouldReturnObject(ValidLengthTestCase testCase)
        {
            // act
            var result = Length.TryFromCentimeters(testCase.Centimeters, out var length);
            
            // assert
            Assert.True(result);
            Assert.Equal(testCase.Millimeters, (decimal)length);
        }

        [Theory]
        [MemberData(nameof(LengthTestData.InvalidValues), MemberType = typeof(LengthTestData))]
        public void TryFromCentimeters_WrongInput_ShouldReturnFalse(WrongLengthTestCase testCase)
        {
            // act
            var result = Length.TryFromCentimeters(testCase.Value, out var length);
            
            // assert
            Assert.False(result);
            Assert.Equal(default, length);
        }
        
        [Theory]
        [MemberData(nameof(LengthTestData.ValidValues), MemberType = typeof(LengthTestData))]
        public void TryFromDecimeters_ValidInput_ShouldReturnObject(ValidLengthTestCase testCase)
        {
            // act
            var result = Length.TryFromDecimeters(testCase.Decimeters, out var length);
            
            // assert
            Assert.True(result);
            Assert.Equal(testCase.Millimeters, (decimal)length);
        }

        [Theory]
        [MemberData(nameof(LengthTestData.InvalidValues), MemberType = typeof(LengthTestData))]
        public void TryFromDecimeters_WrongInput_ShouldReturnFalse(WrongLengthTestCase testCase)
        {
            // act
            var result = Length.TryFromDecimeters(testCase.Value, out var length);
            
            // assert
            Assert.False(result);
            Assert.Equal(default, length);
        }
        
        [Theory]
        [MemberData(nameof(LengthTestData.ValidValues), MemberType = typeof(LengthTestData))]
        public void TryFromMeters_ValidInput_ShouldReturnObject(ValidLengthTestCase testCase)
        {
            // act
            var result = Length.TryFromMeters(testCase.Meters, out var length);
            
            // assert
            Assert.True(result);
            Assert.Equal(testCase.Millimeters, (decimal)length);
        }
        
        [Theory]
        [MemberData(nameof(LengthTestData.InvalidValues), MemberType = typeof(LengthTestData))]
        public void TryFromMeters_WrongInput_ShouldReturnFalse(WrongLengthTestCase testCase)
        {
            // act
            var result = Length.TryFromMeters(testCase.Value, out var length);
            
            // assert
            Assert.False(result);
            Assert.Equal(default, length);
        }
        
        [Theory]
        [MemberData(nameof(LengthTestData.ValidValues), MemberType = typeof(LengthTestData))]
        public void TryFromKilometers_ValidInput_ShouldReturnObject(ValidLengthTestCase testCase)
        {
            // act
            var result = Length.TryFromKilometers(testCase.Kilometers, out var length);
            
            // assert
            Assert.True(result);
            Assert.Equal(testCase.Millimeters, (decimal)length);
        }
        
        [Theory]
        [MemberData(nameof(LengthTestData.InvalidValues), MemberType = typeof(LengthTestData))]
        public void TryFromKilometers_WrongInput_ShouldReturnFalse(WrongLengthTestCase testCase)
        {
            // act
            var result = Length.TryFromKilometers(testCase.Value, out var length);
            
            // assert
            Assert.False(result);
            Assert.Equal(default, length);
        }
        
        [Theory]
        [MemberData(nameof(LengthTestData.ValidValues), MemberType = typeof(LengthTestData))]
        public void TryFromInches_ValidInput_ShouldReturnObject(ValidLengthTestCase testCase)
        {
            // act
            var result = Length.TryFromInches(testCase.Inches, out var length);
            
            // assert
            Assert.True(result);
            Assert.Equal(testCase.Millimeters, (decimal)length);
        }
        
        [Theory]
        [MemberData(nameof(LengthTestData.InvalidValues), MemberType = typeof(LengthTestData))]
        public void TryFromInches_WrongInput_ShouldReturnFalse(WrongLengthTestCase testCase)
        {
            // act
            var result = Length.TryFromInches(testCase.Value, out var length);
            
            // assert
            Assert.False(result);
            Assert.Equal(default, length);
        }
        
        [Theory]
        [MemberData(nameof(LengthTestData.ValidValues), MemberType = typeof(LengthTestData))]
        public void TryFromFoots_ValidInput_ShouldReturnObject(ValidLengthTestCase testCase)
        {
            // act
            var result = Length.TryFromFoots(testCase.Foots, out var length);
            
            // assert
            Assert.True(result);
            Assert.Equal(testCase.Millimeters, (decimal)length);
        }
        
        [Theory]
        [MemberData(nameof(LengthTestData.InvalidValues), MemberType = typeof(LengthTestData))]
        public void TryFromFoots_WrongInput_ShouldReturnFalse(WrongLengthTestCase testCase)
        {
            // act
            var result = Length.TryFromFoots(testCase.Value, out var length);
            
            // assert
            Assert.False(result);
            Assert.Equal(default, length);
        }
        
        [Theory]
        [MemberData(nameof(LengthTestData.ValidValues), MemberType = typeof(LengthTestData))]
        public void TryFromYards_ValidInput_ShouldReturnObject(ValidLengthTestCase testCase)
        {
            // act
            var result = Length.TryFromYards(testCase.Yards, out var length);
            
            // assert
            Assert.True(result);
            Assert.Equal(testCase.Millimeters, (decimal)length);
        }
        
        [Theory]
        [MemberData(nameof(LengthTestData.InvalidValues), MemberType = typeof(LengthTestData))]
        public void TryFromYards_WrongInput_ShouldReturnFalse(WrongLengthTestCase testCase)
        {
            // act
            var result = Length.TryFromYards(testCase.Value, out var length);
            
            // assert
            Assert.False(result);
            Assert.Equal(default, length);
        }
        
        [Theory]
        [MemberData(nameof(LengthTestData.ValidValues), MemberType = typeof(LengthTestData))]
        public void TryFromMiles_ValidInput_ShouldReturnObject(ValidLengthTestCase testCase)
        {
            // act
            var result = Length.TryFromMiles(testCase.Miles, out var length);
            
            // assert
            Assert.True(result);
            Assert.Equal(testCase.Millimeters, (decimal)length);
        }
        
        [Theory]
        [MemberData(nameof(LengthTestData.InvalidValues), MemberType = typeof(LengthTestData))]
        public void TryFromMiles_WrongInput_ShouldReturnFalse(WrongLengthTestCase testCase)
        {
            // act
            var result = Length.TryFromMiles(testCase.Value, out var length);
            
            // assert
            Assert.False(result);
            Assert.Equal(default, length);
        }
        
        [Theory]
        [MemberData(nameof(LengthTestData.ValidValues), MemberType = typeof(LengthTestData))]
        public void TryFromNauticalMiles_ValidInput_ShouldReturnObject(ValidLengthTestCase testCase)
        {
            // act
            var result = Length.TryFromNauticalMiles(testCase.NauticalMiles, out var length);
            
            // assert
            Assert.True(result);
            Assert.Equal(testCase.Millimeters, (decimal)length);
        }
        
        [Theory]
        [MemberData(nameof(LengthTestData.InvalidValues), MemberType = typeof(LengthTestData))]
        public void TryFromNauticalMiles_WrongInput_ShouldReturnFalse(WrongLengthTestCase testCase)
        {
            // act
            var result = Length.TryFromNauticalMiles(testCase.Value, out var length);
            
            // assert
            Assert.False(result);
            Assert.Equal(default, length);
        }
        
        #endregion
    }
}
