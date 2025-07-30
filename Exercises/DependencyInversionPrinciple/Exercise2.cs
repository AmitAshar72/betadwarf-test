// TODO: NotifierModule has poor structural design. Fix it.

namespace Exercises.DependencyInversionPrinciple
{
    using Exercises.Dependencies;

    // Applying Dependency Inversion Principle: define local abstractions for dependencies
    public interface ILogger2
    {
        void Log(string message);
    }

    public interface IEmail2
    {
        void Send(string address, string content);
    }

    // Local adapter for Logger to match ILogger2 interface
    public class Logger2Adapter : ILogger2
    {
        private readonly Logger _logger = new Logger();
        public void Log(string message) => _logger.Log(message);
    }

    // Local adapter for Email to match IEmail2 interface
    public class Email2Adapter : IEmail2
    {
        private readonly Email _email = new Email();
        public void Send(string address, string content) => _email.Send(address, content);
    }

    // NotifierModule now depends on abstractions, not concrete implementations
    public class NotifierModule
    {
        private readonly ILogger2 _logger;
        private readonly IEmail2 _email;

        // Constructor injection for dependencies
        public NotifierModule(ILogger2 logger, IEmail2 email)
        {
            _logger = logger;
            _email = email;
        }

        public void Notify()
        {
            _logger.Log("OK");
            _email.Send("john@doe.com", "OK");
        }
    }

    public class E2
    {
        public void Init()
        {
            // Injecting dependencies using local adapters
            var module = new NotifierModule(new Logger2Adapter(), new Email2Adapter());
            module.Notify();
        }
    }
}
