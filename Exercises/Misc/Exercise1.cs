// TODO: Simplify.

namespace Exercises.Misc
{
	using System;

    public class E1
    {
        private readonly double _v0;
        private readonly double _v1;

        public E1(double v0, double v1)
        {
            _v0 = v0;
            _v1 = v1;
        }

        // Simplified Process method: removed unnecessary variable and logic
        public double Process(double i)
        {
            var x = Math.Cos(i + _v0);
            var y = Math.Sin(i + _v1);
            // Directly return x - y if x + y rounds to positive, else y + x
            return Math.Round(x + y) > 0 ? x - y : y + x;
        }
    }
}