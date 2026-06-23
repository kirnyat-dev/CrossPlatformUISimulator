using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;
using CrossPlatformUISimulator.Common.Interfaces;
using CrossPlatformUISimulator.Common.Models;

namespace CrossPlatformUISimulator.Behavioral.Strategy;

public interface ILayoutStrategy
{
    IReadOnlyDictionary<IUIComponent, Rectangle> CalculateBounds(
        IContainerComponent container,
        LayoutContext context);
}