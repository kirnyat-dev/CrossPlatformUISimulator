using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrossPlatformUISimulator.Behavioral.TemplateMethod;

public sealed class ComplexContainerLifecycle : UIComponentLifecycleBase
{
    protected override void Initialize(UIContext ctx)
    {
        Console.WriteLine("[ComplexLifecycle] Initializing container with children");
    }

    protected override void LoadResources(UIContext ctx)
    {
        Console.WriteLine("[ComplexLifecycle] Loading children resources");
    }

    protected override bool Validate(UIContext ctx)
    {
        Console.WriteLine("[ComplexLifecycle] Validating container and children... OK");
        return true;
    }

    protected override void Render(UIContext ctx)
    {
        Console.WriteLine("[ComplexLifecycle] Rendering container with layout strategy");
    }
}
