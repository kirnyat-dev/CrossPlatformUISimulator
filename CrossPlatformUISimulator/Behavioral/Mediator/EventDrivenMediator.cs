using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Concurrent;
using CrossPlatformUISimulator.Common.Interfaces;
using CrossPlatformUISimulator.Common.Models;

namespace CrossPlatformUISimulator.Behavioral.Mediator;

public sealed partial class EventDrivenMediator : IUIComponentMediator
{
    private readonly ConcurrentDictionary<Guid, List<(Predicate<UIEvent> Filter, Action<IUIComponent, UIEvent> Handler)>> _subscriptions = new();

    public void Subscribe(Guid componentId, Predicate<UIEvent> filter, Action<IUIComponent, UIEvent> handler)
    {
        if (filter == null) throw new ArgumentNullException(nameof(filter));
        if (handler == null) throw new ArgumentNullException(nameof(handler));

        _subscriptions.AddOrUpdate(componentId,
            new List<(Predicate<UIEvent>, Action<IUIComponent, UIEvent>)> { (filter, handler) },
            (_, list) => { list.Add((filter, handler)); return list; });

        Console.WriteLine($"[Mediator] Component {componentId} subscribed.");
    }

    public void Unsubscribe(Guid componentId, Action<IUIComponent, UIEvent> handler)
    {
        if (_subscriptions.TryGetValue(componentId, out var list))
        {
            var toRemove = list.Where(item => item.Handler == handler).ToList();
            foreach (var item in toRemove)
                list.Remove(item);
            Console.WriteLine($"[Mediator] Component {componentId} unsubscribed.");
        }
    }

    public void Notify(UIEvent @event)
    {
        // В реальном проекте здесь был бы поиск компонента по ID
        // Для демонстрации просто рассылаем всем
        foreach (var kvp in _subscriptions)
        {
            foreach (var (filter, handler) in kvp.Value)
            {
                if (filter(@event))
                {
                    // Передаём заглушку компонента
                    handler(new MediatorComponent(kvp.Key), @event);
                }
            }
        }
    }
}
