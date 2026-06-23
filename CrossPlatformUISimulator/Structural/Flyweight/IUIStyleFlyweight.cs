using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CrossPlatformUISimulator.Common.Models;

namespace CrossPlatformUISimulator.Structural.Flyweight;

public interface IUIStyleFlyweight
{
    Guid StyleId { get; }
    FontMetrics Font { get; }
    ColorPalette Palette { get; }
    byte[]? IconBytes { get; }
}