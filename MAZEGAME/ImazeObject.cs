using System;
using System.Collections.Generic;
using System.Text;

namespace MAZEGAME
{
    internal interface ImazeObject
    {
        char Icone { get;  }
        bool Isolid { get; }
    }
}
