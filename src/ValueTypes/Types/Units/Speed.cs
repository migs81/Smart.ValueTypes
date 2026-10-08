using System;
using Smart.ValueTypes.Interfaces;

namespace Smart.ValueTypes.Types.Units
{
    /// <summary>
    /// Value type for representing and calculating speed (e.g., m/s, km/h, f/s, f/h ...)
    /// with precision up to 12 decimal places.
    /// </summary>
    /// <seealso cref="IValueType{TValue,TThis}" />
    public readonly record struct Speed : IValueType<decimal, Speed>
    {
        #region fields
        
        private readonly decimal _value;
        
        private const string OutOfRangeMessage = "The specified speed is too large.";
        
        private const decimal MillimetersPerCentimeter = 10m;
        private const decimal MillimetersPerDecimeter = 100m;
        private const decimal MillimetersPerMeter = 1_000m;
        private const decimal MillimetersPerKilometer = 1_000_000m;
        private const decimal MillimetersPerKilometerPerHour = MillimetersPerKilometer / 3_600m;
        private const decimal MillimetersPerFoot = 304.8m;
        private const decimal MillimetersPerFootPerMinute = MillimetersPerFoot / 60m;
        private const decimal MillimetersPerMile = 1_609_344m;
        private const decimal MillimetersPerMilesPerHour = MillimetersPerMile / 3_600m;
        private const decimal MillimetersPerKnot = 1_852_000m / 3_600m;
        
        private const decimal MaxCentimeters = decimal.MaxValue / MillimetersPerCentimeter;
        private const decimal MaxDecimeters = decimal.MaxValue / MillimetersPerDecimeter;
        private const decimal MaxMeters = decimal.MaxValue / MillimetersPerMeter;
        private const decimal MaxKilometers = decimal.MaxValue / MillimetersPerKilometer;
        private const decimal MaxKilometersPerHour = decimal.MaxValue / MillimetersPerKilometerPerHour;
        private const decimal MaxFeet = decimal.MaxValue / MillimetersPerFoot;
        private const decimal MaxFeetPerMinute = decimal.MaxValue / MillimetersPerFootPerMinute;
        private const decimal MaxMiles = decimal.MaxValue / MillimetersPerMile;
        private const decimal MaxMilerPerHour = decimal.MaxValue / MillimetersPerMilesPerHour;
        private const decimal MaxKnots = decimal.MaxValue / MillimetersPerKnot;

        #endregion

        #region properties

        public decimal MillimetersPerSecond => _value;
        public decimal CentimetersPerSecond => decimal.Round(_value / MillimetersPerCentimeter, 12);
        public decimal DecimetersPerSecond => decimal.Round(_value / MillimetersPerDecimeter, 12);
        public decimal MetersPerSecond => decimal.Round(_value / MillimetersPerMeter, 12);
        public decimal KilometersPerSecond => decimal.Round(_value / MillimetersPerKilometer, 12);
        public decimal KilometersPerHour => decimal.Round(_value / MillimetersPerKilometerPerHour, 12);

        public decimal FeetPerSecond => decimal.Round(_value / MillimetersPerFoot, 12);
        public decimal FeetPerMinute => decimal.Round(_value / MillimetersPerFootPerMinute, 12);
        public decimal MilesPerSecond => decimal.Round(_value / MillimetersPerMile, 12);
        public decimal MilesPerHour => decimal.Round(_value / MillimetersPerMilesPerHour, 12);
        
        public decimal Knots => decimal.Round(_value / MillimetersPerKnot, 12);
        
        #endregion

        #region constructor
        
        /// <summary>
        /// Initializes a new instance of the <see cref="Speed"/> struct.
        /// </summary>
        /// <param name="millimetersPerSecond"></param>
        public Speed(decimal millimetersPerSecond) => _value = millimetersPerSecond;

        #endregion
        
        #region operator

        public static bool operator ==(Speed left, decimal right) => left.Equals(right);
        public static bool operator !=(Speed left, decimal right) => !left.Equals(right);

        public static implicit operator decimal(Speed byteSize) => byteSize._value;
        public static implicit operator Speed(decimal value) => new(value);

        #endregion

        #region public methods

        /// <summary>
        /// Creates a Speed value from a value specified in millimeters per second.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static Speed FromMillimetersPerSecond(decimal value) => new(value);

        /// <summary>
        /// Creates a Speed value from a value specified in centimeters per second.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Throws if the provided value is too large and would cause an overflow when converted to millimeters per second.
        /// </exception>
        public static Speed FromCentimetersPerSecond(decimal value)
        {
            if (value is > MaxCentimeters or < -MaxCentimeters)
                throw new ArgumentOutOfRangeException(nameof(value), value, OutOfRangeMessage);

            var millimetersPerSecond = decimal.Round(value * MillimetersPerCentimeter, 12);
            return new Speed(millimetersPerSecond);
        }
        
        /// <summary>
        /// Creates a Speed value from a value specified in decimeters per second.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Throws if the provided value is too large and would cause an overflow when converted to millimeters per second.
        /// </exception>
        public static Speed FromDecimetersPerSecond(decimal value)
        {
            if (value is > MaxDecimeters or < -MaxDecimeters)
                throw new ArgumentOutOfRangeException(nameof(value), value, OutOfRangeMessage);

            var millimetersPerSecond = decimal.Round(value * MillimetersPerDecimeter, 12);
            return new Speed(millimetersPerSecond);
        }
        
        /// <summary>
        /// Creates a Speed value from a value specified in meters per second.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Throws if the provided value is too large and would cause an overflow when converted to millimeters per second.
        /// </exception>
        public static Speed FromMetersPerSecond(decimal value)
        {
            if (value is > MaxMeters or < -MaxMeters)
                throw new ArgumentOutOfRangeException(nameof(value), value, OutOfRangeMessage);

            var millimetersPerSecond = decimal.Round(value * MillimetersPerMeter, 12);
            return new Speed(millimetersPerSecond);
        }

        /// <summary>
        /// Creates a Speed value from a value specified in kilometers per second.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Throws if the provided value is too large and would cause an overflow when converted to millimeters per second.
        /// </exception>
        public static Speed FromKilometersPerSecond(decimal value)
        {
            if (value is > MaxKilometers or < -MaxKilometers)
                throw new ArgumentOutOfRangeException(nameof(value), value, OutOfRangeMessage);

            var millimetersPerSecond = decimal.Round(value * MillimetersPerKilometer, 12);
            return new Speed(millimetersPerSecond);
        }

        /// <summary>
        /// Creates a Speed value from a value specified in kilometers per hour.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Throws if the provided value is too large and would cause an overflow when converted to millimeters per second.
        /// </exception>
        public static Speed FromKilometersPerHour(decimal value)
        {
            if (value is > MaxKilometersPerHour or < -MaxKilometersPerHour)
                throw new ArgumentOutOfRangeException(nameof(value), value, OutOfRangeMessage);

            var millimetersPerSecond = decimal.Round(value * MillimetersPerKilometerPerHour, 12);
            return new Speed(millimetersPerSecond);
        }
        
        /// <summary>
        /// Creates a Speed value from a value specified in feet per second.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Throws if the provided value is too large and would cause an overflow when converted to millimeters per second.
        /// </exception>
        public static Speed FromFeetPerSecond(decimal value)
        {
            if (value is > MaxFeet or < -MaxFeet)
                throw new ArgumentOutOfRangeException(nameof(value), value, OutOfRangeMessage);

            var millimetersPerSecond = decimal.Round(value * MillimetersPerFoot, 12);
            return new Speed(millimetersPerSecond);
        }
        
        /// <summary>
        /// Creates a Speed value from a value specified in feet per minute.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Throws if the provided value is too large and would cause an overflow when converted to millimeters per second.
        /// </exception>
        public static Speed FromFeetPerMinute(decimal value)
        {
            if (value is > MaxFeetPerMinute or < -MaxFeetPerMinute)
                throw new ArgumentOutOfRangeException(nameof(value), value, OutOfRangeMessage);

            var millimetersPerSecond = decimal.Round(value * MillimetersPerFootPerMinute, 12);
            return new Speed(millimetersPerSecond);
        }
        
        /// <summary>
        /// Creates a Speed value from a value specified in miles per second.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Throws if the provided value is too large and would cause an overflow when converted to millimeters per second.
        /// </exception>
        public static Speed FromMilesPerSecond(decimal value)
        {
            if (value is > MaxMiles or < -MaxMiles)
                throw new ArgumentOutOfRangeException(nameof(value), value, OutOfRangeMessage);

            var millimetersPerSecond = decimal.Round(value * MillimetersPerMile, 12);
            return new Speed(millimetersPerSecond);
        }
        
        /// <summary>
        /// Creates a Speed value from a value specified in miles per hour.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Throws if the provided value is too large and would cause an overflow when converted to millimeters per second.
        /// </exception>
        public static Speed FromMilesPerHour(decimal value)
        {
            if (value is > MaxMilerPerHour or < -MaxMilerPerHour)
                throw new ArgumentOutOfRangeException(nameof(value), value, OutOfRangeMessage);

            var millimetersPerSecond = decimal.Round(value * MillimetersPerMilesPerHour, 12);
            return new Speed(millimetersPerSecond);
        }
        
        /// <summary>
        /// Creates a Speed value from a value specified in knots (nautical miles per hour).
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Throws if the provided value is too large and would cause an overflow when converted to millimeters per second.
        /// </exception>
        public static Speed FromKnots(decimal value)
        {
            if (value is > MaxKnots or < -MaxKnots)
                throw new ArgumentOutOfRangeException(nameof(value), value, OutOfRangeMessage);

            var millimetersPerSecond = decimal.Round(value * MillimetersPerKnot, 12);
            return new Speed(millimetersPerSecond);
        }
        
        /// <summary>
        /// Attempts to create a Speed value from a value specified in centimeters per second.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="output"></param>
        /// <returns>
        /// <c>true</c> if the value is within the supported range and a Speed value is successfully created.
        /// <c>false</c> if the value is out of range or if an error occurs during the conversion.
        /// </returns>
        public static bool TryFromCentimetersPerSecond(decimal value, out Speed output)
        {
            try
            {
                // out of range?
                if (value is > MaxCentimeters or < -MaxCentimeters)
                {
                    output = default;
                    return false;
                }

                var millimetersPerSecond = decimal.Round(value * MillimetersPerCentimeter, 12);
                output = new Speed(millimetersPerSecond);
                return true;
            }
            catch
            {
                output = default;
                return false;
            }
        }
        
        /// <summary>
        /// Attempts to create a Speed value from a value specified in decimeters per second.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="output"></param>
        /// <returns>
        /// <c>true</c> if the value is within the supported range and a Speed value is successfully created.
        /// <c>false</c> if the value is out of range or if an error occurs during the conversion.
        /// </returns>
        public static bool TryFromDecimetersPerSecond(decimal value, out Speed output)
        {
            try
            {
                // out of range?
                if (value is > MaxDecimeters or < -MaxDecimeters)
                {
                    output = default;
                    return false;
                }

                var millimetersPerSecond = decimal.Round(value * MillimetersPerDecimeter, 12);
                output = new Speed(millimetersPerSecond);
                return true;
            }
            catch
            {
                output = default;
                return false;
            }
        }
        
        /// <summary>
        /// Attempts to create a Speed value from a value specified in meters per second.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="output"></param>
        /// <returns>
        /// <c>true</c> if the value is within the supported range and a Speed value is successfully created.
        /// <c>false</c> if the value is out of range or if an error occurs during the conversion.
        /// </returns>
        public static bool TryFromMetersPerSecond(decimal value, out Speed output)
        {
            try
            {
                // out of range?
                if (value is > MaxMeters or < -MaxMeters)
                {
                    output = default;
                    return false;
                }

                var millimetersPerSecond = decimal.Round(value * MillimetersPerMeter, 12);
                output = new Speed(millimetersPerSecond);
                return true;
            }
            catch
            {
                output = default;
                return false;
            }
        }
        
        /// <summary>
        /// Attempts to create a Speed value from a value specified in kilometers per seconds.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="output"></param>
        /// <returns>
        /// <c>true</c> if the value is within the supported range and a Speed value is successfully created.
        /// <c>false</c> if the value is out of range or if an error occurs during the conversion.
        /// </returns>
        public static bool TryFromKilometersPerSecond(decimal value, out Speed output)
        {
            try
            {
                // out of range?
                if (value is > MaxKilometers or < -MaxKilometers)
                {
                    output = default;
                    return false;
                }
                    

                var millimetersPerSecond = decimal.Round(value * MillimetersPerKilometer, 12);
                output = new Speed(millimetersPerSecond);
                return true;
            }
            catch
            {
                output = default;
                return false;
            }
        }
        
        /// <summary>
        /// Attempts to create a Speed value from a value specified in kilometers per hour.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="output"></param>
        /// <returns>
        /// <c>true</c> if the value is within the supported range and a Speed value is successfully created.
        /// <c>false</c> if the value is out of range or if an error occurs during the conversion.
        /// </returns>
        public static bool TryFromKilometersPerHour(decimal value, out Speed output)
        {
            try
            {
                // out of range?
                if (value is > MaxKilometersPerHour or < -MaxKilometersPerHour)
                {
                    output = default;
                    return false;
                }
                    

                var millimetersPerSecond = decimal.Round(value * MillimetersPerKilometerPerHour, 12);
                output = new Speed(millimetersPerSecond);
                return true;
            }
            catch
            {
                output = default;
                return false;
            }
        }
        
        /// <summary>
        /// Attempts to create a Speed value from a value specified in feet per second.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="output"></param>
        /// <returns>
        /// <c>true</c> if the value is within the supported range and a Speed value is successfully created.
        /// <c>false</c> if the value is out of range or if an error occurs during the conversion.
        /// </returns>
        public static bool TryFromFeetPerSecond(decimal value, out Speed output)
        {
            try
            {
                // out of range?
                if (value is > MaxFeet or < -MaxFeet)
                {
                    output = default;
                    return false;
                }
                    

                var millimetersPerSecond = decimal.Round(value * MillimetersPerFoot, 12);
                output = new Speed(millimetersPerSecond);
                return true;
            }
            catch
            {
                output = default;
                return false;
            }
        }
        
        /// <summary>
        /// Attempts to create a Speed value from a value specified in feet per minute.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="output"></param>
        /// <returns>
        /// <c>true</c> if the value is within the supported range and a Speed value is successfully created.
        /// <c>false</c> if the value is out of range or if an error occurs during the conversion.
        /// </returns>
        public static bool TryFromFeetPerMinute(decimal value, out Speed output)
        {
            try
            {
                // out of range?
                if (value is > MaxFeetPerMinute or < -MaxFeetPerMinute)
                {
                    output = default;
                    return false;
                }
                
                var millimetersPerSecond = decimal.Round(value * MillimetersPerFootPerMinute, 12);
                output = new Speed(millimetersPerSecond);
                return true;
            }
            catch
            {
                output = default;
                return false;
            }
        }
        
        /// <summary>
        /// Attempts to create a Speed value from a value specified in miles per second.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="output"></param>
        /// <returns>
        /// <c>true</c> if the value is within the supported range and a Speed value is successfully created.
        /// <c>false</c> if the value is out of range or if an error occurs during the conversion.
        /// </returns>
        public static bool TryFromMilesPerSecond(decimal value, out Speed output)
        {
            try
            {
                // out of range?
                if (value is > MaxMiles or < -MaxMiles)
                {
                    output = default;
                    return false;
                }

                var millimetersPerSecond = decimal.Round(value * MillimetersPerMile, 12);
                output = new Speed(millimetersPerSecond);
                return true;
            }
            catch
            {
                output = default;
                return false;
            }
        }
        
        /// <summary>
        /// Attempts to create a Speed value from a value specified in miles per hour.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="output"></param>
        /// <returns>
        /// <c>true</c> if the value is within the supported range and a Speed value is successfully created.
        /// <c>false</c> if the value is out of range or if an error occurs during the conversion.
        /// </returns>
        public static bool TryFromMilesPerHour(decimal value, out Speed output)
        {
            try
            {
                // out of range?
                if (value is > MaxMilerPerHour or < -MaxMilerPerHour)
                {
                    output = default;
                    return false;
                }

                var millimetersPerSecond = decimal.Round(value * MillimetersPerMilesPerHour, 12);
                output = new Speed(millimetersPerSecond);
                return true;
            }
            catch
            {
                output = default;
                return false;
            }
        }
        
        /// <summary>
        /// Attempts to create a Speed value from a value specified in knots.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="output"></param>
        /// <returns>
        /// <c>true</c> if the value is within the supported range and a Speed value is successfully created.
        /// <c>false</c> if the value is out of range or if an error occurs during the conversion.
        /// </returns>
        public static bool TryFromKnots(decimal value, out Speed output)
        {
            try
            {
                // out of range?
                if (value is > MaxKnots or < -MaxKnots)
                {
                    output = default;
                    return false;
                }

                var millimetersPerSecond = decimal.Round(value * MillimetersPerKnot, 12);
                output = new Speed(millimetersPerSecond);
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
