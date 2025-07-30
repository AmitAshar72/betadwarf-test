// TODO: InvalidOperationException is catched by SetSensitivity consumer but
// exception data is not forwarded. Fix it.
// FIXED: Pass the caught exception as the inner exception to InvalidOperationException to preserve the original exception data and stack trace.
// This allows consumers to access the original cause via the InnerException property.

namespace Exercises.Exceptions
{
	using System;
	using System.Collections.Generic;
	using Exercises.Dependencies;

	public class E2
    {
        private readonly IEnumerable<Sensor> _sensors;

        public E2(IEnumerable<Sensor> sensors)
        {
            _sensors = sensors;
        }

        public void SetSensitivy(int i)
        {
            try
            {
                foreach(var s in _sensors)
                    s.SetSensitivity(i);
            }
            catch (SensorFailedException exception)
            {
                //The exception is not preserved and only a generic message is returned, hence the error
                //throw new InvalidOperationException("Could not set value");
                throw new InvalidOperationException("Could not set value", exception);
            }
        }
    }
}
