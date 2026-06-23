using CrossPlatformUISimulator.Common.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrossPlatformUISimulator.Behavioral.Observer;

public sealed class SafeObserverSubject
{
    private readonly List<IUIStateObserver> _observers = new();
    private readonly ReaderWriterLockSlim _lock = new();

    public void Attach(IUIStateObserver observer)
    {
        if (observer == null) throw new ArgumentNullException(nameof(observer));

        _lock.EnterWriteLock();
        try
        {
            if (!_observers.Contains(observer))
                _observers.Add(observer);
        }
        finally
        {
            _lock.ExitWriteLock();
        }
        Console.WriteLine("[Observer] Attached observer.");
    }

    public void Detach(IUIStateObserver observer)
    {
        if (observer == null) throw new ArgumentNullException(nameof(observer));

        _lock.EnterWriteLock();
        try
        {
            _observers.Remove(observer);
        }
        finally
        {
            _lock.ExitWriteLock();
        }
        Console.WriteLine("[Observer] Detached observer.");
    }

    public void Notify(IUIComponent component, UIStateChangeData data)
    {
        IUIStateObserver[] snapshot;

        _lock.EnterReadLock();
        try
        {
            snapshot = _observers.ToArray();
        }
        finally
        {
            _lock.ExitReadLock();
        }

        foreach (var observer in snapshot)
        {
            try
            {
                observer.OnStateChange(component, data);
            }
            catch (Exception ex)
            {
                observer.OnError(component, ex);
            }
        }
    }
}
