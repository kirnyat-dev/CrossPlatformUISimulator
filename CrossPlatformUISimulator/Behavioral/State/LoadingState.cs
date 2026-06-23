using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CrossPlatformUISimulator.Common.Interfaces;

namespace CrossPlatformUISimulator.Behavioral.State;

public sealed class LoadingState : IComponentState
{
    public string StateName => "Loading";

    public void Enter(IUIComponent context)
    {
        Console.WriteLine($"[State] Loading: Enter {context.Id}");
    }

    public void Exit(IUIComponent context)
    {
        Console.WriteLine($"[State] Loading: Exit {context.Id}");
    }

    public void HandleClick(IUIComponent context)
    {
        Console.WriteLine($"[State] Loading: Click blocked on {context.Id}");
    }

    public void HandleRender(IUIComponent context, IRenderingContext ctx)
    {
        Console.WriteLine($"[State] Loading: Showing spinner for {context.Id}");
    }
}
