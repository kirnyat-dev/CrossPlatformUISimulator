using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrossPlatformUISimulator.Behavioral.Memento;

public sealed class UIMementoManager
{
    private readonly List<(string Label, IMemento Snapshot, DateTime CreatedAt)> _history = new();
    private readonly int _maxCheckpoints;

    public UIMementoManager(int maxCheckpoints = 20)
    {
        _maxCheckpoints = maxCheckpoints;
    }

    public void SaveCheckpoint(string label, IMemento memento)
    {
        if (string.IsNullOrWhiteSpace(label)) throw new ArgumentException("Label cannot be empty.", nameof(label));
        if (memento == null) throw new ArgumentNullException(nameof(memento));

        _history.Add((label, memento, DateTime.UtcNow));

        while (_history.Count > _maxCheckpoints)
            _history.RemoveAt(0);

        Console.WriteLine($"[Memento] Saved checkpoint '{label}' ({_history.Count} total)");
    }

    public bool TryRestore(string label, out IMemento? memento)
    {
        for (int i = _history.Count - 1; i >= 0; i--)
        {
            if (_history[i].Label == label)
            {
                memento = _history[i].Snapshot;
                Console.WriteLine($"[Memento] Restored checkpoint '{label}'");
                return true;
            }
        }

        memento = null;
        Console.WriteLine($"[Memento] Checkpoint '{label}' not found.");
        return false;
    }

    public void ClearHistory()
    {
        _history.Clear();
        Console.WriteLine("[Memento] History cleared.");
    }
}
