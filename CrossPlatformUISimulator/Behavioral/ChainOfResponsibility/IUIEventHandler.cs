using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CrossPlatformUISimulator.Common.Models;

namespace CrossPlatformUISimulator.Behavioral.ChainOfResponsibility;

public interface IUIEventHandler
{
    IUIEventHandler SetNext(IUIEventHandler next);
    bool Handle(UIEvent @event);
}
