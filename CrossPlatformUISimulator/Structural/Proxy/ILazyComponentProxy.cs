using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CrossPlatformUISimulator.Common.Interfaces;

namespace CrossPlatformUISimulator.Structural.Proxy;

public interface ILazyComponentProxy : IUIComponent
{
    bool IsMaterialized { get; }
    void Materialize();
    IUIComponent GetRealSubject();
}
