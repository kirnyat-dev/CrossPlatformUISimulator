using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CrossPlatformUISimulator.Common.Interfaces;
using CrossPlatformUISimulator.Creational.Singleton;

namespace CrossPlatformUISimulator.Behavioral.Observer;

public sealed class TelemetryObserver : IUIStateObserver
{
    private readonly IApplicationTelemetry _telemetry;

    public TelemetryObserver(IApplicationTelemetry telemetry)
    {
        _telemetry = telemetry ?? throw new ArgumentNullException(nameof(telemetry));
    }

    public void OnStateChange(IUIComponent component, UIStateChangeData data)
    {
        Console.WriteLine($"[TelemetryObserver] {component.Id} changed state: {data.StateType} from {data.OldValue} to {data.NewValue}");
        _telemetry.LogOperation("State", data.StateType, TimeSpan.Zero, $"{component.Id}");
    }

    public void OnError(IUIComponent component, Exception error)
    {
        Console.WriteLine($"[TelemetryObserver] Error on {component.Id}: {error.Message}");
        _telemetry.LogOperation("Error", component.Id, TimeSpan.Zero, error.Message);
    }
}
