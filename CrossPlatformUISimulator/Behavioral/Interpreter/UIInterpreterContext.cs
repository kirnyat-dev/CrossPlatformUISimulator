using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CrossPlatformUISimulator.Behavioral.Command;
using CrossPlatformUISimulator.Behavioral.Iterator;
using CrossPlatformUISimulator.Common.Interfaces;
using CrossPlatformUISimulator.Creational.Singleton;
using CrossPlatformUISimulator.Structural.Composite;
using CrossPlatformUISimulator.Structural.Facade;
using CrossPlatformUISimulator.Structural.Proxy;
using CrossPlatformUISimulator.Common.Models;
using CrossPlatformUISimulator.Structural.Flyweight;

namespace CrossPlatformUISimulator.Behavioral.Interpreter;

public sealed class UIInterpreterContext
{
    private readonly IUISystemFacade _facade;
    private readonly CommandManager _commandManager;
    private readonly IApplicationTelemetry _telemetry;

    private TypeSelectorExpression? _currentSelector;
    private PredicateExpression? _currentPredicate;
    private ActionExpression? _currentAction;
    private readonly List<IUIComponent> _selectedComponents = new();

    public UIInterpreterContext(IUISystemFacade facade, CommandManager commandManager, IApplicationTelemetry telemetry)
    {
        _facade = facade ?? throw new ArgumentNullException(nameof(facade));
        _commandManager = commandManager ?? throw new ArgumentNullException(nameof(commandManager));
        _telemetry = telemetry ?? throw new ArgumentNullException(nameof(telemetry));
    }

    public void SetCurrentSelector(TypeSelectorExpression selector) => _currentSelector = selector;
    public void SetCurrentPredicate(PredicateExpression predicate) => _currentPredicate = predicate;
    public void SetCurrentAction(ActionExpression action) => _currentAction = action;

    public void SelectComponents()
    {
        _selectedComponents.Clear();

        Console.WriteLine("[Interpreter] Selecting components... (mock)");
        var dummy = new ContainerComponent("dummy", new Common.Models.Rectangle(0, 0, 100, 100));
        _selectedComponents.Add(dummy);
    }

    public void ExecuteAction()
    {
        if (_currentAction == null)
        {
            Console.WriteLine("[Interpreter] No action to execute.");
            return;
        }

        foreach (var component in _selectedComponents)
        {
            IUICommand? command = null;

            if (_currentAction.ActionName == "ApplyTheme")
            {
                command = new ApplyThemeCommand(component, new StyleKey("Inter", 14,
                    new ColorPalette(new Color(0, 0, 0), new Color(255, 255, 255), new Color(240, 240, 240))));
            }
            else if (_currentAction.ActionName == "SetPosition" && _currentAction.Parameters.Length >= 2)
            {
                int x = int.Parse(_currentAction.Parameters[0]);
                int y = int.Parse(_currentAction.Parameters[1]);
                command = new MoveComponentCommand(component, new Point(x, y));
            }
            else if (_currentAction.ActionName == "Lock")
            {
                command = new ToggleDecoratorCommand(component, typeof(ProtectionProxy));
            }
            else
            {
                Console.WriteLine($"[Interpreter] Unknown action: {_currentAction.ActionName}");
            }

            if (command != null)
            {
                _commandManager.Execute(command);
                Console.WriteLine($"[Interpreter] Executed {_currentAction.ActionName} on {component.Id}");
            }
        }
    }
}
