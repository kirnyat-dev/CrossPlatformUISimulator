using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CrossPlatformUISimulator.Common.Interfaces;

namespace CrossPlatformUISimulator.Behavioral.State;

public sealed class ErrorState : IComponentState
{
    private readonly string _errorMessage;

    public ErrorState(string errorMessage)
    {
        _errorMessage = errorMessage ?? "Unknown error";
    }

    public string StateName => "Error";

    public void Enter(IUIComponent context)
    {
        Console.WriteLine($"[State] Error: Enter {context.Id} - {_errorMessage}");
    }

    public void Exit(IUIComponent context)
    {
        Console.WriteLine($"[State] Error: Exit {context.Id}");
    }

    public void HandleClick(IUIComponent context)
    {
        Console.WriteLine($"[State] Error: Click on {context.Id} - showing error dialog: {_errorMessage}");
    }

    public void HandleRender(IUIComponent context, IRenderingContext ctx)
    {
        Console.WriteLine($"[State] Error: Rendering error state for {context.Id}");
    }
}
