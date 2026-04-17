using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Beadando
{
    internal class Program
    {
        
        static void Main(string[] args)
        {
            //2.18 feladat

            var start = new State("WWW...BBB", true);
            var goal = "BBB...WWW";

            var solver = new Solver();
            var result = solver.Solve(start, goal);

            if (result == null)
            {
                Console.WriteLine("Nincs megoldás.");
                return;
            }

            Console.WriteLine($"Lépések: {result.Count - 1}");

            foreach (var node in result)
            {
                StateKiir.Print(node.State.Board);
            }

        }
    }
}
