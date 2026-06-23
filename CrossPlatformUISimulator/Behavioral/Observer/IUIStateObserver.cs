using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CrossPlatformUISimulator.Common.Interfaces;

namespace CrossPlatformUISimulator.Behavioral.Observer;

public interface IUIStateObserver
{
    void OnStateChange(IUIComponent component, UIStateChangeData data);
    void OnError(IUIComponent component, Exception error);
}
