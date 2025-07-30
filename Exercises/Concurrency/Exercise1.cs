// TODO: DisplayMessageQueue contains a bug. Fix it.
// Add and Reset could come from the main thread.

namespace Exercises.Concurrency
{
	using System.Collections.Generic;
	using System.Timers;
	using Exercises.Dependencies;

	public class DisplayMessageQueue
    {
        private readonly Display _display;
        private readonly Timer _timer;
        private readonly Queue<string> _messages;
        // Lock object to synchronize access to the message queue for thread safety
        private readonly object _lock = new object();

        public DisplayMessageQueue(Display display)
        {
            _display = display;
            _timer = new Timer(1000);
            _messages = new Queue<string>();

            _timer.AutoReset = true;
            _timer.Elapsed += (o, a) => OnElapsed();
            _timer.Start();
        }

        public void Add(string message)
        {
            // Lock to ensure only one thread can enqueue at a time
            lock (_lock)
            {
                _messages.Enqueue(message);
            }
        }
        public void Reset()
        {
            // Lock to ensure only one thread can clear the queue at a time
            lock (_lock)
            {
                _messages.Clear();
            }
        }

        private void OnElapsed()
        {
            string message = null;
            // Lock to ensure only one thread can dequeue at a time
            lock (_lock)
            {
                if (_messages.Count == 0)
                    return;
                message = _messages.Dequeue();
            }
            _display.ThreadSafePrint(message);
        }
    }
}
