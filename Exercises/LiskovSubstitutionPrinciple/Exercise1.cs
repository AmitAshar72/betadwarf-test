// TODO: By using the following classes we're breaking an implicit contract. Fix it.
//
// FIXED: Refactored to follow the Liskov Substitution Principle (LSP).
// - Square no longer inherits from Rectangle, as their behaviors are not substitutable.
// - Both Rectangle and Square now implement ISurface directly, each with their own properties.
// - Added CalculateArea() to ISurface for meaningful polymorphism.

namespace Exercises.LiskovSubstitutionPrinciple
{
    // ISurface now defines a contract for calculating area
    public interface ISurface
    {
        double CalculateArea();
    }

    // Rectangle has independent Width and Height
    // Implements ISurface directly
    public class Rectangle : ISurface
    {
        public int Width { get; set; }
        public int Height { get; set; }

        public double CalculateArea()
        {
            return Width * Height;
        }
    }

    // Square is no longer a subclass of Rectangle
    // It has a single Side property and its own area calculation
    public class Square : ISurface
    {
        public int Side { get; set; }

        public double CalculateArea()
        {
            return Side * Side;
        }
    }

    // Disk implements ISurface and provides its own area calculation
    public class Disk : ISurface
    {
        public int Radius { get; set; }

        public double CalculateArea()
        {
            return Math.PI * Radius * Radius;
        }
    }
}
