using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CrossPlatformUISimulator.Common.Interfaces;
using CrossPlatformUISimulator.Common.Models;

namespace CrossPlatformUISimulator.Behavioral.Mediator;

public interface IUIComponentMediator
{
    void Subscribe(Guid componentId, Predicate<UIEvent> filter, Action<IUIComponent, UIEvent> handler);
    void Unsubscribe(Guid componentId, Action<IUIComponent, UIEvent> handler);
    void Notify(UIEvent @event);
}
