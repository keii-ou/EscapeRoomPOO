using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EscapeRoomPOO
{
    public class TranslationPuzzle : Puzzle 
    {

        private string correctWord = "HOONAH";

        public TranslationPuzzle() : base("La lengua perdida", "Los antiguos mayas jamás se irían sin dejar registros")
        { }

        public bool TranslationAttempt(string input)
        {
            if (input.ToUpper() == correctWord)
            {
                CompletePuzzle();
                return true;
            }

            return false;
        }
            public override bool CheckSolution() => Solved;
    }
}
