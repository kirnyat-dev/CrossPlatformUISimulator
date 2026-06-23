using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Concurrent;
using CrossPlatformUISimulator.Common.Models;

namespace CrossPlatformUISimulator.Behavioral.ChainOfResponsibility;

public sealed class ThrottlingHandler : IUIEventHandler
{
    private IUIEventHandler? _next;
    private readonly ConcurrentDictionary<string, DateTime> _lastEventTime = new();
    private readonly TimeSpan _minInterval;

    public ThrottlingHandler(TimeSpan? minInterval = null)
    {
        _minInterval = minInterval ?? TimeSpan.FromMilliseconds(100);
    }

    public IUIEventHandler SetNext(IUIEventHandler next)
    {
        _next = next;
        return next;
    }

    public bool Handle(UIEvent @event)
    {
        var now = DateTime.UtcNow;
        var key = @event.TargetComponentId;

        if (_lastEventTime.TryGetValue(key, out var last) && (now - last) < _minInterval)
        {
            Console.WriteLine($"[ThrottlingHandler] Event for {key} throttled (too frequent).");
            return false;
        }

        _lastEventTime[key] = now;
        Console.WriteLine("[ThrottlingHandler] Event passed throttling.");
        return _next?.Handle(@event) ?? true;
    }
}
