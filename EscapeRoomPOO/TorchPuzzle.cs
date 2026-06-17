using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EscapeRoomPOO
{
    public class TorchPuzzle : Puzzle
    {
        private List<int> correctPattern = new List<int> { 2, 4, 1, 3 };

        private List<int> userPattern = new List<int>();

        public TorchPuzzle() : base("El ritmo de las Sombras", "Observa la danza de las antorchas")
        { }

        public void AddClick(int torchId)
        {
            userPattern.Add(torchId);
            if (userPattern.Count == correctPattern.Count)
            {
                CheckSolution();
                
            }    
        }

        public override bool CheckSolution()
        {
            bool isCorrect = userPattern.SequenceEqual(correctPattern);
            if (isCorrect)
            {
                CompletePuzzle();
            }
            else
            {
                userPattern.Clear();
            }
            return isCorrect;   
        }
    }
}
