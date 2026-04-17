using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Beadando
{
    public static class StateKiir
    {
        public static void Print(string board)
        {
            for (int i = 0; i < 9; i++)
            {
                Console.Write(board[i] + " ");
                if (i % 3 == 2) Console.WriteLine();
            }
            Console.WriteLine();
        }

    }
}
