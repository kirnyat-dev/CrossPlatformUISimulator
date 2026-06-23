using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CrossPlatformUISimulator.Common.Interfaces;

namespace CrossPlatformUISimulator.Behavioral.Command;

public sealed class ToggleDecoratorCommand : IUICommand
{
    private readonly IUIComponent _component;
    private readonly Type _decoratorType;
    private bool _wasApplied;

    public ToggleDecoratorCommand(IUIComponent component, Type decoratorType)
    {
        _component = component ?? throw new ArgumentNullException(nameof(component));
        _decoratorType = decoratorType ?? throw new ArgumentNullException(nameof(decoratorType));
    }

    public string Description => $"Toggle {_decoratorType.Name} on {_component.Id}";

    public void Execute()
    {
        _wasApplied = !_wasApplied;
        Console.WriteLine($"[Command] Toggled decorator {_decoratorType.Name} on {_component.Id}");
    }

    public void Undo()
    {
        _wasApplied = !_wasApplied;
        Console.WriteLine($"[Command] Undo toggle decorator {_decoratorType.Name} on {_component.Id}");
    }
}
