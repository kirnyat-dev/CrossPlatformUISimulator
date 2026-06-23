using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CrossPlatformUISimulator.Common.Interfaces;
using CrossPlatformUISimulator.Common.Models;
using CrossPlatformUISimulator.Structural.Composite;
using CrossPlatformUISimulator.Structural.Decorator;

namespace CrossPlatformUISimulator.Creational.Builder;

public sealed class DialogBuilder : IContainerBuilder
{
    private string _title = "Dialog";
    private Size _size = new Size(800, 600);
    private readonly List<IUIComponent> _children = new();
    private readonly List<UIComponentDecorator> _decorators = new();

    public IContainerBuilder SetTitle(string title)
    {
        _title = title ?? throw new ArgumentNullException(nameof(title));
        return this;
    }

    public IContainerBuilder SetSize(Size size)
    {
        _size = size;
        return this;
    }

    public IContainerBuilder AddChild(IUIComponent child)
    {
        _children.Add(child ?? throw new ArgumentNullException(nameof(child)));
        return this;
    }

    public IContainerBuilder ApplyDecorator(UIComponentDecorator decorator)
    {
        _decorators.Add(decorator ?? throw new ArgumentNullException(nameof(decorator)));
        return this;
    }

    public IContainerComponent Build()
    {
        var root = new ContainerComponent(Guid.NewGuid().ToString(), new Rectangle(0, 0, _size.Width, _size.Height));

        foreach (var child in _children)
            root.AddChild(child);

        IUIComponent result = root;

        foreach (var decorator in _decorators)
        {
            var type = decorator.GetType();
            var ctor = type.GetConstructor(new[] { typeof(IUIComponent) });
            if (ctor != null)
                result = (IUIComponent)ctor.Invoke(new object[] { result });
        }

        return (IContainerComponent)result;
    }
}