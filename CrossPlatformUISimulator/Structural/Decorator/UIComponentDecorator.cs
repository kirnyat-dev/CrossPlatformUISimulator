using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CrossPlatformUISimulator.Common.Interfaces;
using CrossPlatformUISimulator.Common.Models;

namespace CrossPlatformUISimulator.Structural.Decorator;

public abstract class UIComponentDecorator : IUIComponent, IContainerComponent
{
    protected readonly IUIComponent _component;

    protected UIComponentDecorator(IUIComponent component)
    {
        _component = component ?? throw new ArgumentNullException(nameof(component));
    }

    public virtual string Id => _component.Id;
    public virtual Rectangle BoundingBox => _component.BoundingBox;

    public virtual void Render(IRenderingContext ctx) => _component.Render(ctx);
    public virtual void SetPosition(Point position) => _component.SetPosition(position);
    public virtual T? FindById<T>(string id) where T : class, IUIComponent => _component.FindById<T>(id);

    // Реализация IContainerComponent (прокси)
    public virtual void AddChild(IUIComponent child)
    {
        if (_component is IContainerComponent container)
            container.AddChild(child);
        else
            throw new NotSupportedException("Cannot add child to a leaf component.");
    }

    public virtual void RemoveChild(IUIComponent child)
    {
        if (_component is IContainerComponent container)
            container.RemoveChild(child);
        else
            throw new NotSupportedException("Cannot remove child from a leaf component.");
    }

    public virtual IReadOnlyList<IUIComponent> Children =>
        _component is IContainerComponent container ? container.Children : Array.Empty<IUIComponent>();
}