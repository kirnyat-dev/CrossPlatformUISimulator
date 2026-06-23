using CrossPlatformUISimulator.Common.Interfaces;
using CrossPlatformUISimulator.Common.Models;

namespace CrossPlatformUISimulator.Creational.FactoryMethod;

public sealed partial class StandardWidgetFactory
{
    // Внутренние классы виджетов
    private sealed class ButtonWidget : IWidget
    {
        public string Id { get; }
        public Rectangle BoundingBox { get; private set; }
        public string WidgetType => "Button";

        public ButtonWidget(string id, Rectangle bounds)
        {
            Id = id;
            BoundingBox = bounds;
        }

        public void Render(IRenderingContext ctx)
        {
            Console.WriteLine($"[Button {Id}] Render at ({BoundingBox.X}, {BoundingBox.Y})");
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