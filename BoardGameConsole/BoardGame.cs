using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BoardGameConsole
{
    internal class BoardGame
    {
        private int id;
        private string name;
        private string category;
        private int playerCount;

        public BoardGame(int id, string name, string category, int playerCount)
        {
            this.id = id;
            this.name = name;
            this.category = category;
            this.playerCount = playerCount;
        }

        public int Id { get => id; set => id = value; }
        public string Name { get => name; set => name = value; }
        public string Category { get => category; set => category = value; }
        public int PlayerCount { get => playerCount; set => playerCount = value; }

        public override string ToString() 
        {
            return $"{Name} ({Category} Max: {PlayerCount} játékos)";
        }
    }
}
