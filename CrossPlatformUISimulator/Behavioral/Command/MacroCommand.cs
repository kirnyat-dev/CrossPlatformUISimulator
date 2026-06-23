using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrossPlatformUISimulator.Behavioral.Command;

public sealed class MacroCommand : IUICommand
{
    private readonly List<IUICommand> _commands = new();

    public MacroCommand(IEnumerable<IUICommand> commands)
    {
        _commands.AddRange(commands ?? throw new ArgumentNullException(nameof(commands)));
    }

    public string Description => $"Macro with {_commands.Count} commands";

    public void Execute()
    {
        Console.WriteLine("[MacroCommand] Executing all commands...");
        foreach (var cmd in _commands)
            cmd.Execute();
    }

    public void Undo()
    {
        Console.WriteLine("[MacroCommand] Undoing all commands in reverse order...");
        for (int i = _commands.Count - 1; i >= 0; i--)
            _commands[i].Undo();
    }
}
