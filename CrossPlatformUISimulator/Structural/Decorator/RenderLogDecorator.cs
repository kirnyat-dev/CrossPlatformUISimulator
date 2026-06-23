using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics;
using CrossPlatformUISimulator.Common.Interfaces;
using CrossPlatformUISimulator.Common.Models;
using CrossPlatformUISimulator.Creational.Singleton;

namespace CrossPlatformUISimulator.Structural.Decorator;

public sealed class RenderLogDecorator : UIComponentDecorator
{
    public RenderLogDecorator(IUIComponent component) : base(component) { }

    public override void Render(IRenderingContext ctx)
    {
        var sw = Stopwatch.StartNew();
        Console.WriteLine($"[RenderLogDecorator] Starting render of {Id}");
        base.Render(ctx);
        sw.Stop();
        var telemetry = ApplicationTelemetrySingleton.Instance;
        telemetry.LogOperation("Render", $"Render_{Id}", sw.Elapsed);
        Console.WriteLine($"[RenderLogDecorator] Render of {Id} completed in {sw.ElapsedMilliseconds}ms");
    }
}
