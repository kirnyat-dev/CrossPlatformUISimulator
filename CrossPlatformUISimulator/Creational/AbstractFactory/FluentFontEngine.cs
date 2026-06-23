using CrossPlatformUISimulator.Common.Models;

namespace CrossPlatformUISimulator.Creational.AbstractFactory;

public sealed partial class FluentThemeFactory
{
    private sealed class FluentFontEngine : IFontEngine
    {
        public FontMetrics GetFontMetrics(string fontFamily, int size)
        {
            return new FontMetrics(fontFamily, size);
        }
    }
}