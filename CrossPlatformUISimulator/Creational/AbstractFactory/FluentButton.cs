using CrossPlatformUISimulator.Common.Interfaces;
using CrossPlatformUISimulator.Common.Models;

namespace CrossPlatformUISimulator.Creational.AbstractFactory;

public sealed partial class FluentThemeFactory
{
    // Внутренние реализации
    private sealed class FluentButton : IButton
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public Rectangle BoundingBox { get; set; } = new Rectangle(0, 0, 100, 30);
        public string WidgetType => "FluentButton";

        public void Render(IRenderingContext ctx)
        {
            Console.WriteLine($"[Fluent] Rendering button {Id}");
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