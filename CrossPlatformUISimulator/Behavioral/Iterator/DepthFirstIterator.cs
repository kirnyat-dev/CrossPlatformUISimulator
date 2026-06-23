using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections;
using CrossPlatformUISimulator.Common.Interfaces;
using CrossPlatformUISimulator.Structural.Composite;

namespace CrossPlatformUISimulator.Behavioral.Iterator;

public sealed class DepthFirstIterator : IUIComponentIterator
{
    private readonly Stack<IEnumerator<IUIComponent>> _stack = new();
    private IUIComponent? _current;
    private bool _disposed;

    public DepthFirstIterator(IContainerComponent root)
    {
        if (root == null) throw new ArgumentNullException(nameof(root));
        _stack.Push(new List<IUIComponent> { root }.GetEnumerator());
    }

    public bool MoveNext()
    {
        if (_disposed) throw new ObjectDisposedException(nameof(DepthFirstIterator));

        while (_stack.Count > 0)
        {
            var enumerator = _stack.Peek();
            if (enumerator.MoveNext())
            {
                _current = enumerator.Current;
                if (_current is ContainerComponent container && container.Children.Count > 0)
                {
                    _stack.Push(container.Children.GetEnumerator());
                }
                return true;
            }
            else
            {
                _stack.Pop();
                enumerator.Dispose();
            }
        }

        _current = null;
        return false;
    }

    public IUIComponent Current => _current ?? throw new InvalidOperationException("Iterator not positioned on a valid element.");

    object IEnumerator.Current => Current;

    public void Reset()
    {
        throw new NotSupportedException("Reset is not supported.");
    }

    public void Dispose()
    {
        if (!_disposed)
        {
            foreach (var enumerator in _stack)
                enumerator.Dispose();
            _stack.Clear();
            _disposed = true;
        }
    }
}
