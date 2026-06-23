using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CrossPlatformUISimulator.Common.Models;

namespace CrossPlatformUISimulator.Common.Interfaces;

public interface IUIComponent
{
    string Id { get; }
    Rectangle BoundingBox { get; }
    void Render(IRenderingContext ctx);
    void SetPosition(Point position);
    T? FindById<T>(string id) where T : class, IUIComponent;
}
