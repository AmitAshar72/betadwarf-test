// TODO: Improve encapsulation of SensorFilter.

namespace Exercises.Encapsulation
{
	using System;
	using System.Collections.Generic;
	using System.Linq;
	using Exercises.Dependencies;

	// SensorFilter implements a moving average filter for sensor values.
	// Encapsulation improvements:
	// - Internal state is private and readonly where possible
	// - Buffer is exposed as read-only
	// - Event handler is private
	// - Public interface is minimal and safe
	public class SensorFilter
    {
        private const int MaxBufferSize = 10; // Maximum number of values in the buffer

        private int _index = 0; // Current index for circular buffer
        private readonly Sensor _sensor; // The sensor being filtered
        private int _value; // Current filtered value (moving average)
        private readonly List<int> _buffer; // Internal buffer for recent values

        // Constructor: initializes buffer and subscribes to sensor events
        public SensorFilter(Sensor sensor)
        {
            _sensor = sensor ?? throw new ArgumentNullException(nameof(sensor));
            _buffer = new List<int>(Enumerable.Repeat(0, MaxBufferSize));
            _sensor.ValueChanged += OnValueChanged;
        }

        // Read-only access to current filtered value
        public int Value => _value;

        // Read-only access to sensor (if needed for external configuration)
        public Sensor Sensor => _sensor;

        // Read-only access to buffer values (returns a copy to prevent external modification)
        public IReadOnlyList<int> BufferValues => _buffer.AsReadOnly();

        // Returns the buffer size (always MaxBufferSize)
        public int BufferSize => MaxBufferSize;

        // Handles sensor value changes (private: not exposed outside)
        private void OnValueChanged(int value)
        {
            _buffer[_index] = value;
            _index = (_index + 1) % MaxBufferSize;

            _value = (int)_buffer.Average();
        }

        // Allows manual update of the filter (optional public method)
        public void UpdateValue(int value)
        {
            OnValueChanged(value);
        }

        // Resets the filter to initial state
        public void Reset()
        {
            _index = 0;
            _buffer.Clear();
            _buffer.AddRange(Enumerable.Repeat(0, MaxBufferSize));
            _value = 0;
        }
    }
}
