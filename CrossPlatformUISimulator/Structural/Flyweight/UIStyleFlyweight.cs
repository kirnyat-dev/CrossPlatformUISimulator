using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CrossPlatformUISimulator.Common.Models;

namespace CrossPlatformUISimulator.Structural.Flyweight;

public sealed class UIStyleFlyweight : IUIStyleFlyweight
{
    public Guid StyleId { get; }
    public FontMetrics Font { get; }
    public ColorPalette Palette { get; }
    public byte[]? IconBytes { get; }

    internal UIStyleFlyweight(StyleKey key)
    {
        StyleId = Guid.NewGuid();
        Font = new FontMetrics(key.FontFamily, key.FontSize);
        Palette = key.Palette;
        IconBytes = null;
    }
}
