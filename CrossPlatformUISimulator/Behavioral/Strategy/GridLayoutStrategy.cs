using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CrossPlatformUISimulator.Common.Interfaces;
using CrossPlatformUISimulator.Common.Models;

namespace CrossPlatformUISimulator.Behavioral.Strategy;

public sealed class GridLayoutStrategy : ILayoutStrategy
{
    private readonly int _columns;
    private readonly int _rows;

    public GridLayoutStrategy(int columns, int rows)
    {
        if (columns <= 0 || rows <= 0)
            throw new ArgumentException("Columns and rows must be positive.");
        _columns = columns;
        _rows = rows;
    }

    public IReadOnlyDictionary<IUIComponent, Rectangle> CalculateBounds(
        IContainerComponent container,
        LayoutContext context)
    {
        var result = new Dictionary<IUIComponent, Rectangle>();
        int totalWidth = context.AvailableSize.Width - context.Padding * 2;
        int totalHeight = context.AvailableSize.Height - context.Padding * 2;

        int cellWidth = totalWidth / _columns;
        int cellHeight = totalHeight / _rows;

        int index = 0;
        foreach (var child in container.Children)
        {
            int col = index % _columns;
            int row = index / _columns;

            if (row >= _rows) break;

            int x = context.Padding + col * cellWidth;
            int y = context.Padding + row * cellHeight;

            result[child] = new Rectangle(x, y, cellWidth, cellHeight);
            index++;
        }

        Console.WriteLine($"[GridLayout] Calculated bounds for {result.Count} children in {_columns}x{_rows} grid");
        return result;
    }
}
