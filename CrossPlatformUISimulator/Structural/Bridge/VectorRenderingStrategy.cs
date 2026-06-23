using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CrossPlatformUISimulator.Common.Interfaces;
using CrossPlatformUISimulator.Common.Models;

namespace CrossPlatformUISimulator.Structural.Bridge;

public sealed class VectorRenderingStrategy : IRenderingStrategy
{
    public void DrawBackground(Rectangle rect, Color fill)
    {
        Console.WriteLine($"[Vector] Fill background with path ({rect.X},{rect.Y}) {rect.Width}x{rect.Height}");
    }

    public void DrawBorder(Rectangle rect, Color stroke, float thickness)
    {
        Console.WriteLine($"[Vector] Stroke border with thickness {thickness}");
    }

    public void DrawText(string text, FontMetrics font, Point position, Color color)
    {
        Console.WriteLine($"[Vector] Draw text '{text}' using vector font");
    }

    public bool HitTest(Rectangle bounds, Point cursor)
    {
        return cursor.X >= bounds.X && cursor.X <= bounds.X + bounds.Width &&
               cursor.Y >= bounds.Y && cursor.Y <= bounds.Y + bounds.Height;
    }

    public void DisposeResources()
    {
        Console.WriteLine("[Vector] Disposing resources.");
    }
}
