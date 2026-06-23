using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrossPlatformUISimulator.Behavioral.Memento;

public interface IOriginator
{
    IMemento CreateMemento();
    void Restore(IMemento memento);
}
