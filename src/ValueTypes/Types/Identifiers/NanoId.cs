using System;
using Smart.ValueTypes.Interfaces;

namespace Smart.ValueTypes.Types.Identifiers
{
    /// <summary>
    /// Value type for Universally Unique Lexicographically Sortable Identifier (NanoId).
    /// </summary>
    /// <seealso cref="IValueType{TValue,TThis}" />
    /// <exception cref="ArgumentNullException">Thrown if the value is null.</exception>
    /// <exception cref="ArgumentException">Thrown if the value is empty.</exception>
    /// <exception cref="InvalidNanoIdException">Thrown if the value is not a valid NanoId.</exception>
    public readonly record struct NanoId : IValueType<string, NanoId>
    {
        #region fields

        private readonly string? _value;

        public enum Validation
        {
            Ok = 0,
            Null,
            Empty,
            WrongLength,
            IllegalCharacter,
            UnknownError
        }

        #endregion

        #region properties

        public bool IsDefault => _value is null;

        #endregion

        #region constructor

        /// <summary>
        /// Initializes a new instance of the <see cref="NanoId"/> struct.
        /// </summary>
        /// <param name="value"></param>
        /// <exception cref="ArgumentNullException">Thrown if the value is null.</exception>
        /// <exception cref="ArgumentException">Thrown if the value is empty.</exception>
        /// <exception cref="InvalidNanoIdException">Thrown if the value is not a valid NanoId.</exception>
        public NanoId(string value)
        {
            var result = ValidateFormat(ref value);
            if (result != Validation.Ok)
            {
                throw result switch
                {
                    Validation.Null => new ArgumentNullException(nameof(value)),
                    Validation.Empty => new ArgumentException($"Argument can not be empty!", nameof(value)),
                    Validation.WrongLength => new InvalidNanoIdException($"The value '{value}' is not 21 characters long!"),
                    Validation.IllegalCharacter => new InvalidNanoIdException($"The value '{value}' contains an illegal character!"),
                    _ => new InvalidNanoIdException(),
                };
            }

            _value = value;
        }
        
        // required for internal initialization
        private NanoId(ref string value) => _value = value;

        #endregion

        #region operator

        public static bool operator ==(NanoId left, string right) => left.Equals(right);
        public static bool operator !=(NanoId left, string right) => !left.Equals(right);

        public static implicit operator string(NanoId imei) => imei._value ?? "";
        public static implicit operator NanoId(string value) => new(value);

        #endregion

        #region public methods

        public static NanoId From(string value) => new(value);
        
        public static Validation TryFrom(string value, out NanoId output)
        {
            try
            {
                var result = ValidateFormat(ref value);
                if (result == Validation.Ok)
                    output = new NanoId(ref value);
                else
                    output = default;

                return result;
            }
            catch (Exception)
            {
                output = default;
                return Validation.UnknownError;
            }
        }

        public static Validation ValidateFormat(string value) => ValidateFormat(ref value);

        #endregion

        #region private methods

        private static Validation ValidateFormat(ref string value)
        {
            if (value is null)
                return Validation.Null;

            if (value.Length == 0)
                return Validation.Empty;
            
            if (value.Length != 21)
                return Validation.WrongLength;
            
            var span = value.AsSpan();
            // -------- characters ---------
            if (!ValidateCharacters(ref span))
                return Validation.IllegalCharacter;
            
            return Validation.Ok;
        }

        private static bool ValidateCharacters(ref ReadOnlySpan<char> span)
        {
            foreach (var c in span)
            {
                if (c is >= 'a' and <= 'z') continue;
                if (c is >= 'A' and <= 'Z') continue;
                if (c is >= '0' and <= '9') continue;
                if (c is '-' or '_') continue;

                return false;
            }

            return true;
        }
        
        #endregion
    }

    public class InvalidNanoIdException : Exception
    {
        public InvalidNanoIdException()
        {
        }

        public InvalidNanoIdException(string message) : base(message)
        {
        }
    }
}
