using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CrossPlatformUISimulator.Common.Models;
using CrossPlatformUISimulator.Structural.Facade;

namespace CrossPlatformUISimulator.Behavioral.ChainOfResponsibility;

public sealed class RoutingHandler : IUIEventHandler
{
    private IUIEventHandler? _next;
    private readonly IUISystemFacade _facade;

    public RoutingHandler(IUISystemFacade facade)
    {
        _facade = facade ?? throw new ArgumentNullException(nameof(facade));
    }

    public IUIEventHandler SetNext(IUIEventHandler next)
    {
        _next = next;
        return next;
    }

    public bool Handle(UIEvent @event)
    {
        Console.WriteLine($"[RoutingHandler] Routing event to component {@event.TargetComponentId}");
        // В реальном проекте здесь был бы поиск компонента через Facade
        return _next?.Handle(@event) ?? true;
    }
}
