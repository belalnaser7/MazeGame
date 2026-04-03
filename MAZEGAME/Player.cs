using System;
using System.Collections.Generic;
using System.Text;

namespace MAZEGAME
{
    internal class Player : ImazeObject
    {
        public int x { get; set; }
        public int y { get; set; }
        public char Icone => '@';

        public bool Isolid => false;
    }
}
