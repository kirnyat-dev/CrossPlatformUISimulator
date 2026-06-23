using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CrossPlatformUISimulator.Common.Interfaces;

namespace CrossPlatformUISimulator.Common.Interfaces;

public interface IWidget : IUIComponent
{
    string WidgetType { get; }
}