using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections;
using CrossPlatformUISimulator.Common.Interfaces;

namespace CrossPlatformUISimulator.Behavioral.Iterator;

public sealed class FilteredIterator : IUIComponentIterator
{
    private readonly IUIComponentIterator _inner;
    private readonly Func<IUIComponent, bool> _predicate;
    private IUIComponent? _next;
    private bool _disposed;

    public FilteredIterator(IUIComponentIterator inner, Func<IUIComponent, bool> predicate)
    {
        _inner = inner ?? throw new ArgumentNullException(nameof(inner));
        _predicate = predicate ?? throw new ArgumentNullException(nameof(predicate));
    }

    public bool MoveNext()
    {
        if (_disposed) throw new ObjectDisposedException(nameof(FilteredIterator));

        while (_inner.MoveNext())
        {
            if (_predicate(_inner.Current))
            {
                _next = _inner.Current;
                return true;
            }
        }

        _next = null;
        return false;
    }

    public IUIComponent Current => _next ?? throw new InvalidOperationException("No current element.");

    object IEnumerator.Current => Current;

    public void Reset() => _inner.Reset();

    public void Dispose()
    {
        if (!_disposed)
        {
            _inner.Dispose();
            _disposed = true;
        }
    }
}