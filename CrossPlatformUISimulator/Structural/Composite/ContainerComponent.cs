using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CrossPlatformUISimulator.Common.Interfaces;
using CrossPlatformUISimulator.Common.Models;

namespace CrossPlatformUISimulator.Structural.Composite;

public sealed class ContainerComponent : IContainerComponent
{
    public string Id { get; }
    public Rectangle BoundingBox { get; private set; }
    private readonly List<IUIComponent> _children = new();

    public ContainerComponent(string id, Rectangle bounds)
    {
        Id = id ?? throw new ArgumentNullException(nameof(id));
        BoundingBox = bounds;
    }

    public void AddChild(IUIComponent child)
    {
        if (child == null) throw new ArgumentNullException(nameof(child));
        if (ReferenceEquals(child, this)) throw new InvalidOperationException("Cannot add self.");

        // Проверка циклов (упрощённо: запрещаем добавлять контейнер, который уже содержит нас)
        if (IsChildRecursive(child, this))
            throw new InvalidOperationException("Cyclic reference detected.");

        _children.Add(child);
    }

    private bool IsChildRecursive(IUIComponent child, IUIComponent target)
    {
        if (child is ContainerComponent container)
        {
            if (container.Children.Contains(target)) return true;
            foreach (var c in container.Children)
                if (IsChildRecursive(c, target)) return true;
        }
        return false;
    }

    public void RemoveChild(IUIComponent child)
    {
        _children.Remove(child);
    }

    public IReadOnlyList<IUIComponent> Children => _children.AsReadOnly();

    public void Render(IRenderingContext ctx)
    {
        Console.WriteLine($"[Container {Id}] Rendering {_children.Count} children");
        foreach (var child in _children)
            child.Render(ctx);
    }

    public void SetPosition(Point position)
    {
        int deltaX = position.X - BoundingBox.X;
        int deltaY = position.Y - BoundingBox.Y;
        BoundingBox = new Rectangle(position.X, position.Y, BoundingBox.Width, BoundingBox.Height);

        foreach (var child in _children)
        {
            var old = child.BoundingBox;
            child.SetPosition(new Point(old.X + deltaX, old.Y + deltaY));
        }
    }

    public T? FindById<T>(string id) where T : class, IUIComponent
    {
        if (this is T t && Id == id) return t;
        foreach (var child in _children)
        {
            var found = child.FindById<T>(id);
            if (found != null) return found;
        }
        return null;
    }
}