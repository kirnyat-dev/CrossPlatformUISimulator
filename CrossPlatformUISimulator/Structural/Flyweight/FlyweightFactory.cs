using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Concurrent;

namespace CrossPlatformUISimulator.Structural.Flyweight;

public sealed class FlyweightFactory
{
    private readonly ConcurrentDictionary<StyleKey, Lazy<IUIStyleFlyweight>> _cache = new();

    public IUIStyleFlyweight GetFlyweight(StyleKey key)
    {
        return _cache.GetOrAdd(key, k => new Lazy<IUIStyleFlyweight>(() => new UIStyleFlyweight(k))).Value;
    }

    public int UniqueInstancesCount => _cache.Count;
}