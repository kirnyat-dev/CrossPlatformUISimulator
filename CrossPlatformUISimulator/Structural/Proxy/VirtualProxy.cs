using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CrossPlatformUISimulator.Common.Interfaces;
using CrossPlatformUISimulator.Common.Models;
using CrossPlatformUISimulator.Behavioral.Memento;

namespace CrossPlatformUISimulator.Structural.Proxy;

public sealed class VirtualProxy : ILazyComponentProxy, IOriginator
{
    private readonly Func<IUIComponent>? _factory;
    private IUIComponent? _realSubject;
    private bool _isMaterialized;

    public VirtualProxy(Func<IUIComponent> factory)
    {
        _factory = factory ?? throw new ArgumentNullException(nameof(factory));
    }

    public VirtualProxy(IUIComponent realSubject)
    {
        _realSubject = realSubject ?? throw new ArgumentNullException(nameof(realSubject));
        _isMaterialized = true;
    }

    public bool IsMaterialized => _isMaterialized;

    public string Id => _isMaterialized ? _realSubject!.Id : "proxy_" + GetHashCode();

    public Rectangle BoundingBox => _isMaterialized ? _realSubject!.BoundingBox : new Rectangle(0, 0, 0, 0);

    public void Render(IRenderingContext ctx)
    {
        Materialize();
        _realSubject!.Render(ctx);
    }

    public void SetPosition(Point position)
    {
        Materialize();
        _realSubject!.SetPosition(position);
    }

    public T? FindById<T>(string id) where T : class, IUIComponent
    {
        Materialize();
        return _realSubject!.FindById<T>(id);
    }

    public void Materialize()
    {
        if (!_isMaterialized)
        {
            if (_factory == null)
                throw new InvalidOperationException("Cannot materialize without factory.");
            _realSubject = _factory();
            _isMaterialized = true;
            Console.WriteLine($"[VirtualProxy] Materialized component {_realSubject.Id}");
        }
    }

    public IUIComponent GetRealSubject()
    {
        Materialize();
        return _realSubject!;
    }

    public IMemento CreateMemento()
    {
        return new ProxyMemento(Id, BoundingBox);
    }

    public void Restore(IMemento memento)
    {
        if (memento is ProxyMemento pm)
        {
            SetPosition(new Point(pm.Bounds.X, pm.Bounds.Y));
            Console.WriteLine($"[VirtualProxy] Restored from memento: {pm.Id}");
        }
        else
        {
            throw new MementoIncompatibleException("Invalid memento type.");
        }
    }

    private sealed class ProxyMemento : IMemento
    {
        public string Id { get; }
        public Rectangle Bounds { get; }
        public ProxyMemento(string id, Rectangle bounds)
        {
            Id = id;
            Bounds = bounds;
        }
    }
}