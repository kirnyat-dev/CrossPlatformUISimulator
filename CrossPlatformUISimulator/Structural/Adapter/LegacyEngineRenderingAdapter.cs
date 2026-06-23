using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CrossPlatformUISimulator.Common.Interfaces;
using CrossPlatformUISimulator.Common.Models;

namespace CrossPlatformUISimulator.Structural.Adapter;

public sealed class LegacyEngineRenderingAdapter : IRenderingStrategy
{
    private readonly LegacyGraphicsEngine _engine;

    public LegacyEngineRenderingAdapter(LegacyGraphicsEngine engine)
    {
        _engine = engine ?? throw new ArgumentNullException(nameof(engine));
    }

    public void DrawBackground(Rectangle rect, Color fill)
    {
        _engine.DrawNativeButton(rect.X, rect.Y, rect.Width, rect.Height, "bg");
    }

    public void DrawBorder(Rectangle rect, Color stroke, float thickness)
    {
        Console.WriteLine($"[Adapter] Border not supported in legacy engine. Skipping.");
    }

    public void DrawText(string text, FontMetrics font, Point position, Color color)
    {
        _engine.RenderTextRaster(font.FontFamily, font.Size, color.R, color.G, color.B,
            position.X, position.Y, text);
    }

    public bool HitTest(Rectangle bounds, Point cursor)
    {
        return cursor.X >= bounds.X && cursor.X <= bounds.X + bounds.Width &&
               cursor.Y >= bounds.Y && cursor.Y <= bounds.Y + bounds.Height;
    }

    public void DisposeResources()
    {
        Console.WriteLine("[Adapter] Disposing resources.");
    }
}