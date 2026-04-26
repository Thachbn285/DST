using System;

namespace DoCinema.Domain.ValueObjects
{
    public class Rating
    {
        public decimal Value { get; private set; }

        public Rating(decimal value)
        {
            if (value < 0 || value > 5)
                throw new ArgumentException("Rating must be between 0 and 5", nameof(value));

            Value = Math.Round(value, 1);
        }

        public static Rating FromInt(int value) => new Rating(value);

        public override string ToString() => Value.ToString("0.0");

        public override bool Equals(object obj)
        {
            if (obj is Rating other)
                return Value == other.Value;
            return false;
        }

        public override int GetHashCode() => Value.GetHashCode();
    }
}
