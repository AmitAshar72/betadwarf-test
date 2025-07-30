// TODO: Simplify.

namespace Exercises.Misc
{
	using System;

	public class E2
    {
        private readonly int _v0;
        private readonly int _v1;

        public E2(int v0, int v1)
        {
            _v0 = v0;
            _v1 = v1;
        }

        // Simplified Process method: reduced nesting and clarified logic
        public double Process(int i)
        {
            if (i == 0)
                return 0;
            if (i > 0)
                return i > 500 ? i / 500.0 : i;
            // i < 0
            if (_v0 + _v1 > 0)
            {
                var x = Math.Cos(i + _v0);
                var y = Math.Sin(i + _v1);
                // Directly return x - y if x + y rounds to positive, else y + x
                return Math.Round(x + y) > 0 ? x - y : y + x;
            }
            return i;
        }
    }
}