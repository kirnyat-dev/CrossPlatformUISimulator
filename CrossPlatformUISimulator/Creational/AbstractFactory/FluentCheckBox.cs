using CrossPlatformUISimulator.Common.Interfaces;
using CrossPlatformUISimulator.Common.Models;

namespace CrossPlatformUISimulator.Creational.AbstractFactory;

public sealed partial class FluentThemeFactory
{
    private sealed class FluentCheckBox : ICheckBox
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public Rectangle BoundingBox { get; set; } = new Rectangle(0, 0, 20, 20);
        public string WidgetType => "FluentCheckBox";

        public void Render(IRenderingContext ctx)
        {
            Console.WriteLine($"[Fluent] Rendering checkbox {Id}");
        }

        public void SetPosition(Point position)
        {
            BoundingBox = new Rectangle(position.X, position.Y, BoundingBox.Width, BoundingBox.Height);
        }

        public T? FindById<T>(string id) where T : class, IUIComponent
        {
            return this is T t && Id == id ? t : null;
        }
    }
}