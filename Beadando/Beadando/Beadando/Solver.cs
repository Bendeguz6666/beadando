using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Beadando
{
    public class Solver
    {
        public List<Node> Solve(State start, string goal)
        {
            var visited = new HashSet<State>();
            var q = new Queue<Node>();

            q.Enqueue(new Node(start, null, null));
            visited.Add(start);

            while (q.Count > 0)
            {
                var node = q.Dequeue();

                if (node.State.Board == goal)
                    return Reconstruct(node);

                foreach (var next in StateUpdate.GetNextStates(node.State))
                {
                    if (visited.Contains(next)) continue;

                    visited.Add(next);
                    q.Enqueue(new Node(next, node, null));
                }
            }

            return null;
        }

        private List<Node> Reconstruct(Node node)
        {
            var path = new List<Node>();

            while (node != null)
            {
                path.Add(node);
                node = node.Parent;
            }

            path.Reverse();
            return path;
        }
    }
}
