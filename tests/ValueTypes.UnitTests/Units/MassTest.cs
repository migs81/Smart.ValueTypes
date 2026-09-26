using System;
using Smart.ValueTypes.Types.Units;
using Smart.ValueTypes.UnitTests.TestData;
using Xunit;

namespace Smart.ValueTypes.UnitTests.Units
{
    public class MassTest
    {
        #region constructor

        [Fact]
        public void Constructor_NoInput_ShouldReturnDefaultObject()
        {
            // arrange
            var expected = default(Mass);
            
            // act
            var result = new Mass();
            
            // assert
            Assert.Equal(expected, result);
            Assert.Equal(0m, result.Kilograms);
            Assert.Equal(0m, result.Tonnes);
            Assert.Equal(0m, result.Ounces);
            Assert.Equal(0m, result.Pounds);
            Assert.Equal(0m, result.Stones);
            Assert.Equal(0m, result.UsShortTons);
            Assert.Equal(0m, result.UkLongTons);
        }

        [Theory]
        [MemberData(nameof(MassTestData.ExtremeValues), MemberType = typeof(MassTestData))]
        [MemberData(nameof(MassTestData.ValidValues), MemberType = typeof(MassTestData))]
        public void Constructor_ValidInput_ShouldReturnObject(ValidMassTestCase testCase)
        {
            // act
            var result = new Mass(testCase.Grams);
            
            // assert
            Assert.Equal(testCase.Grams, (decimal)result);
            Assert.InRange(result.Kilograms, testCase.Kilograms - 0.000000000001m, result.Kilograms);
            Assert.InRange(result.Tonnes, testCase.Tonnes - 0.000000000001m, result.Tonnes);
            Assert.InRange(result.Ounces, testCase.Ounces - 0.000000000001m, result.Ounces);
            Assert.InRange(result.Pounds, testCase.Pounds - 0.000000000001m, result.Pounds);
            Assert.InRange(result.Stones, testCase.Stones - 0.000000000001m, result.Stones);
            Assert.InRange(result.UsShortTons, testCase.UsShortTons - 0.000000000001m, result.UsShortTons);
            Assert.InRange(result.UkLongTons , testCase.UkLongTons - 0.000000000001m, result.UkLongTons);
        }
        
        #endregion
        
        #region From

        [Theory]
        [MemberData(nameof(MassTestData.ValidValues), MemberType = typeof(MassTestData))]
        public void FromKilograms_ValidInput_ShouldReturnObject(ValidMassTestCase testCase)
        {
            // act
            var result = Mass.FromKilograms(testCase.Kilograms);
            
            // assert
            Assert.Equal(testCase.Grams, (decimal)result);
        }

        [Theory]
        [MemberData(nameof(MassTestData.InvalidValues), MemberType = typeof(MassTestData))]
        public void FromKilograms_WrongInput_ShouldThrowException(WrongMassTestCase testCase)
        {
            // act
            var result = Record.Exception(() => Mass.FromKilograms(testCase.Value));
            
            // assert
            Assert.Equal(typeof(ArgumentOutOfRangeException), result?.GetType());
        }

        [Theory]
        [MemberData(nameof(MassTestData.ValidValues), MemberType = typeof(MassTestData))]
        public void FromTonnes_ValidInput_ShouldReturnObject(ValidMassTestCase testCase)
        {
            // act
            var result = Mass.FromTonnes(testCase.Tonnes);
            
            // assert
            Assert.Equal(testCase.Grams, (decimal)result);
        }
        
        [Theory]
        [MemberData(nameof(MassTestData.InvalidValues), MemberType = typeof(MassTestData))]
        public void FromTonnes_WrongInput_ShouldThrowException(WrongMassTestCase testCase)
        {
            // act
            var result = Record.Exception(() => Mass.FromTonnes(testCase.Value));
            
            // assert
            Assert.Equal(typeof(ArgumentOutOfRangeException), result?.GetType());
        }
        
        [Theory]
        [MemberData(nameof(MassTestData.ValidValues), MemberType = typeof(MassTestData))]
        public void FromOunces_ValidInput_ShouldReturnObject(ValidMassTestCase testCase)
        {
            // act
            var result = Mass.FromOunces(testCase.Ounces);
            
            // assert
            Assert.Equal(testCase.Grams, (decimal)result);
        }
        
        [Theory]
        [MemberData(nameof(MassTestData.InvalidValues), MemberType = typeof(MassTestData))]
        public void FromOunces_WrongInput_ShouldThrowException(WrongMassTestCase testCase)
        {
            // act
            var result = Record.Exception(() => Mass.FromOunces(testCase.Value));
            
            // assert
            Assert.Equal(typeof(ArgumentOutOfRangeException), result?.GetType());
        }
        
