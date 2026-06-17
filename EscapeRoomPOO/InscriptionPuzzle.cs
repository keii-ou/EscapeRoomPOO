using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EscapeRoomPOO
{
    public class InscriptionPuzzle : Puzzle
    {
        public InscriptionPuzzle() : base("Tu hora está aquí", "Solo aquel que sea consiente de su tiempo, logrará continuar")
        {
        }

        public bool CheckTime(int hour,int minute)
        {
            var now = DateTime.Now; 
            if (now.Hour == hour && now.Minute == minute)
            {
                CompletePuzzle();
                return true;
            }   
             return false;
        }

        public override bool CheckSolution() => Solved;
        
    }
}
