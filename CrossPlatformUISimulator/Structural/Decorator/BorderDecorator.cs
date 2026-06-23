using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CrossPlatformUISimulator.Common.Interfaces;
using CrossPlatformUISimulator.Common.Models;

namespace CrossPlatformUISimulator.Structural.Decorator;

public sealed class BorderDecorator : UIComponentDecorator
{
    private readonly Color _borderColor;
    private readonly float _thickness;

    public BorderDecorator(IUIComponent component, Color borderColor, float thickness = 1.0f)
        : base(component)
    {
        _borderColor = borderColor;
        _thickness = thickness;
    }

    public override void Render(IRenderingContext ctx)
    {
        Console.WriteLine($"[BorderDecorator] Drawing border around {Id} with color RGB({_borderColor.R},{_borderColor.G},{_borderColor.B})");
        base.Render(ctx);
        Console.WriteLine($"[BorderDecorator] Border drawn.");
    }
}
