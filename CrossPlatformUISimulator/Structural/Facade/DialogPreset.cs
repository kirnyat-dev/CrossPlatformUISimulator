using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CrossPlatformUISimulator.Common.Models;

namespace CrossPlatformUISimulator.Structural.Facade;

public sealed record DialogPreset(string Title, Size Size, ThemeType? Theme, DecoratorConfig[]? Decorators);