// TODO: NotifierService has poor structural design. Fix it.

namespace Exercises.DependencyInversionPrinciple
{
	using Exercises.Dependencies;

	// Applying Dependency Inversion Principle: define abstractions for dependencies
	public interface ILogger
	{
		void Log(string message);
	}

	public interface INotificationService
	{
		void Send(string address, string content);
	}

	// Adapter for Logger to match ILogger interface
	public class LoggerAdapter : ILogger
	{
		private readonly Logger _logger = new Logger();

		public void Log(string message)
		{
			_logger.Log(message);
		}
	}

	// Adapter for Email to match INotificationService interface
	public class EmailAdapter : INotificationService
	{
		private readonly Email _email = new Email();

		public void Send(string address, string content)
		{
			_email.Send(address, content);
		}
	}

	// NotifierService now depends on abstractions, not concrete implementations
	public class NotifierService
    {
        private readonly ILogger _logger;
        private readonly INotificationService _notificationService;

        // Constructor injection for dependencies
        public NotifierService(ILogger logger, INotificationService notificationService)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _notificationService = notificationService ?? throw new ArgumentNullException(nameof(notificationService));
        }

        public void Notify()
        {
            _logger.Log("OK");
            _notificationService.Send("john@doe.com", "OK");
        }
    }

    public class E1
    {
        public void Init()
        {
            // Injecting dependencies using adapters
            var logger = new LoggerAdapter();
            var emailService = new EmailAdapter();
            var notifierService = new NotifierService(logger, emailService);
            notifierService.Notify();
        }
    }
}
