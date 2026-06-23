using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CrossPlatformUISimulator.Common.Models;

namespace CrossPlatformUISimulator.Behavioral.ChainOfResponsibility;

public sealed class ValidationHandler : IUIEventHandler
{
    private IUIEventHandler? _next;

    public IUIEventHandler SetNext(IUIEventHandler next)
    {
        _next = next;
        return next;
    }

    public bool Handle(UIEvent @event)
    {
        if (string.IsNullOrWhiteSpace(@event.TargetComponentId))
        {
            Console.WriteLine("[ValidationHandler] Invalid event: TargetComponentId is empty.");
            return false;
        }

        Console.WriteLine("[ValidationHandler] Event validated.");
        return _next?.Handle(@event) ?? true;
    }
}
