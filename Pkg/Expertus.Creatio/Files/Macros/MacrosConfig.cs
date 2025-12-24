using System;
using System.Collections.Generic;

namespace Expertus.Creatio.Macros
{
    public class MacrosConfig
    {
        public ICollection<Type> MacrosAssemblyMarkers { get; } = new List<Type>();
    }
}

