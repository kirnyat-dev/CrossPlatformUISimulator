using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CrossPlatformUISimulator.Common.Interfaces;

namespace CrossPlatformUISimulator.Behavioral.State;

public sealed class NormalState : IComponentState
{
    public string StateName => "Normal";

    public void Enter(IUIComponent context)
    {
        Console.WriteLine($"[State] Normal: Enter {context.Id}");
    }

    public void Exit(IUIComponent context)
    {
        Console.WriteLine($"[State] Normal: Exit {context.Id}");
    }

    public void HandleClick(IUIComponent context)
    {
        Console.WriteLine($"[State] Normal: Click on {context.Id} - executing action");
    }

    public void HandleRender(IUIComponent context, IRenderingContext ctx)
    {
        context.Render(ctx);
    }
}
