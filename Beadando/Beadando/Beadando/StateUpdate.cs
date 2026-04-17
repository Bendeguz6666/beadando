using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

 
namespace Beadando
{
    internal class StateUpdate
    {
        public static List<State> GetNextStates(State state)
        {
            var result = new List<State>();

            char player;
            if (state.WhiteTurn)
            {
                player = 'W';
            }
            else
            {
                player = 'B';
            }

            char[] board = state.Board.ToCharArray();

            for (int i = 0; i < 9; i++)
            {
                if (board[i] != player) continue;

                int x = i / 3;
                int y = i % 3;

                for (int k = 0; k < 8; k++)
                {
                    int nx = x + Operátor.dx[k];
                    int ny = y + Operátor.dy[k];

                    if (nx < 0 || ny < 0 || nx >= 3 || ny >= 3)
                        continue;

                    int ni = nx * 3 + ny;

                    if (board[ni] != '.') continue;

                    char[] newBoard = (char[])board.Clone();
                    newBoard[ni] = player;
                    newBoard[i] = '.';

                    result.Add(new State(
                        new string(newBoard),
                        !state.WhiteTurn
                    ));
                }
            }

            return result;
        }
    }
}
