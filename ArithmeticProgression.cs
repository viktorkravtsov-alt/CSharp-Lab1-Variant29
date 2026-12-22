using System;

namespace Progression
{
    public sealed class ArithmeticProgression
    {
        public decimal First { get; set; }
        public decimal Difference { get; set; }

        public ArithmeticProgression() : this(0, 0) { }

        public ArithmeticProgression(decimal value)
            : this(value, 0) { }

        public ArithmeticProgression(decimal first, decimal difference)
        {
            First = first;
            Difference = difference;
        }

        public ArithmeticProgression(ArithmeticProgression source)
        {
            if (source == null)
                throw new ArgumentNullException(nameof(source));

            First = source.First;
            Difference = source.Difference;
        }

        public ArithmeticProgression Add(ArithmeticProgression other)
        {
            if (other == null)
                throw new ArgumentNullException(nameof(other));

            return new ArithmeticProgression(
                First + other.First,
                Difference + other.Difference);
        }

        public ArithmeticProgression Subtract(ArithmeticProgression other)
        {
            if (other == null)
                throw new ArgumentNullException(nameof(other));

            return new ArithmeticProgression(
                First - other.First,
                Difference - other.Difference);
        }

        public ArithmeticProgression Multiply(decimal factor)
        {
            return new ArithmeticProgression(
                First * factor,
                Difference * factor);
        }

        public ArithmeticProgression AddNumber(decimal value)
        {
            return new ArithmeticProgression(
                First + value, Difference);
        }

        public decimal GetTerm(int n)
        {
            if (n < 1)
                throw new ArgumentOutOfRangeException(nameof(n));

            return First + (n - 1) * Difference;
        }

        public decimal Sum(int n)
        {
            if (n < 0)
                throw new ArgumentOutOfRangeException(nameof(n));

            if (n == 0)
                return 0;

            return n * First + ((decimal)n * (n - 1) / 2) * Difference;
        }

        public override bool Equals(object obj)
        {
            var other = obj as ArithmeticProgression;

            return other != null &&
                   First == other.First &&
                   Difference == other.Difference;
        }

        public override int GetHashCode()
        {
            return First.GetHashCode() ^ Difference.GetHashCode();
        }

        public override string ToString()
        {
            return FormattableString.Invariant(
                $"a1 = {First:G29}, d = {Difference:G29}");
        }
    }
}
