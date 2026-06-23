using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CrossPlatformUISimulator.Common.Interfaces;

namespace CrossPlatformUISimulator.Creational.FactoryMethod;

public sealed partial class StandardWidgetFactory : IWidgetFactory
{
    public IWidget CreateWidget(WidgetConfig config)
    {
        return config.Type switch
        {
            WidgetType.Button => new ButtonWidget(config.Id, config.Bounds),
            WidgetType.TextBox => new TextBoxWidget(config.Id, config.Bounds),
            WidgetType.Panel => new PanelWidget(config.Id, config.Bounds),
            WidgetType.Slider => new SliderWidget(config.Id, config.Bounds),
            _ => throw new NotSupportedException($"Widget type {config.Type} not supported.")
        };
    }
}