using System;
using Smart.ValueTypes.Interfaces;

namespace Smart.ValueTypes.Types.Units
{
    /// <summary>
    /// Value type for representing and calculating lengths (e.g., millimeters, centimeters, decimeters, inches, yards ...)
    /// with precision up to 12 decimal places.
    /// </summary>
    /// <seealso cref="IValueType{TValue,TThis}" />
    public readonly record struct Length : IValueType<decimal, Length>
    {
        #region fields
        
        private readonly decimal _value;
        
        private const string OutOfRangeMessage = "The specified length is too large.";
        private const decimal MillimeterPerCentimeter = 10m;
        private const decimal MillimeterPerDecimeter = 100m;
        private const decimal MillimeterPerMeter = 1_000m;
        private const decimal MillimeterPerKilometer = 1_000_000m;
        private const decimal MillimeterPerInch = 25.4m;
        private const decimal MillimeterPerFoot = 304.8m;
        private const decimal MillimeterPerYard = 914.4m;
        private const decimal MillimeterPerMile = 1_609_344m;
        private const decimal MillimeterPerNauticalMile = 1_852_000m;
        
        private const decimal MaxCentimeters = decimal.MaxValue / MillimeterPerCentimeter;
        private const decimal MaxDecimeters = decimal.MaxValue / MillimeterPerDecimeter;
        private const decimal MaxMeters = decimal.MaxValue / MillimeterPerMeter;
        private const decimal MaxKilometers = decimal.MaxValue / MillimeterPerKilometer;
        private const decimal MaxInches = decimal.MaxValue / MillimeterPerInch;
        private const decimal MaxFoots = decimal.MaxValue / MillimeterPerFoot;
        private const decimal MaxYards = decimal.MaxValue / MillimeterPerYard;
        private const decimal MaxMiles = decimal.MaxValue / MillimeterPerMile;
        private const decimal MaxNauticalMiles = decimal.MaxValue / MillimeterPerNauticalMile;

        #endregion

        #region properties

        public decimal Centimeters => decimal.Round(_value / MillimeterPerCentimeter, 12);
        public decimal Decimeters => decimal.Round(_value / MillimeterPerDecimeter, 12);
        public decimal Meters => decimal.Round(_value / MillimeterPerMeter, 12);
        public decimal Kilometers => decimal.Round(_value / MillimeterPerKilometer, 12);

        public decimal Inches => decimal.Round(_value / MillimeterPerInch, 12);
        public decimal Foots => decimal.Round(_value / MillimeterPerFoot, 12);
        public decimal Yards => decimal.Round(_value / MillimeterPerYard, 12);
        public decimal Miles => decimal.Round(_value / MillimeterPerMile, 12);
        
        public decimal NauticalMiles => decimal.Round(_value / MillimeterPerNauticalMile, 12);
        
        #endregion

        #region constructor
        
        /// <summary>
        /// Initializes a new instance of the <see cref="Length"/> struct.
        /// </summary>
        /// <param name="millimeter"></param>
        public Length(decimal millimeter) => _value = millimeter;

        #endregion
        
        #region operator

        public static bool operator ==(Length left, decimal right) => left.Equals(right);
        public static bool operator !=(Length left, decimal right) => !left.Equals(right);

        public static implicit operator decimal(Length byteSize) => byteSize._value;
        public static implicit operator Length(decimal value) => new(value);

        #endregion

        #region public methods

        /// <summary>
        /// Creates a Length value from a value specified in millimeters.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static Length FromMillimeters(decimal value) => new(value);

        /// <summary>
        /// Creates a Length value from a value specified in centimeters.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Throws if the provided value is too large and would cause an overflow when converted to millimeters.
        /// </exception>
        public static Length FromCentimeters(decimal value)
        {
            if (value is > MaxCentimeters or < -MaxCentimeters)
                throw new ArgumentOutOfRangeException(nameof(value), value, OutOfRangeMessage);

            var millimeters = decimal.Round(value * MillimeterPerCentimeter, 12);
            return new Length(millimeters);
        }

        /// <summary>
        /// Creates a Length value from a value specified in decimeters.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Throws if the provided value is too large and would cause an overflow when converted to millimeters.
        /// </exception>
        public static Length FromDecimeters(decimal value)
        {
            if (value is > MaxDecimeters or < -MaxDecimeters)
                throw new ArgumentOutOfRangeException(nameof(value), value, OutOfRangeMessage);

            var millimeters = decimal.Round(value * MillimeterPerDecimeter, 12);
            return new Length(millimeters);
        }

        /// <summary>
        /// Creates a Length value from a value specified in meters.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Throws if the provided value is too large and would cause an overflow when converted to millimeters.
        /// </exception>
        public static Length FromMeters(decimal value)
        {
            if (value is > MaxMeters or < -MaxMeters)
                throw new ArgumentOutOfRangeException(nameof(value), value, OutOfRangeMessage);

            var millimeters = decimal.Round(value * MillimeterPerMeter, 12);
            return new Length(millimeters);
        }
        
        /// <summary>
        /// Creates a Length value from a value specified in kilometers.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Throws if the provided value is too large and would cause an overflow when converted to millimeters.
        /// </exception>
        public static Length FromKilometers(decimal value)
        {
            if (value is > MaxKilometers or < -MaxKilometers)
                throw new ArgumentOutOfRangeException(nameof(value), value, OutOfRangeMessage);

            var millimeters = decimal.Round(value * MillimeterPerKilometer, 12);
            return new Length(millimeters);
        }
        
        /// <summary>
        /// Creates a Length value from a value specified in inches.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Throws if the provided value is too large and would cause an overflow when converted to millimeters.
        /// </exception>
        public static Length FromInches(decimal value)
        {
            if (value is > MaxInches or < -MaxInches)
                throw new ArgumentOutOfRangeException(nameof(value), value, OutOfRangeMessage);

            var millimeters = decimal.Round(value * MillimeterPerInch, 12);
            return new Length(millimeters);
        }

        /// <summary>
        /// Creates a Length value from a value specified in foots.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Throws if the provided value is too large and would cause an overflow when converted to millimeters.
        /// </exception>
        public static Length FromFoots(decimal value)
        {
            if (value is > MaxFoots or < -MaxFoots)
                throw new ArgumentOutOfRangeException(nameof(value), value, OutOfRangeMessage);

            var millimeters = decimal.Round(decimal.Round(value * MillimeterPerFoot, 12), 12);
            return new Length(millimeters);
        }

        /// <summary>
        /// Creates a Length value from a value specified in yards.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Throws if the provided value is too large and would cause an overflow when converted to millimeters.
        /// </exception>
        public static Length FromYards(decimal value)
        {
            if (value is > MaxYards or < -MaxYards)
                throw new ArgumentOutOfRangeException(nameof(value), value, OutOfRangeMessage);

            var millimeters = decimal.Round(value * MillimeterPerYard, 12);
            return new Length(millimeters);
        }

        /// <summary>
        /// Creates a Length value from a value specified in miles.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Throws if the provided value is too large and would cause an overflow when converted to millimeters.
        /// </exception>
        public static Length FromMiles(decimal value)
        {
            if (value is > MaxMiles or < -MaxMiles)
                throw new ArgumentOutOfRangeException(nameof(value), value, OutOfRangeMessage);

            var millimeters = decimal.Round(value * MillimeterPerMile, 12);
            return new Length(millimeters);
        }
        
        /// <summary>
        /// Creates a Length value from a value specified in nautical miles.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Throws if the provided value is too large and would cause an overflow when converted to millimeters.
        /// </exception>
        public static Length FromNauticalMiles(decimal value)
        {
            if (value is > MaxNauticalMiles or < -MaxNauticalMiles)
                throw new ArgumentOutOfRangeException(nameof(value), value, OutOfRangeMessage);

            var millimeters = decimal.Round(value * MillimeterPerNauticalMile, 12);
            return new Length(millimeters);
        }
        
        /// <summary>
        /// Attempts to create a Length value from a value specified in centimeters.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="output"></param>
        /// <returns>
        /// <c>true</c> if the value is within the supported range and a Length value is successfully created.
        /// <c>false</c> if the value is out of range or if an error occurs during the conversion.
        /// </returns>
        public static bool TryFromCentimeters(decimal value, out Length output)
        {
            try
            {
                // out of range?
                if (value is > MaxCentimeters or < -MaxCentimeters)
                {
                    output = default;
                    return false;
                }

                var millimeters = decimal.Round(value * MillimeterPerCentimeter, 12);
                output = new Length(millimeters);
                return true;
            }
            catch
            {
                output = default;
                return false;
            }
        }
        
        /// <summary>
        /// Attempts to create a Length value from a value specified in decimeters.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="output"></param>
        /// <returns>
        /// <c>true</c> if the value is within the supported range and a Length value is successfully created.
        /// <c>false</c> if the value is out of range or if an error occurs during the conversion.
        /// </returns>
        public static bool TryFromDecimeters(decimal value, out Length output)
        {
            try
            {
                // out of range?
                if (value is > MaxDecimeters or < -MaxDecimeters)
                {
                    output = default;
                    return false;
                }
                    

                var millimeters = decimal.Round(value * MillimeterPerDecimeter, 12);
                output = new Length(millimeters);
                return true;
            }
            catch
            {
                output = default;
                return false;
            }
        }
        
        /// <summary>
        /// Attempts to create a Length value from a value specified in meters.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="output"></param>
        /// <returns>
        /// <c>true</c> if the value is within the supported range and a Length value is successfully created.
        /// <c>false</c> if the value is out of range or if an error occurs during the conversion.
        /// </returns>
        public static bool TryFromMeters(decimal value, out Length output)
        {
            try
            {
                // out of range?
                if (value is > MaxMeters or < -MaxMeters)
                {
                    output = default;
                    return false;
                }
                    

                var millimeters = decimal.Round(value * MillimeterPerMeter, 12);
                output = new Length(millimeters);
                return true;
            }
            catch
            {
                output = default;
                return false;
            }
        }
        
        /// <summary>
        /// Attempts to create a Length value from a value specified in kilometers.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="output"></param>
        /// <returns>
        /// <c>true</c> if the value is within the supported range and a Length value is successfully created.
        /// <c>false</c> if the value is out of range or if an error occurs during the conversion.
        /// </returns>
        public static bool TryFromKilometers(decimal value, out Length output)
        {
            try
            {
                // out of range?
                if (value is > MaxKilometers or < -MaxKilometers)
                {
                    output = default;
                    return false;
                }
                    

                var millimeters = decimal.Round(value * MillimeterPerKilometer, 12);
                output = new Length(millimeters);
                return true;
            }
            catch
            {
                output = default;
                return false;
            }
        }
        
        /// <summary>
        /// Attempts to create a Length value from a value specified in inches.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="output"></param>
        /// <returns>
        /// <c>true</c> if the value is within the supported range and a Length value is successfully created.
        /// <c>false</c> if the value is out of range or if an error occurs during the conversion.
        /// </returns>
        public static bool TryFromInches(decimal value, out Length output)
        {
            try
            {
                // out of range?
                if (value is > MaxInches or < -MaxInches)
                {
                    output = default;
                    return false;
                }
                
                var millimeters = decimal.Round(value * MillimeterPerInch, 12);
                output = new Length(millimeters);
                return true;
            }
            catch
            {
                output = default;
                return false;
            }
        }
        
        /// <summary>
        /// Attempts to create a Length value from a value specified in foots.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="output"></param>
        /// <returns>
        /// <c>true</c> if the value is within the supported range and a Length value is successfully created.
        /// <c>false</c> if the value is out of range or if an error occurs during the conversion.
        /// </returns>
        public static bool TryFromFoots(decimal value, out Length output)
        {
            try
            {
                // out of range?
                if (value is > MaxFoots or < -MaxFoots)
                {
                    output = default;
                    return false;
                }

                var millimeters = decimal.Round(value * MillimeterPerFoot, 12);
                output = new Length(millimeters);
                return true;
            }
            catch
            {
                output = default;
                return false;
            }
        }
        
        /// <summary>
        /// Attempts to create a Length value from a value specified in yards.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="output"></param>
        /// <returns>
        /// <c>true</c> if the value is within the supported range and a Length value is successfully created.
        /// <c>false</c> if the value is out of range or if an error occurs during the conversion.
        /// </returns>
        public static bool TryFromYards(decimal value, out Length output)
        {
            try
            {
                // out of range?
                if (value is > MaxYards or < -MaxYards)
                {
                    output = default;
                    return false;
                }

                var millimeters = decimal.Round(value * MillimeterPerYard, 12);
                output = new Length(millimeters);
                return true;
            }
            catch
            {
                output = default;
                return false;
            }
        }
        
        /// <summary>
        /// Attempts to create a Length value from a value specified in miles.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="output"></param>
        /// <returns>
        /// <c>true</c> if the value is within the supported range and a Length value is successfully created.
        /// <c>false</c> if the value is out of range or if an error occurs during the conversion.
        /// </returns>
        public static bool TryFromMiles(decimal value, out Length output)
        {
            try
            {
                // out of range?
                if (value is > MaxMiles or < -MaxMiles)
                {
                    output = default;
                    return false;
                }

                var millimeters = decimal.Round(value * MillimeterPerMile, 12);
                output = new Length(millimeters);
                return true;
            }
            catch
            {
                output = default;
                return false;
            }
        }
        
        /// <summary>
        /// Attempts to create a Length value from a value specified in nautical miles.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="output"></param>
        /// <returns>
        /// <c>true</c> if the value is within the supported range and a Length value is successfully created.
        /// <c>false</c> if the value is out of range or if an error occurs during the conversion.
        /// </returns>
        public static bool TryFromNauticalMiles(decimal value, out Length output)
        {
            try
            {
                // out of range?
                if (value is > MaxNauticalMiles or < -MaxNauticalMiles)
                {
                    output = default;
                    return false;
                }

                var millimeters = decimal.Round(value * MillimeterPerNauticalMile, 12);
                output = new Length(millimeters);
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
