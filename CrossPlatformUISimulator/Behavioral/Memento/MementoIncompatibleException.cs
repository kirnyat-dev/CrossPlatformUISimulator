using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrossPlatformUISimulator.Behavioral.Memento;

public sealed class MementoIncompatibleException : Exception
{
    public MementoIncompatibleException(string message) : base(message) { }
    public MementoIncompatibleException(string message, Exception inner) : base(message, inner) { }
}