        [Theory]
        [MemberData(nameof(MassTestData.ValidValues), MemberType = typeof(MassTestData))]
        public void FromPounds_ValidInput_ShouldReturnObject(ValidMassTestCase testCase)
        {
            // act
            var result = Mass.FromPounds(testCase.Pounds);
            
            // assert
            Assert.Equal(testCase.Grams, (decimal)result);
        }

        [Theory]
        [MemberData(nameof(MassTestData.InvalidValues), MemberType = typeof(MassTestData))]
        public void FromPounds_WrongInput_ShouldThrowException(WrongMassTestCase testCase)
        {
            // act
            var result = Record.Exception(() => Mass.FromPounds(testCase.Value));
            
            // assert
            Assert.Equal(typeof(ArgumentOutOfRangeException), result?.GetType());
        }
        
        [Theory]
        [MemberData(nameof(MassTestData.ValidValues), MemberType = typeof(MassTestData))]
        public void FromStones_ValidInput_ShouldReturnObject(ValidMassTestCase testCase)
        {
            // act
            var result = Mass.FromStones(testCase.Stones);
            
            // assert
            Assert.Equal(testCase.Grams, (decimal)result);
        }
        
        [Theory]
        [MemberData(nameof(MassTestData.InvalidValues), MemberType = typeof(MassTestData))]
        public void FromStones_WrongInput_ShouldThrowException(WrongMassTestCase testCase)
        {
            // act
            var result = Record.Exception(() => Mass.FromStones(testCase.Value));
            
            // assert
            Assert.Equal(typeof(ArgumentOutOfRangeException), result?.GetType());
        }
        
        [Theory]
        [MemberData(nameof(MassTestData.ValidValues), MemberType = typeof(MassTestData))]
        public void FromUsShortTons_ValidInput_ShouldReturnObject(ValidMassTestCase testCase)
        {
            // act
            var result = Mass.FromUsShortTons(testCase.UsShortTons);
            
            // assert
            Assert.Equal(testCase.Grams, (decimal)result);
        }
        
        [Theory]
        [MemberData(nameof(MassTestData.InvalidValues), MemberType = typeof(MassTestData))]
        public void FromUsShortTons_WrongInput_ShouldThrowException(WrongMassTestCase testCase)
        {
            // act
            var result = Record.Exception(() => Mass.FromUsShortTons(testCase.Value));
            
            // assert
            Assert.Equal(typeof(ArgumentOutOfRangeException), result?.GetType());
        }
        
        [Theory]
        [MemberData(nameof(MassTestData.ValidValues), MemberType = typeof(MassTestData))]
        public void FromUkLongTons_ValidInput_ShouldReturnObject(ValidMassTestCase testCase)
        {
            // act
            var result = Mass.FromUkLongTons(testCase.UkLongTons);
            
            // assert
            Assert.Equal(testCase.Grams, (decimal)result);
        }
        
        [Theory]
        [MemberData(nameof(MassTestData.InvalidValues), MemberType = typeof(MassTestData))]
        public void FromUkLongTons_WrongInput_ShouldThrowException(WrongMassTestCase testCase)
        {
            // act
            var result = Record.Exception(() => Mass.FromUkLongTons(testCase.Value));
            
            // assert
            Assert.Equal(typeof(ArgumentOutOfRangeException), result?.GetType());
        }
        
        #endregion
        
        #region TryFrom

        [Theory]
        [MemberData(nameof(MassTestData.ValidValues), MemberType = typeof(MassTestData))]
        public void TryFromKilograms_ValidInput_ShouldReturnObject(ValidMassTestCase testCase)
        {
            // act
            var result = Mass.TryFromKilograms(testCase.Kilograms, out var mass);
            
            // assert
            Assert.True(result);
            Assert.Equal(testCase.Grams, (decimal)mass);
        }

        [Theory]
        [MemberData(nameof(MassTestData.InvalidValues), MemberType = typeof(MassTestData))]
        public void TryFromKilograms_WrongInput_ShouldReturnFalse(WrongMassTestCase testCase)
        {
            // act
            var result = Mass.TryFromKilograms(testCase.Value, out var mass);
            
            // assert
            Assert.False(result);
            Assert.Equal(default, mass);
        }
        
        [Theory]
        [MemberData(nameof(MassTestData.ValidValues), MemberType = typeof(MassTestData))]
        public void TryFromTonnes_ValidInput_ShouldReturnObject(ValidMassTestCase testCase)
        {
            // act
            var result = Mass.TryFromTonnes(testCase.Tonnes, out var mass);
            
            // assert
            Assert.True(result);
            Assert.Equal(testCase.Grams, (decimal)mass);
        }

