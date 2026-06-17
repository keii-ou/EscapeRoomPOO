using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EscapeRoomPOO
{
    public class PiedraRosettaPuzzle : Puzzle
    {
        public bool Found { get; private set; } = false;

        public PiedraRosettaPuzzle() : base("Piedra Rosetta", "Busca la piedra que te ayudará a descifrar los jeroglíficos")
        {
        }

        public override bool CheckSolution()
        {
            Found = true;
            CompletePuzzle();
            return true;
        }
    }
}
