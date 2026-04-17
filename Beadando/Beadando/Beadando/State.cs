using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Beadando
{
    public class State
    {
        public string Board { get; }
        public bool WhiteTurn { get; }

        public State(string board, bool whiteTurn)
        {
            Board = board;
            WhiteTurn = whiteTurn;
        }

        public override int GetHashCode()
        {
            return (Board + WhiteTurn).GetHashCode();
        }

        public override bool Equals(object obj)
        {
            return obj is State other &&
                   Board == other.Board &&
                   WhiteTurn == other.WhiteTurn;
        }

    }

}
