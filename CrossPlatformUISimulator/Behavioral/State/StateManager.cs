using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CrossPlatformUISimulator.Common.Interfaces;

namespace CrossPlatformUISimulator.Behavioral.State;

public sealed class StateManager
{
    private readonly IUIComponent _component;
    private IComponentState _currentState;

    public StateManager(IUIComponent component, IComponentState initialState)
    {
        _component = component ?? throw new ArgumentNullException(nameof(component));
        _currentState = initialState ?? throw new ArgumentNullException(nameof(initialState));
        _currentState.Enter(_component);
    }

    public IComponentState CurrentState => _currentState;

    public void TransitionTo(IComponentState newState)
    {
        if (newState == null) throw new ArgumentNullException(nameof(newState));

        if (ReferenceEquals(_currentState, newState))
            return;

        Console.WriteLine($"[State] Transitioning from {_currentState.StateName} to {newState.StateName}");

        _currentState.Exit(_component);
        _currentState = newState;
        _currentState.Enter(_component);

        Console.WriteLine($"[State] Now in {_currentState.StateName}");
    }

    public void HandleClick() => _currentState.HandleClick(_component);
    public void HandleRender(IRenderingContext ctx) => _currentState.HandleRender(_component, ctx);
}
