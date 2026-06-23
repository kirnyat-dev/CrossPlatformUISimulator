using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CrossPlatformUISimulator.Common.Interfaces;
using CrossPlatformUISimulator.Common.Models;
using CrossPlatformUISimulator.Creational.FactoryMethod;

namespace CrossPlatformUISimulator.Creational.Builder;

public sealed class Director
{
    public IContainerComponent BuildDialog(IContainerBuilder builder, string title, Size size)
    {
        return builder
            .SetTitle(title)
            .SetSize(size)
            .Build();
    }

    public IContainerComponent BuildDialogWithButtons(IContainerBuilder builder, string title, Size size, int buttonCount)
    {
        builder.SetTitle(title).SetSize(size);

        for (int i = 0; i < buttonCount; i++)
        {
            var buttonId = $"btn_{i}";
            var button = new StandardWidgetFactory().CreateWidget(
                new WidgetConfig(WidgetType.Button, buttonId, new Rectangle(10, 10 + i * 40, 100, 30)));
            builder.AddChild(button);
        }

        return builder.Build();
    }
}