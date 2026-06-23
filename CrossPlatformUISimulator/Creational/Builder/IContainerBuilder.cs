using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CrossPlatformUISimulator.Common.Interfaces;
using CrossPlatformUISimulator.Common.Models;
using CrossPlatformUISimulator.Structural.Decorator;

namespace CrossPlatformUISimulator.Creational.Builder;

public interface IContainerBuilder
{
    IContainerBuilder SetTitle(string title);
    IContainerBuilder SetSize(Size size);
    IContainerBuilder AddChild(IUIComponent child);
    IContainerBuilder ApplyDecorator(UIComponentDecorator decorator);
    IContainerComponent Build();
}
