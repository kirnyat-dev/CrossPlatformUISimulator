using CrossPlatformUISimulator.Common.Interfaces;

namespace CrossPlatformUISimulator.Behavioral.Mediator;

public sealed partial class EventDrivenMediator
{
    // Заглушка компонента для демонстрации
    private sealed class MediatorComponent : IUIComponent
    {
        public string Id { get; }
        public Common.Models.Rectangle BoundingBox => new Common.Models.Rectangle(0, 0, 0, 0);

        public MediatorComponent(Guid id) => Id = id.ToString();

        public void Render(IRenderingContext ctx) { }
        public void SetPosition(Common.Models.Point position) { }
        public T? FindById<T>(string id) where T : class, IUIComponent => null;
    }
}
