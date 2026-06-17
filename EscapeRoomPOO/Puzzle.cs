using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EscapeRoomPOO
{
    public abstract class Puzzle
    {
        public string? Name { get; set; }
        public bool Solved { get; set; }    

        public string? Hint { get; set; }   


        public event EventHandler? OnSolved;

        public Puzzle(string? name, string? hint)
        {
            Name = name;
            Hint = hint;
            Solved = false;
        }

        public abstract bool CheckSolution();

        protected void CompletePuzzle()
        {
            Solved = true;
            OnSolved?.Invoke(this, EventArgs.Empty);
        }   
    }
}