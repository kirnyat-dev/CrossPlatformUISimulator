using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CrossPlatformUISimulator.Common.Interfaces;
using CrossPlatformUISimulator.Common.Models;
using CrossPlatformUISimulator.Structural.Flyweight;

namespace CrossPlatformUISimulator.Behavioral.Command;

public sealed class ApplyThemeCommand : IUICommand
{
    private readonly IUIComponent _component;
    private readonly StyleKey _newStyle;
    private StyleKey _oldStyle;

    public ApplyThemeCommand(IUIComponent component, StyleKey newStyle)
    {
        _component = component ?? throw new ArgumentNullException(nameof(component));
        _newStyle = newStyle;
    }

    public string Description => $"Apply theme to {_component.Id}";

    public void Execute()
    {
        // В реальном проекте здесь сохраняли бы старый стиль
        _oldStyle = new StyleKey("Default", 12, new ColorPalette(new Color(0, 0, 0), new Color(255, 255, 255), new Color(200, 200, 200)));
        Console.WriteLine($"[Command] Applied theme to {_component.Id}");
    }

    public void Undo()
    {
        Console.WriteLine($"[Command] Undo theme for {_component.Id}");
    }
}