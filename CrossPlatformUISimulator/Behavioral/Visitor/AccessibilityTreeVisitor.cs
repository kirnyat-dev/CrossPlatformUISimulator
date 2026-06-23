using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CrossPlatformUISimulator.Common.Interfaces;
using CrossPlatformUISimulator.Structural.Composite;

namespace CrossPlatformUISimulator.Behavioral.Visitor;

public sealed class AccessibilityTreeVisitor : IUIComponentVisitor
{
    private readonly List<AccessibleNode> _nodes = new();

    public void Visit(IUIComponent component)
    {
        if (component is ContainerComponent container)
        {
            _nodes.Add(new AccessibleNode(container.Id, "Container"));
            foreach (var child in container.Children)
                Visit(child);
        }
        else
        {
            _nodes.Add(new AccessibleNode(component.Id, "Leaf"));
        }
    }

    public IReadOnlyList<AccessibleNode> GetTree() => _nodes;
}

public sealed record AccessibleNode(string Id, string Role);