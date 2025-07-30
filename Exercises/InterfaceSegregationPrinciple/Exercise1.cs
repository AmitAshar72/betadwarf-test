// Refactored to follow the Interface Segregation Principle (ISP)
// by splitting interfaces so classes only implement what they need.

namespace Exercises.InterfaceSegregationPrinciple
{
    using Exercises.Dependencies;

    // Interface for items that can be consumed (used or activated)
    public interface IConsumable
    {
        void Consume(); // Use or activate the item
        int Count { get; } // Number of uses left
    }

    // Interface for items that can be dropped or disposed
    public interface IDroppable
    {
        void Drop(); // Remove or discard the item
    }

    // Interface for items that can be both consumed and dropped
    public interface IConsumableAndDroppable : IConsumable, IDroppable
    {
    }

    // Potion can be consumed and dropped
    public class Potion : IConsumableAndDroppable
    {
        private readonly PotionManager _manager;

        public int Count { get; private set; }

        public Potion(PotionManager manager, int count)
        {
            _manager = manager;
            Count = count;
        }

        // Decrease count and notify manager when consumed
        public void Consume()
        {
            if (Count > 0)
            {
                Count--;
                _manager.Consume();
            }
        }

        // Drop sets count to zero (removes all potions)
        public void Drop()
        {
            Count = 0;
        }
    }

    // Spell can only be consumed (cast), not dropped
    public class Spell : IConsumable
    {
        private readonly SpellManager _manager;

        public int Count { get; private set; }

        public Spell(SpellManager manager, int count)
        {
            _manager = manager;
            Count = count;
        }

        // Decrease count and notify manager when consumed (cast)
        public void Consume()
        {
            if (Count > 0)
            {
                Count--;
                _manager.Invoke();
            }
        }
    }
}
