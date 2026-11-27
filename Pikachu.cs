using System;
using System.Collections.Generic;
using System.Text;

namespace Pikachu_oppgave
{
    internal class Pokemon
    {
        public string Name;
        public int Health;
        public int Level;
        public Pokemon(string name, int health, int level)
        {
            Name = name;
            Health = health;
            Level = level;
        }
    }
}
