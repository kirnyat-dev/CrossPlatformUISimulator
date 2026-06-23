using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CrossPlatformUISimulator.Common.Interfaces;
using CrossPlatformUISimulator.Common.Models;

namespace CrossPlatformUISimulator.Behavioral.Command;

public sealed class MoveComponentCommand : IUICommand
{
    private readonly IUIComponent _component;
    private readonly Point _newPosition;
    private Point _oldPosition;

    public MoveComponentCommand(IUIComponent component, Point newPosition)
    {
        _component = component ?? throw new ArgumentNullException(nameof(component));
        _newPosition = newPosition;
    }

    public string Description => $"Move {_component.Id} to ({_newPosition.X}, {_newPosition.Y})";

    public void Execute()
    {
        _oldPosition = new Point(_component.BoundingBox.X, _component.BoundingBox.Y);
        _component.SetPosition(_newPosition);
        Console.WriteLine($"[Command] Moved {_component.Id} to ({_newPosition.X}, {_newPosition.Y})");
    }

    public void Undo()
    {
        _component.SetPosition(_oldPosition);
        Console.WriteLine($"[Command] Undo move: {_component.Id} back to ({_oldPosition.X}, {_oldPosition.Y})");
    }
}
