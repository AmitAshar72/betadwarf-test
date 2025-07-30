namespace Exercises.Dependencies
{
    // Factory class responsible for creating platform-specific service instances
    // Centralizes the logic for selecting the correct implementation based on compilation flags
    public class ModuleFactory
    {
        // Creates the appropriate IPersistentStorage implementation for the current platform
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

        // Creates the appropriate IDisplay implementation for the current platform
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
}
