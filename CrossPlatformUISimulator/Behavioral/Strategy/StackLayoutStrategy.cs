using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CrossPlatformUISimulator.Common.Interfaces;
using CrossPlatformUISimulator.Common.Models;

namespace CrossPlatformUISimulator.Behavioral.Strategy;

public enum Orientation { Vertical, Horizontal }

public sealed class StackLayoutStrategy : ILayoutStrategy
{
    private readonly Orientation _orientation;

    public StackLayoutStrategy(Orientation orientation)
    {
        _orientation = orientation;
    }

    public IReadOnlyDictionary<IUIComponent, Rectangle> CalculateBounds(
        IContainerComponent container,
        LayoutContext context)
    {
        var result = new Dictionary<IUIComponent, Rectangle>();
        int x = context.Padding;
        int y = context.Padding;

        foreach (var child in container.Children)
        {
            var childBounds = child.BoundingBox;
            var newBounds = _orientation == Orientation.Vertical
                ? new Rectangle(x, y, childBounds.Width, childBounds.Height)
                : new Rectangle(x, y, childBounds.Width, childBounds.Height);

            result[child] = newBounds;

            if (_orientation == Orientation.Vertical)
                y += childBounds.Height + context.Spacing;
            else
                x += childBounds.Width + context.Spacing;
        }

        Console.WriteLine($"[StackLayout] Calculated bounds for {result.Count} children");
        return result;
    }
}
