using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrossPlatformUISimulator.Structural.Adapter;

public sealed class LegacyGraphicsEngine
{
    public void InitializeRawContext(IntPtr windowHandle)
    {
        Console.WriteLine("[Legacy] Init context");
    }

    public void DrawNativeButton(int x, int y, int width, int height, string legacyLabel)
    {
        Console.WriteLine($"[Legacy] Button at ({x},{y}) {width}x{height} '{legacyLabel}'");
    }

    public void RenderTextRaster(string fontName, int size, int r, int g, int b, int x, int y, string text)
    {
        Console.WriteLine($"[Legacy] Text '{text}' at ({x},{y}) with font {fontName} {size}pt");
    }

    public void ShowModalWindow(IntPtr parent, string title, bool blockInput)
    {
        Console.WriteLine($"[Legacy] Modal window '{title}'");
    }
}