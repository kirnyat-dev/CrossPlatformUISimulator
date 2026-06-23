using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CrossPlatformUISimulator.Common.Interfaces;
using CrossPlatformUISimulator.Structural.Composite;
namespace CrossPlatformUISimulator.Behavioral.Visitor;

public sealed class MetricsCollectorVisitor : IUIComponentVisitor
{
    private int _nodeCount;
    private double _renderTimeMs;
    private readonly Dictionary<string, int> _styleUsage = new();

    public void Visit(IUIComponent component)
    {
        if (component is ContainerComponent container)
        {
            _nodeCount++;
            _renderTimeMs += 0.5;
            foreach (var child in container.Children)
                Visit(child);
        }
        else
        {
            _nodeCount++;
            _renderTimeMs += 0.2;
        }
    }

    public MetricsReport GetReport()
    {
        return new MetricsReport(_nodeCount, _renderTimeMs, _styleUsage);
    }

    public void Reset()
    {
        _nodeCount = 0;
        _renderTimeMs = 0;
        _styleUsage.Clear();
    }
}

public sealed record MetricsReport(int NodeCount, double RenderTimeMs, IReadOnlyDictionary<string, int> StyleUsage);