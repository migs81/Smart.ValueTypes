using System;
using Smart.ValueTypes.Interfaces;

namespace Smart.ValueTypes.Types.Units
{
    /// <summary>
    /// Value type for representing and calculating masses (e.g., grams, kilograms, pounds, ounces)
    /// with precision up to 12 decimal places.
    /// </summary>
    /// <seealso cref="IValueType{TValue,TThis}" />
    public readonly record struct Mass : IValueType<decimal, Mass>
    {
        #region fields
        
        private readonly decimal _value;
        
        private const string OutOfRangeMessage = "The specified mass is too large.";
        private const decimal GramsPerKilogram = 1_000m;
        private const decimal GramsPerTonnes = 1_000_000m;
        private const decimal GramsPerOunce = 28.3495m;
        private const decimal GramsPerPound = 453.592m;
        private const decimal GramsPerStone = 6350.29m;
        private const decimal GramsPerUsShortTon = 907_185m;
        private const decimal GramsPerUkLongTon = 1_016_047m;

        private const decimal MaxKilograms = decimal.MaxValue / GramsPerKilogram;
        private const decimal MaxTonnes = decimal.MaxValue / GramsPerTonnes;
        private const decimal MaxOunces = decimal.MaxValue / GramsPerOunce;
        private const decimal MaxPounds = decimal.MaxValue / GramsPerPound;
        private const decimal MaxStones = decimal.MaxValue / GramsPerStone;
        private const decimal MaxUsShortTons = decimal.MaxValue / GramsPerUsShortTon;
        private const decimal MaxUkLongTons = decimal.MaxValue / GramsPerUkLongTon;

        #endregion

        #region properties

        public decimal Kilograms => decimal.Round(_value / GramsPerKilogram, 12);
        public decimal Tonnes => decimal.Round(_value / GramsPerTonnes, 12);

        public decimal Ounces => decimal.Round(_value / GramsPerOunce, 12);
        public decimal Pounds => decimal.Round(_value / GramsPerPound, 12);
        public decimal Stones => decimal.Round(_value / GramsPerStone, 12);
        
        public decimal UsShortTons => decimal.Round(_value / GramsPerUsShortTon, 12);
        public decimal UkLongTons => decimal.Round(_value / GramsPerUkLongTon, 12);
        
        #endregion

        #region constructor
        
        /// <summary>
        /// Initializes a new instance of the <see cref="Mass"/> struct.
        /// </summary>
        /// <param name="grams"></param>
        public Mass(decimal grams) => _value = grams;

        #endregion
        
        #region operator

        public static bool operator ==(Mass left, decimal right) => left.Equals(right);
        public static bool operator !=(Mass left, decimal right) => !left.Equals(right);

        public static implicit operator decimal(Mass byteSize) => byteSize._value;
        public static implicit operator Mass(decimal value) => new(value);

        #endregion

        #region public methods

        /// <summary>
        /// Creates a Mass value from a value specified in grams.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static Mass FromGrams(decimal value) => new(value);

        /// <summary>
        /// Creates a Mass value from a value specified in kilograms.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Throws if the provided value is too large and would cause an overflow when converted to grams.
        /// </exception>
        public static Mass FromKilograms(decimal value)
        {
            if (value is > MaxKilograms or < -MaxKilograms)
                throw new ArgumentOutOfRangeException(nameof(value), value, OutOfRangeMessage);

            var grams = decimal.Round(value * GramsPerKilogram, 12);
            return new Mass(grams);
        }

        /// <summary>
        /// Creates a Mass value from a value specified in tonnes.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Throws if the provided value is too large and would cause an overflow when converted to grams.
        /// </exception>
        public static Mass FromTonnes(decimal value)
        {
            if (value is > MaxTonnes or < -MaxTonnes)
                throw new ArgumentOutOfRangeException(nameof(value), value, OutOfRangeMessage);

            var grams = decimal.Round(value * GramsPerTonnes, 12);
            return new Mass(grams);
        }

        /// <summary>
        /// Creates a Mass value from a value specified in ounces.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Throws if the provided value is too large and would cause an overflow when converted to grams.
        /// </exception>
        public static Mass FromOunces(decimal value)
        {
            if (value is > MaxOunces or < -MaxOunces)
                throw new ArgumentOutOfRangeException(nameof(value), value, OutOfRangeMessage);

            var grams = decimal.Round(value * GramsPerOunce, 12);
            return new Mass(grams);
        }

        /// <summary>
        /// Creates a Mass value from a value specified in pounds.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Throws if the provided value is too large and would cause an overflow when converted to grams.
        /// </exception>
        public static Mass FromPounds(decimal value)
        {
            if (value is > MaxPounds or < -MaxPounds)
                throw new ArgumentOutOfRangeException(nameof(value), value, OutOfRangeMessage);

            var grams = decimal.Round(decimal.Round(value * GramsPerPound, 12), 12);
            return new Mass(grams);
        }

        /// <summary>
        /// Creates a Mass value from a value specified in stones.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Throws if the provided value is too large and would cause an overflow when converted to grams.
        /// </exception>
        public static Mass FromStones(decimal value)
        {
            if (value is > MaxStones or < -MaxStones)
                throw new ArgumentOutOfRangeException(nameof(value), value, OutOfRangeMessage);

            var grams = decimal.Round(value * GramsPerStone, 12);
            return new Mass(grams);
        }

        /// <summary>
        /// Creates a Mass value from a value specified in short tons.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Throws if the provided value is too large and would cause an overflow when converted to grams.
        /// </exception>
        public static Mass FromUsShortTons(decimal value)
        {
            if (value is > MaxUsShortTons or < -MaxUsShortTons)
                throw new ArgumentOutOfRangeException(nameof(value), value, OutOfRangeMessage);

            var grams = decimal.Round(value * GramsPerUsShortTon, 12);
            return new Mass(grams);
        }
        
        /// <summary>
        /// Creates a Mass value from a value specified in long tons.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Throws if the provided value is too large and would cause an overflow when converted to grams.
        /// </exception>
        public static Mass FromUkLongTons(decimal value)
        {
            if (value is > MaxUkLongTons or < -MaxUkLongTons)
                throw new ArgumentOutOfRangeException(nameof(value), value, OutOfRangeMessage);

            var grams = decimal.Round(value * GramsPerUkLongTon, 12);
            return new Mass(grams);
        }

        /// <summary>
        /// Attempts to create a Mass value from a value specified in kilograms.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="output"></param>
        /// <returns>
        /// <c>true</c> if the value is within the supported range and a Mass value is successfully created.
        /// <c>false</c> if the value is out of range or if an error occurs during the conversion.
        /// </returns>
        public static bool TryFromKilograms(decimal value, out Mass output)
        {
            try
            {
                // out of range?
                if (value is > MaxKilograms or < -MaxKilograms)
                {
                    output = default;
                    return false;
                }

                var grams = decimal.Round(value * GramsPerKilogram, 12);
                output = new Mass(grams);
                return true;
            }
            catch
            {
                output = default;
                return false;
            }
        }
        
        /// <summary>
        /// Attempts to create a Mass value from a value specified in tonnes.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="output"></param>
        /// <returns>
        /// <c>true</c> if the value is within the supported range and a Mass value is successfully created.
        /// <c>false</c> if the value is out of range or if an error occurs during the conversion.
        /// </returns>
        public static bool TryFromTonnes(decimal value, out Mass output)
        {
            try
            {
                // out of range?
                if (value is > MaxTonnes or < -MaxTonnes)
                {
                    output = default;
                    return false;
                }
                    

                var grams = decimal.Round(value * GramsPerTonnes, 12);
                output = new Mass(grams);
                return true;
            }
            catch
            {
                output = default;
                return false;
            }
        }
        
        /// <summary>
        /// Attempts to create a Mass value from a value specified in ounces.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="output"></param>
        /// <returns>
        /// <c>true</c> if the value is within the supported range and a Mass value is successfully created.
        /// <c>false</c> if the value is out of range or if an error occurs during the conversion.
        /// </returns>
        public static bool TryFromOunces(decimal value, out Mass output)
        {
            try
            {
                // out of range?
                if (value is > MaxOunces or < -MaxOunces)
                {
                    output = default;
                    return false;
                }
                
                var grams = decimal.Round(value * GramsPerOunce, 12);
                output = new Mass(grams);
                return true;
            }
            catch
            {
                output = default;
                return false;
            }
        }
        
        /// <summary>
        /// Attempts to create a Mass value from a value specified in pounds.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="output"></param>
        /// <returns>
        /// <c>true</c> if the value is within the supported range and a Mass value is successfully created.
        /// <c>false</c> if the value is out of range or if an error occurs during the conversion.
        /// </returns>
        public static bool TryFromPounds(decimal value, out Mass output)
        {
            try
            {
                // out of range?
                if (value is > MaxPounds or < -MaxPounds)
                {
                    output = default;
                    return false;
                }

                var grams = decimal.Round(value * GramsPerPound, 12);
                output = new Mass(grams);
                return true;
            }
            catch
            {
                output = default;
                return false;
            }
        }
        
        /// <summary>
        /// Attempts to create a Mass value from a value specified in stones.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="output"></param>
        /// <returns>
        /// <c>true</c> if the value is within the supported range and a Mass value is successfully created.
        /// <c>false</c> if the value is out of range or if an error occurs during the conversion.
        /// </returns>
        public static bool TryFromStones(decimal value, out Mass output)
        {
            try
            {
                // out of range?
                if (value is > MaxStones or < -MaxStones)
                {
                    output = default;
                    return false;
                }

                var grams = decimal.Round(value * GramsPerStone, 12);
                output = new Mass(grams);
                return true;
            }
            catch
            {
                output = default;
                return false;
            }
        }
        
        /// <summary>
        /// Attempts to create a Mass value from a value specified in US short tons.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="output"></param>
        /// <returns>
        /// <c>true</c> if the value is within the supported range and a Mass value is successfully created.
        /// <c>false</c> if the value is out of range or if an error occurs during the conversion.
        /// </returns>
        public static bool TryFromUsShortTons(decimal value, out Mass output)
        {
            try
            {
                // out of range?
                if (value is > MaxUsShortTons or < -MaxUsShortTons)
                {
                    output = default;
                    return false;
                }

                var grams = decimal.Round(value * GramsPerUsShortTon, 12);
                output = new Mass(grams);
                return true;
            }
            catch
            {
                output = default;
                return false;
            }
        }
        
        /// <summary>
        /// Attempts to create a Mass value from a value specified in UK long tons.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="output"></param>
        /// <returns>
        /// <c>true</c> if the value is within the supported range and a Mass value is successfully created.
        /// <c>false</c> if the value is out of range or if an error occurs during the conversion.
        /// </returns>
        public static bool TryFromUkLongTons(decimal value, out Mass output)
        {
            try
            {
                // out of range?
                if (value is > MaxUkLongTons or < -MaxUkLongTons)
                {
                    output = default;
                    return false;
                }

                var grams = decimal.Round(value * GramsPerUkLongTon, 12);
                output = new Mass(grams);
                return true;
            }
            catch
            {
                output = default;
                return false;
            }
        }
        
        #endregion
    }
}
