using System;

namespace DoCinema.Domain.ValueObjects
{
    public class MovieTitle
    {
        public string Value { get; private set; }

        public MovieTitle(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Movie title cannot be empty", nameof(value));

            if (value.Length > 200)
                throw new ArgumentException("Movie title cannot exceed 200 characters", nameof(value));

            Value = value.Trim();
        }

        public override string ToString() => Value;

        public override bool Equals(object obj)
        {
            if (obj is MovieTitle other)
                return Value.Equals(other.Value, StringComparison.OrdinalIgnoreCase);
            return false;
        }

        public override int GetHashCode() => Value.ToLowerInvariant().GetHashCode();
    }
}
