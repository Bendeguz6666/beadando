using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Beadando
{
    public class Node
    {
        public State State { get; }
        public Node Parent { get; }
        public string Move { get; }

        public Node(State state, Node parent, string move)
        {
            State = state;
            Parent = parent;
            Move = move;
        }
    }
}
