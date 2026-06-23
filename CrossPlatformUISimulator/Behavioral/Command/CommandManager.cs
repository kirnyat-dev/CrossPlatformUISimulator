using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CrossPlatformUISimulator.Creational.Singleton;

namespace CrossPlatformUISimulator.Behavioral.Command;

public sealed class CommandManager
{
    private readonly Stack<IUICommand> _history = new();
    private readonly Stack<IUICommand> _redo = new();
    private readonly int _maxHistorySize;
    private readonly IApplicationTelemetry _telemetry;

    public CommandManager(IApplicationTelemetry telemetry, int maxHistorySize = 100)
    {
        _telemetry = telemetry ?? throw new ArgumentNullException(nameof(telemetry));
        _maxHistorySize = maxHistorySize;
    }

    public void Execute(IUICommand command)
    {
        if (command == null) throw new ArgumentNullException(nameof(command));

        command.Execute();
        _history.Push(command);
        _redo.Clear();

        // Ограничение истории
        while (_history.Count > _maxHistorySize)
            _history.Pop();

        _telemetry.LogOperation("Command", command.Description, TimeSpan.Zero);
        Console.WriteLine($"[CommandManager] Executed: {command.Description}");
    }

    public void Undo()
    {
        if (_history.Count == 0)
        {
            Console.WriteLine("[CommandManager] No commands to undo.");
            return;
        }

        var command = _history.Pop();
        command.Undo();
        _redo.Push(command);
        Console.WriteLine($"[CommandManager] Undone: {command.Description}");
    }

    public void Redo()
    {
        if (_redo.Count == 0)
        {
            Console.WriteLine("[CommandManager] No commands to redo.");
            return;
        }

        var command = _redo.Pop();
        command.Execute();
        _history.Push(command);
        Console.WriteLine($"[CommandManager] Redone: {command.Description}");
    }

    public void ClearHistory()
    {
        _history.Clear();
        _redo.Clear();
        Console.WriteLine("[CommandManager] History cleared.");
    }

    public IReadOnlyCollection<IUICommand> GetHistory() => _history;
}
