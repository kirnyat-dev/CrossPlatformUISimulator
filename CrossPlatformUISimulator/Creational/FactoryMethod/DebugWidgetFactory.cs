using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CrossPlatformUISimulator.Common.Interfaces;
using CrossPlatformUISimulator.Common.Models;

namespace CrossPlatformUISimulator.Creational.FactoryMethod;

public sealed class DebugWidgetFactory : IWidgetFactory
{
    public IWidget CreateWidget(WidgetConfig config)
    {
        var widget = new StandardWidgetFactory().CreateWidget(config);
        Console.WriteLine($"[Debug] Created widget {widget.Id} of type {widget.WidgetType}");
        return widget;
    }
}