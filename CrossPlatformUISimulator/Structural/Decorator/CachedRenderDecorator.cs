using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Concurrent;
using CrossPlatformUISimulator.Common.Interfaces;
using CrossPlatformUISimulator.Common.Models;

namespace CrossPlatformUISimulator.Structural.Decorator;

public sealed class CachedRenderDecorator : UIComponentDecorator
{
    private readonly ConcurrentDictionary<string, object> _cache = new();
    private Rectangle _lastBounds;

    public CachedRenderDecorator(IUIComponent component) : base(component)
    {
        _lastBounds = component.BoundingBox;
    }

    public override void Render(IRenderingContext ctx)
    {
        var key = $"{Id}_{BoundingBox.X}_{BoundingBox.Y}_{BoundingBox.Width}_{BoundingBox.Height}";
        if (_cache.TryGetValue(key, out var cached))
        {
            Console.WriteLine($"[CachedRenderDecorator] Cache HIT for {Id}");
            return;
        }

        Console.WriteLine($"[CachedRenderDecorator] Cache MISS for {Id}, rendering...");
        base.Render(ctx);
        _cache[key] = new object(); // заглушка
        _lastBounds = BoundingBox;
    }

    public override void SetPosition(Point position)
    {
        base.SetPosition(position);
        // Инвалидация кэша при изменении позиции
        _cache.Clear();
        Console.WriteLine($"[CachedRenderDecorator] Cache invalidated for {Id} due to position change");
    }
}
