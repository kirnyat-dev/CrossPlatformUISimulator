using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CrossPlatformUISimulator.Common.Models;

namespace CrossPlatformUISimulator.Creational.FactoryMethod;

public enum WidgetType { Button, TextBox, Panel, Slider }

public sealed record WidgetConfig(WidgetType Type, string Id, Rectangle Bounds);
