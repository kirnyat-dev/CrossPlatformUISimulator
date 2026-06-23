using CrossPlatformUISimulator.Common.Interfaces;

namespace CrossPlatformUISimulator.Creational.AbstractFactory;

public sealed partial class FluentThemeFactory
{
    private sealed class FluentDialogRenderer : IDialogRenderer
    {
        public void RenderDialog(IContainerComponent dialog)
        {
            Console.WriteLine($"[Fluent] Rendering dialog {dialog.Id}");
            foreach (var child in dialog.Children)
                child.Render(new DummyRenderingContext());
        }
    }
}