using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CrossPlatformUISimulator.Common.Interfaces;
using CrossPlatformUISimulator.Structural.Composite;

namespace CrossPlatformUISimulator.Behavioral.Visitor;

public sealed class DependencyValidatorVisitor : IUIComponentVisitor
{
    private readonly List<ValidationViolation> _violations = new();
    private readonly HashSet<string> _visitedIds = new();

    public void Visit(IUIComponent component)
    {
        if (component is ContainerComponent container)
        {
            if (!_visitedIds.Add(container.Id))
            {
                _violations.Add(new ValidationViolation($"Duplicate ID: {container.Id}", container.Id));
            }
            foreach (var child in container.Children)
                Visit(child);
        }
        else
        {
            if (!_visitedIds.Add(component.Id))
            {
                _violations.Add(new ValidationViolation($"Duplicate ID: {component.Id}", component.Id));
            }
        }
    }

    public IReadOnlyList<ValidationViolation> GetViolations() => _violations;
}

public sealed record ValidationViolation(string Message, string ComponentId);