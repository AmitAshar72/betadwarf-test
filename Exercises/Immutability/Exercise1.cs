// TODO: Make Dna immutable without removing any functions.

namespace Exercises.Immutability
{
	using System.Collections.Generic;
	using System.Collections.ObjectModel;

	public enum Pair
    {
        AxT,
        GxC
    }

    public class Dna
    {
        // The DNA chain is now an immutable (read-only) list
        private readonly IReadOnlyList<Pair> _chain;

        // Returns the number of pairs in the chain
        public int Count
        {
            get { return _chain.Count; }
        }

        // Indexer to access a pair at a specific position
        public Pair this[int index]
        {
            get { return _chain[index]; }
        }

        // Default constructor initializes an empty, immutable chain
        public Dna()
        {
            _chain = new List<Pair>().AsReadOnly();
        }

        // Private constructor used internally to create new Dna instances with a given chain
        private Dna(IReadOnlyList<Pair> chain)
        {
            _chain = chain;
        }

        // Returns a new Dna instance with the added pair (does not modify the current instance)
        public Dna Add(Pair pair)
        {
            var newChain = new List<Pair>(_chain) { pair };
            return new Dna(newChain.AsReadOnly());
        }

        // Returns a new Dna instance with the pairs from the provided Dna concatenated (does not modify the current instance)
        public Dna Concat(Dna dna)
        {
            var newChain = new List<Pair>(_chain);
            for (var i = 0; i < dna.Count; ++i)
                newChain.Add(dna[i]);
            return new Dna(newChain.AsReadOnly());
        }
    }
}
