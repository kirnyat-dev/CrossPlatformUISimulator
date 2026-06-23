using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CrossPlatformUISimulator.Common.Models;
using CrossPlatformUISimulator.Creational.Singleton;

namespace CrossPlatformUISimulator.Behavioral.ChainOfResponsibility;

public sealed class FallbackHandler : IUIEventHandler
{
    private readonly IApplicationTelemetry _telemetry;

    public FallbackHandler(IApplicationTelemetry telemetry)
    {
        _telemetry = telemetry ?? throw new ArgumentNullException(nameof(telemetry));
    }

    public IUIEventHandler SetNext(IUIEventHandler next)
    {
        // Fallback - последний в цепочке, игнорируем
        return this;
    }

    public bool Handle(UIEvent @event)
    {
        Console.WriteLine($"[FallbackHandler] Event not handled by any handler. Logging...");
        _telemetry.LogOperation("Event", "Unhandled", TimeSpan.Zero, @event.EventType);
        return true;
    }
}
