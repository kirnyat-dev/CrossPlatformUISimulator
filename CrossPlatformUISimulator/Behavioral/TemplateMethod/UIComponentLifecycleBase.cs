using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace CrossPlatformUISimulator.Behavioral.TemplateMethod;

public abstract class UIComponentLifecycleBase
{
    public void ExecuteLifecycle(UIContext ctx)
    {
        Console.WriteLine("[Lifecycle] Starting...");
        Initialize(ctx);
        LoadResources(ctx);
        ApplyTheme(ctx);

        if (!Validate(ctx))
        {
            OnValidationFailed(ctx);
            return;
        }

        PreRender(ctx);
        Render(ctx);
        PostRender(ctx);
        Cleanup(ctx);

        Console.WriteLine("[Lifecycle] Completed.");
    }

    protected abstract void Initialize(UIContext ctx);
    protected virtual void LoadResources(UIContext ctx) => Console.WriteLine("[Lifecycle] Loading resources (default)");
    protected virtual void ApplyTheme(UIContext ctx) => Console.WriteLine("[Lifecycle] Applying theme (default)");
    protected abstract bool Validate(UIContext ctx);
    protected virtual void OnValidationFailed(UIContext ctx) => Console.WriteLine("[Lifecycle] Validation failed.");
    protected virtual void PreRender(UIContext ctx) => Console.WriteLine("[Lifecycle] Pre-render hook");
    protected abstract void Render(UIContext ctx);
    protected virtual void PostRender(UIContext ctx) => Console.WriteLine("[Lifecycle] Post-render hook");
    protected virtual void Cleanup(UIContext ctx) => Console.WriteLine("[Lifecycle] Cleanup (default)");
}