using System;

namespace EscapeRoomPOO
{
    public class Jungle
    {
      
        public int X { get; private set; } = 0;
        public int Y { get; private set; } = 0;

       
        public void MoveNorth()
        {
            Y++;
        }

        
        public void MoveSouth()
        {
            Y--;
        }

       
        public void MoveEast()
        {
            X++;
        }

        
        public void MoveWest()
        {
            X--;
        }

        public void SetPosition(int x, int y)
        {
            X = x;
            Y = y;
        }

       
        public string GetPosition()
        {
           
            if (X == 0 && Y == 0) return "Jungle Center";
            if (X == 0 && Y == 1) return "Parked jeep";
            if (X == -1 && Y == 0) return "Tire Scene";
            if (X == 1 && Y == 0) return "Gasoline Scene";
            if (X == 0 && Y == -1) return "Key Scene";

           
            return "Jungle Center";
        }
    }
}
