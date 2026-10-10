using System;
using Smart.ValueTypes.Interfaces;

namespace Smart.ValueTypes.Types.Units.Temperatures
{
    /// <summary>
    /// Value type for celsius temperatures.
    /// </summary>
    /// <seealso cref="IValueType{TValue,TThis}" />
    /// <exception cref="InvalidCelsiusException">Thrown if the value is not a valid Celsius.</exception>
    public readonly record struct Celsius : IValueType<double, Celsius>, ITemperature
    {
        #region fields

        private readonly double _value;
        
        public const double MinValue = -273.15d;
        public const double MaxValue = double.MaxValue;
        public const double FreezingPoint = 0.0d;
        public const double BoilingPoint = 100.0d;
        public const string Unit = "°C";

        public enum Validation
        {
            Ok = 0,
            TooLow,
            UnknownError
        }

        #endregion

        #region properties

        public bool IsDefault => _value == 0d;

        #endregion

        #region constructor
        
        /// <summary>
        /// Initializes a new instance of the <see cref="Celsius"/> struct.
        /// </summary>
        /// <param name="value"></param>
        /// <exception cref="InvalidCelsiusException">Thrown if the value is not a valid Celsius.</exception>
        public Celsius(double value)
        {
            var result = ValidateFormat(ref value);
            if (result != Validation.Ok)
            {
                throw result switch
                {
                    Validation.TooLow => new InvalidCelsiusException($"The value '{value}' is too low for a {nameof(Celsius)} temperature!"),
                    _ => new InvalidCelsiusException(),
                };
            }
            
            _value = value;
        }
        
        /// <summary>
        /// Initializes a new instance of the <see cref="Celsius"/> struct.
        /// </summary>
        /// <param name="value"></param>
        /// <exception cref="InvalidCelsiusException">Thrown if the value is not a valid Celsius.</exception>
        public Celsius(int value) : this((double)value) { }
        
        /// <summary>
        /// Initializes a new instance of the <see cref="Celsius"/> struct.
        /// </summary>
        /// <param name="kelvin"></param>
        /// <exception cref="InvalidCelsiusException">Thrown if the value is not a valid Celsius.</exception>
        public Celsius(Kelvin kelvin) : this(FromKelvin(kelvin)) { }
        
        /// <summary>
        /// Initializes a new instance of the <see cref="Celsius"/> struct.
        /// </summary>
        /// <param name="fahrenheit"></param>
        /// <exception cref="InvalidCelsiusException">Thrown if the value is not a valid Celsius.</exception>
        public Celsius(Fahrenheit fahrenheit) : this(FromFahrenheit(fahrenheit)) { }
        
        /// <summary>
        /// Initializes a new instance of the <see cref="Celsius"/> struct.
        /// </summary>
        /// <param name="reaumur"></param>
        /// <exception cref="InvalidCelsiusException">Thrown if the value is not a valid Celsius.</exception>
        public Celsius(Reaumur reaumur) : this(FromReaumur(reaumur)) { }
        
        // required for internal initialization
        private Celsius(ref double value) => _value = value;

        #endregion
        
        #region operator

        public static bool operator ==(Celsius left, double right) => left.Equals(right);
        public static bool operator !=(Celsius left, double right) => !left.Equals(right);

        public static implicit operator double(Celsius celsius) => celsius._value;
        public static implicit operator Celsius(double value) => new(value);
        public static implicit operator Kelvin(Celsius celsius) => new(celsius.ToKelvin());
        public static implicit operator Fahrenheit(Celsius celsius) => new(celsius.ToFahrenheit());
        public static implicit operator Reaumur(Celsius celsius) => new(celsius.ToReaumur());

        #endregion

        #region public methods

        public static Celsius From(int value) => new(value);
        public static Celsius From(double value) => new(value);
        public static Celsius From(Kelvin kelvin) => new(kelvin);
        public static Celsius From(Fahrenheit fahrenheit) => new(fahrenheit);
        public static Celsius From(Reaumur reaumur) => new(reaumur);

        public static Validation TryFrom(double value, out Celsius output)
        {
            try
            {
                var result = ValidateFormat(ref value);
                if (result == Validation.Ok)
                {
                    output = new Celsius(ref value);
                    return Validation.Ok;
                }

                output = default;
                return result;
            }
            catch (Exception)
            {
                output = default;
                return Validation.UnknownError;
            }
        }
        public static Validation TryFrom(int value, out Celsius output) => TryFrom((double)value, out output);
        public static Validation TryFrom(Kelvin kelvin, out Celsius output) => TryFrom(FromKelvin(kelvin), out output);
        public static Validation TryFrom(Fahrenheit fahrenheit, out Celsius output) => TryFrom(FromFahrenheit(fahrenheit), out output);
        public static Validation TryFrom(Reaumur reaumur, out Celsius output) => TryFrom(FromReaumur(reaumur), out output);

        public double ToKelvin() => _value + 273.15d;
        public double ToFahrenheit() => (_value * 9d / 5d) + 32d;
        public double ToReaumur() => _value * 4 / 5;

        public static Validation Validate(double value) => ValidateFormat(ref value);

        #endregion

        #region private methods

        private static Validation ValidateFormat(ref double value)
        {
            if (value < MinValue)
                return Validation.TooLow;

            return Validation.Ok;
        }

        private static double FromKelvin(double kelvin) => kelvin - 273.15d;
        private static double FromFahrenheit(double fahrenheit) => (fahrenheit - 32d) * 5d / 9d;
        private static double FromReaumur(double reaumur) => reaumur * 5 / 4;

        #endregion
    }

    public class InvalidCelsiusException : Exception
    {
        public InvalidCelsiusException()
        {
        }

        public InvalidCelsiusException(string message) : base(message)
        {
        }

        public InvalidCelsiusException(double value)
            : base($"The value '{value}' is not a valid {nameof(Celsius)} temperature!")
        {
        }
    }
}
