using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CrossPlatformUISimulator.Common.Interfaces;
using CrossPlatformUISimulator.Common.Models;

namespace CrossPlatformUISimulator.Structural.Composite;

public abstract class LeafComponentBase : IUIComponent
{
    public string Id { get; }
    public Rectangle BoundingBox { get; protected set; }

    protected LeafComponentBase(string id, Rectangle bounds)
    {
        Id = id ?? throw new ArgumentNullException(nameof(id));
        BoundingBox = bounds;
    }

    public abstract void Render(IRenderingContext ctx);
    public abstract void SetPosition(Point position);

    public virtual T? FindById<T>(string id) where T : class, IUIComponent
    {
        return this is T t && Id == id ? t : null;
    }
}
