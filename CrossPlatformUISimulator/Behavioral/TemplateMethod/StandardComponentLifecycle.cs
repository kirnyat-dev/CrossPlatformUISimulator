using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrossPlatformUISimulator.Behavioral.TemplateMethod;

public sealed class StandardComponentLifecycle : UIComponentLifecycleBase
{
    protected override void Initialize(UIContext ctx)
    {
        Console.WriteLine("[StandardLifecycle] Initializing component");
    }

    protected override bool Validate(UIContext ctx)
    {
        Console.WriteLine("[StandardLifecycle] Validating... OK");
        return true;
    }

    protected override void Render(UIContext ctx)
    {
        Console.WriteLine("[StandardLifecycle] Rendering component");
    }

    protected override void Cleanup(UIContext ctx)
    {
        Console.WriteLine("[StandardLifecycle] Cleaning up resources");
    }
}
