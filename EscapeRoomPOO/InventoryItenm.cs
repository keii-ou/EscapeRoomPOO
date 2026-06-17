using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EscapeRoomPOO
{
    public class InventoryItem
    {
        public string Name { get; set; }
        public int Id { get; set; }

        public InventoryItem(string name, int id)
        {
            Name = name;
            Id = id;
        }
    }
}
