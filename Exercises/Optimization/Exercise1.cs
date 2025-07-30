// TODO: Improve performance.

namespace Exercises.Optimization
{
	using System;
	using System.Collections.Generic;
	using System.Linq;

    public class E1
    {
        public byte[] Run()
        {
            var random = new Random();
            
            // Allocate array directly for efficiency (avoids List overhead)
            const int size = 1000000000;
            var array = new byte[size];

            // Fill array directly - much faster than List.Add()
            // Use random.Next(2) to get 0 or 1 (not random.Next(1), which always returns 0)
            for (var i = 0; i < size; ++i)
                array[i] = (byte)random.Next(2);

            // Perform efficient in-place shift (rotation) by 100 positions
            ShiftArray(array, 100);

            // If first element is 1, shift again by 300 positions
            if (array[0] == 1)
                ShiftArray(array, 300);

            // Return the shifted array
            return array;
        }

        /// <summary>
        /// Efficiently shifts (rotates) elements in the array by moving elements from start to end.
        /// Uses the Juggling Algorithm for O(n) time and O(1) space.
        /// </summary>
        private void ShiftArray(byte[] array, int shiftCount)
        {
            if (array == null || array.Length == 0 || shiftCount == 0)
                return;

            // Normalize shift count to be within array bounds
            shiftCount = shiftCount % array.Length;
            if (shiftCount == 0) return;

            // Juggling Algorithm: rotates array in-place efficiently
            int gcd = GetGCD(array.Length, shiftCount);
            
            for (int i = 0; i < gcd; i++)
            {
                byte temp = array[i];
                int j = i;
                
                while (true)
                {
                    int k = j + shiftCount;
                    if (k >= array.Length)
                        k = k - array.Length;
                    if (k == i)
                        break;
                    
                    array[j] = array[k];
                    j = k;
                }
                array[j] = temp;
            }
        }

        /// <summary>
        /// Calculates the Greatest Common Divisor using Euclidean algorithm
        /// </summary>
        private int GetGCD(int a, int b)
        {
            while (b != 0)
            {
                int temp = b;
                b = a % b;
                a = temp;
            }
            return a;
        }

        // Legacy method: kept for compatibility, now uses efficient shift internally
        public byte[] Shift(byte[] buffer, int count)
        {
            if (buffer == null || buffer.Length == 0)
                return buffer;

            // Copy buffer to avoid mutating input
            var result = new byte[buffer.Length];
            Array.Copy(buffer, result, buffer.Length);
            ShiftArray(result, count);
            return result;
        }
    }
}
