// TODO: Abstract platform service instantiation using a factory.
// NOTE: Ideally, platform-specific instantiation would be handled in a factory under the dependencies folder.
// However, as per test rules, we cannot edit the dependencies, so the factory is implemented locally here.

namespace Exercises.Patterns
{
	using Exercises.Dependencies;

	public class E1
    {
        // Local factory for platform-specific services.
        // This would normally be in the dependencies folder, but is implemented here due to restrictions.
        private class LocalPlatformFactory
        {
            // Returns the correct storage implementation for the current platform
            public IPersistentStorage CreateStorage()
            {
#if XBOX
                // Xbox-specific storage
                return new XboxStorage();
#elif PS4
                // PS4-specific storage
                return new Ps4Storage();
#else
                // Default to desktop storage
                return new DesktopStorage();
#endif
            }

            // Returns the correct display implementation for the current platform
            public IDisplay CreateDisplay()
            {
#if XBOX
                // Xbox-specific display
                return new XboxDisplay();
#elif PS4
                // PS4-specific display
                return new Ps4Display();
#else
                // Default to desktop display
                return new DesktopDisplay();
#endif
            }
        }

        public void Run()
        {
            // Use the local factory to abstract away platform-specific instantiation
            var factory = new LocalPlatformFactory();
            IPersistentStorage storage = factory.CreateStorage();
            IDisplay display = factory.CreateDisplay();

            // Use the created services as before
            storage.Write("/test/myfile.conf", new byte[] { 0, 1, 0, 0, 0, 1 });
            display.Write(new byte[] { 0, 1, 0, 0, 0, 1 });
        }
    }
}
