using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EscapeRoomPOO
{
    public class RotationPuzzle : Puzzle
    {
        public int[] currentAngles { get; private set; } = new int[3] { 0, 0, 0 };  

        private readonly int[] correctAngles = new int[3] { 90, 180, 270 };

        public RotationPuzzle(): base("El disco dorado", "Los discos se ven algo forzados en este estado, tal vez necesiten un pequeño ajuste")
        { } 

        public void Rotatedisk(int diskIndex)
        {
            if (diskIndex < 0 || diskIndex > 2) return;

            currentAngles[diskIndex] = (currentAngles[diskIndex] + 45) % 360;   

            CheckSolution();
        }

        public override bool CheckSolution()
        {
            bool allAligned = true;
            for (int i = 0; i < 3; i++)
            {
                if (currentAngles[i] != correctAngles[i])
                {
                    allAligned = false;
                    break;
                }
            }

            if (allAligned)
            {
                CompletePuzzle();
            }
            return allAligned;
        }
    }
}
