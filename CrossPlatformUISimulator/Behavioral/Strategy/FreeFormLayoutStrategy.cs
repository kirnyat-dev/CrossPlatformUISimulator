using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CrossPlatformUISimulator.Common.Interfaces;
using CrossPlatformUISimulator.Common.Models;

namespace CrossPlatformUISimulator.Behavioral.Strategy;

public sealed class FreeFormLayoutStrategy : ILayoutStrategy
{
    public IReadOnlyDictionary<IUIComponent, Rectangle> CalculateBounds(
        IContainerComponent container,
        LayoutContext context)
    {
        var result = new Dictionary<IUIComponent, Rectangle>();

        foreach (var child in container.Children)
        {
            result[child] = child.BoundingBox;
        }

        Console.WriteLine($"[FreeFormLayout] Using existing bounds for {result.Count} children");
        return result;
    }
}
