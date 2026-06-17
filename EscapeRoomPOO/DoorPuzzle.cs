using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EscapeRoomPOO
{
    public class DoorPuzzle : Puzzle
    {

        private List<int> correctOrder = new List<int> { 1, 3, 2, 5, 4 };
        private List<int> userOrder = new List<int>();  

        public DoorPuzzle() : base("La puerta final", "Primero el fuego alumbró el camino, después el Disco Dorado te forzó a ayudarlo, vuelve al momento en el que recordaste tu tiempo, seguiste buscando entre las sombras, y al final, la traducción te dió el último señuelo para tu escape, solo así romperás el sello ancestral!")
        { }

        public void PressSymbol(int id)
        {
            userOrder.Add(id);

            if (userOrder.Count == correctOrder.Count)
            {
                if (CheckSolution())
                {
                    MessageBox.Show(GameTexts.T("msg.door_riddle_solved"));
                }

                else
                {
                    MessageBox.Show(GameTexts.T("msg.symbol_order_wrong"));
                    userOrder.Clear();  
                }
            }

        }

        public override bool CheckSolution()
        {
            return userOrder.SequenceEqual(correctOrder);
        }
    }
}
