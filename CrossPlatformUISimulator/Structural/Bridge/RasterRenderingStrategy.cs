using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CrossPlatformUISimulator.Common.Interfaces;
using CrossPlatformUISimulator.Common.Models;

namespace CrossPlatformUISimulator.Structural.Bridge;

public sealed class RasterRenderingStrategy : IRenderingStrategy
{
    public void DrawBackground(Rectangle rect, Color fill)
    {
        Console.WriteLine($"[Raster] Fill background ({rect.X},{rect.Y}) {rect.Width}x{rect.Height} with RGB({fill.R},{fill.G},{fill.B})");
    }

    public void DrawBorder(Rectangle rect, Color stroke, float thickness)
    {
        Console.WriteLine($"[Raster] Draw border thickness {thickness} with color RGB({stroke.R},{stroke.G},{stroke.B})");
    }

    public void DrawText(string text, FontMetrics font, Point position, Color color)
    {
        Console.WriteLine($"[Raster] Draw text '{text}' at ({position.X},{position.Y}) with font {font.FontFamily} {font.Size}pt");
    }

    public bool HitTest(Rectangle bounds, Point cursor)
    {
        return cursor.X >= bounds.X && cursor.X <= bounds.X + bounds.Width &&
               cursor.Y >= bounds.Y && cursor.Y <= bounds.Y + bounds.Height;
    }

    public void DisposeResources()
    {
        Console.WriteLine("[Raster] Disposing resources.");
    }
}
