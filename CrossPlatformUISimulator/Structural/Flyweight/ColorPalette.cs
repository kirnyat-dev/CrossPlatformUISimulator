using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CrossPlatformUISimulator.Common.Models;

namespace CrossPlatformUISimulator.Structural.Flyweight;

public readonly record struct ColorPalette(Color Primary, Color Secondary, Color Background);
