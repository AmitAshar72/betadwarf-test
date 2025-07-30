// TODO: Use injection instead of singleton pattern.

namespace Exercises.SingletonProblems
{
	using System.Collections.ObjectModel;
	using System;
	using System.Collections.Generic;

    public interface INodeManager
    {
        IList<Node> Roots { get; }
        void AddRoot(Node node);
        void RemoveRoot(Node node);
    }

    public class Node
    {
        private Node _parent;
        private readonly IList<Node> _children;
        private readonly IList<Node> _roChildren;
        private readonly INodeManager _nodeManager;

        public Node(INodeManager nodeManager)
        {
            _nodeManager = nodeManager;
            _children = new List<Node>();
            _roChildren = new ReadOnlyCollection<Node>(_children);
        }

        public Node Parent
        {
            get { return _parent; }
            set
            {
                if (_parent == value)
                    return;

                if(_parent == null)
                    _nodeManager.RemoveRoot(this);

                if (_parent != null)
                    _parent._children.Remove(this);

                _parent = value;

                if(_parent != null)
                    _parent._children.Add(this);

                if (_parent == null)
                    _nodeManager.AddRoot(this);
            }
        }
        public IList<Node> Children
        {
            get { return _roChildren; }
        }
    }

    public class NodeManager : INodeManager
    {
        private IList<Node> _roots;

        public IList<Node> Roots { get; private set; }

        public NodeManager()
        {
            _roots = new List<Node>();
            Roots = new ReadOnlyCollection<Node>(_roots);
        }

        public void AddRoot(Node node)
        {
            if (_roots.Contains(node))
                throw new ArgumentException("node");

            _roots.Add(node);
        }
        
        public void RemoveRoot(Node node)
        {
            if (!_roots.Contains(node))
                throw new ArgumentException("node");

            _roots.Remove(node);
        }
    }

    public class E2
    {
        public static void Init()
        {
            var nodeManager = new NodeManager();
            
            var n0 = new Node(nodeManager);
            var n1 = new Node(nodeManager);
            var n2 = new Node(nodeManager);
            var n3 = new Node(nodeManager);
            var n4 = new Node(nodeManager);

            n1.Parent = n0;
            n2.Parent = n1;
            n3.Parent = n2;
            n4.Parent = n2;

            n2.Parent = null;
            n4.Parent = null;

            Console.WriteLine(nodeManager.Roots.Count + " roots.");
        }
    }
}