        [Theory]
        [MemberData(nameof(MassTestData.InvalidValues), MemberType = typeof(MassTestData))]
        public void TryFromTonnes_WrongInput_ShouldReturnFalse(WrongMassTestCase testCase)
        {
            // act
            var result = Mass.TryFromTonnes(testCase.Value, out var mass);
            
            // assert
            Assert.False(result);
            Assert.Equal(default, mass);
        }
        
        [Theory]
        [MemberData(nameof(MassTestData.ValidValues), MemberType = typeof(MassTestData))]
        public void TryFromOunces_ValidInput_ShouldReturnObject(ValidMassTestCase testCase)
        {
            // act
            var result = Mass.TryFromOunces(testCase.Ounces, out var mass);
            
            // assert
            Assert.True(result);
            Assert.Equal(testCase.Grams, (decimal)mass);
        }
        
        [Theory]
        [MemberData(nameof(MassTestData.InvalidValues), MemberType = typeof(MassTestData))]
        public void TryFromOunces_WrongInput_ShouldReturnFalse(WrongMassTestCase testCase)
        {
            // act
            var result = Mass.TryFromOunces(testCase.Value, out var mass);
            
            // assert
            Assert.False(result);
            Assert.Equal(default, mass);
        }
        
        [Theory]
        [MemberData(nameof(MassTestData.ValidValues), MemberType = typeof(MassTestData))]
        public void TryFromPounds_ValidInput_ShouldReturnObject(ValidMassTestCase testCase)
        {
            // act
            var result = Mass.TryFromPounds(testCase.Pounds, out var mass);
            
            // assert
            Assert.True(result);
            Assert.Equal(testCase.Grams, (decimal)mass);
        }
        
        [Theory]
        [MemberData(nameof(MassTestData.InvalidValues), MemberType = typeof(MassTestData))]
        public void TryFromPounds_WrongInput_ShouldReturnFalse(WrongMassTestCase testCase)
        {
            // act
            var result = Mass.TryFromPounds(testCase.Value, out var mass);
            
            // assert
            Assert.False(result);
            Assert.Equal(default, mass);
        }
        
        [Theory]
        [MemberData(nameof(MassTestData.ValidValues), MemberType = typeof(MassTestData))]
        public void TryFromStones_ValidInput_ShouldReturnObject(ValidMassTestCase testCase)
        {
            // act
            var result = Mass.TryFromStones(testCase.Stones, out var mass);
            
            // assert
            Assert.True(result);
            Assert.Equal(testCase.Grams, (decimal)mass);
        }
        
        [Theory]
        [MemberData(nameof(MassTestData.InvalidValues), MemberType = typeof(MassTestData))]
        public void TryFromStones_WrongInput_ShouldReturnFalse(WrongMassTestCase testCase)
        {
            // act
            var result = Mass.TryFromStones(testCase.Value, out var mass);
            
            // assert
            Assert.False(result);
            Assert.Equal(default, mass);
        }
        
        [Theory]
        [MemberData(nameof(MassTestData.ValidValues), MemberType = typeof(MassTestData))]
        public void TryFromUsShortTons_ValidInput_ShouldReturnObject(ValidMassTestCase testCase)
        {
            // act
            var result = Mass.TryFromUsShortTons(testCase.UsShortTons, out var mass);
            
            // assert
            Assert.True(result);
            Assert.Equal(testCase.Grams, (decimal)mass);
        }
        
        [Theory]
        [MemberData(nameof(MassTestData.InvalidValues), MemberType = typeof(MassTestData))]
        public void TryFromUsShortTons_WrongInput_ShouldReturnFalse(WrongMassTestCase testCase)
        {
            // act
            var result = Mass.TryFromUsShortTons(testCase.Value, out var mass);
            
            // assert
            Assert.False(result);
            Assert.Equal(default, mass);
        }
        
        [Theory]
        [MemberData(nameof(MassTestData.ValidValues), MemberType = typeof(MassTestData))]
        public void TryFromUkLongTons_ValidInput_ShouldReturnObject(ValidMassTestCase testCase)
        {
            // act
            var result = Mass.TryFromUkLongTons(testCase.UkLongTons, out var mass);
            
            // assert
            Assert.True(result);
            Assert.Equal(testCase.Grams, (decimal)mass);
        }
        
        [Theory]
        [MemberData(nameof(MassTestData.InvalidValues), MemberType = typeof(MassTestData))]
        public void TryFromUkLongTons_WrongInput_ShouldReturnFalse(WrongMassTestCase testCase)
        {
            // act
            var result = Mass.TryFromUkLongTons(testCase.Value, out var mass);
            
            // assert
            Assert.False(result);
            Assert.Equal(default, mass);
        }
        
        #endregion
    }
}
