using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CrossPlatformUISimulator.Common.Interfaces;
using CrossPlatformUISimulator.Common.Models;

namespace CrossPlatformUISimulator.Structural.Proxy;

public sealed class ProtectionProxy : ILazyComponentProxy
{
    private readonly IUIComponent _realSubject;
    private bool _locked;

    public ProtectionProxy(IUIComponent realSubject)
    {
        _realSubject = realSubject ?? throw new ArgumentNullException(nameof(realSubject));
        _locked = false;
    }

    public bool IsMaterialized => true;

    public string Id => _realSubject.Id;
    public Rectangle BoundingBox => _realSubject.BoundingBox;

    public void Render(IRenderingContext ctx)
    {
        _realSubject.Render(ctx);
    }

    public void SetPosition(Point position)
    {
        if (_locked)
            throw new InvalidOperationException($"Component {Id} is locked and cannot be moved.");
        _realSubject.SetPosition(position);
    }

    public T? FindById<T>(string id) where T : class, IUIComponent
    {
        return _realSubject.FindById<T>(id);
    }

    public void Materialize() { /* already materialized */ }

    public IUIComponent GetRealSubject() => _realSubject;

    public void LockComponent()
    {
        _locked = true;
        Console.WriteLine($"[ProtectionProxy] Component {Id} locked.");
    }

    public void UnlockComponent()
    {
        _locked = false;
        Console.WriteLine($"[ProtectionProxy] Component {Id} unlocked.");
    }
}