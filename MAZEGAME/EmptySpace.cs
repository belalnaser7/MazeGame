using System;
using System.Collections.Generic;
using System.Text;

namespace MAZEGAME
{
    internal class EmptySpace : ImazeObject
    {
        public char Icone =>' ';

        public bool Isolid => false;
    }
}
