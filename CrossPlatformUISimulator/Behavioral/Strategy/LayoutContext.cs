using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CrossPlatformUISimulator.Common.Models;

namespace CrossPlatformUISimulator.Behavioral.Strategy;

public readonly record struct LayoutContext(
    int Padding,
    int Spacing,
    Size AvailableSize,
    float DpiScale);
