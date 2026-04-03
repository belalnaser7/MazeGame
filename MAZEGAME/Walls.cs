using System;
using System.Collections.Generic;
using System.Text;

namespace MAZEGAME
{
    internal class Walls : ImazeObject
    {
        public char Icone { get => '#'; }
        public bool Isolid { get => true;  }
    }
}
