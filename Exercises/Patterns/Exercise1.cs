namespace Exercises.Patterns
{
	using Exercises.Dependencies;

	public class E1
    {
        // Factory responsible for creating platform-specific services
        private readonly ModuleFactory _factory;

        // Constructor initializes the factory
        public E1()
        {
            _factory = new ModuleFactory();
        }

        public void Run()
        {
            // Use the factory to abstract away platform-specific instantiation
            // This replaces the previous use of preprocessor directives
            IPersistentStorage storage = _factory.CreateStorage();
            IDisplay display = _factory.CreateDisplay();

            // Use the created services as before
            storage.Write("/test/myfile.conf", new byte[] { 0, 1, 0, 0, 0, 1 });
            display.Write(new byte[] {0, 1, 0, 0, 0, 1});
        }
    }
}
