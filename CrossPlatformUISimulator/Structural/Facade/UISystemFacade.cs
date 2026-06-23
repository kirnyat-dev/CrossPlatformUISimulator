using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;
using System.Collections.Generic;
using CrossPlatformUISimulator.Common.Interfaces;
using CrossPlatformUISimulator.Common.Models;
using CrossPlatformUISimulator.Creational.AbstractFactory;
using CrossPlatformUISimulator.Creational.Builder;
using CrossPlatformUISimulator.Creational.FactoryMethod;
using CrossPlatformUISimulator.Creational.Singleton;
using CrossPlatformUISimulator.Structural.Adapter;
using CrossPlatformUISimulator.Structural.Bridge;
using CrossPlatformUISimulator.Structural.Composite;
using CrossPlatformUISimulator.Structural.Decorator;
using CrossPlatformUISimulator.Structural.Flyweight;

namespace CrossPlatformUISimulator.Structural.Facade;

public sealed class UISystemFacade : IUISystemFacade
{
    private readonly IThemeFactory _themeFactory;
    private readonly IWidgetFactory _widgetFactory;
    private readonly FlyweightFactory _flyweightFactory;
    private readonly IApplicationTelemetry _telemetry;
    private IContainerComponent? _rootTree;
    private IRenderingStrategy? _currentStrategy;

    public UISystemFacade(
        IThemeFactory themeFactory,
        IWidgetFactory widgetFactory,
        FlyweightFactory flyweightFactory,
        IApplicationTelemetry telemetry)
    {
        _themeFactory = themeFactory ?? throw new ArgumentNullException(nameof(themeFactory));
        _widgetFactory = widgetFactory ?? throw new ArgumentNullException(nameof(widgetFactory));
        _flyweightFactory = flyweightFactory ?? throw new ArgumentNullException(nameof(flyweightFactory));
        _telemetry = telemetry ?? throw new ArgumentNullException(nameof(telemetry));
    }

    public IContainerComponent CreateDialog(DialogPreset preset, ThemeType theme)
    {
        var sw = System.Diagnostics.Stopwatch.StartNew();

        var builder = new DialogBuilder();
        var director = new Director();

        var size = preset.Size;
        var title = preset.Title;

        var root = director.BuildDialog(builder, title, size);

        var button = _widgetFactory.CreateWidget(new WidgetConfig(WidgetType.Button, "btn_ok", new Rectangle(100, 500, 100, 30)));
        var textBox = _widgetFactory.CreateWidget(new WidgetConfig(WidgetType.TextBox, "txt_input", new Rectangle(100, 100, 200, 30)));
        root.AddChild(button);
        root.AddChild(textBox);

        if (preset.Decorators != null)
        {
            IUIComponent decorated = root;
            foreach (var config in preset.Decorators)
            {
                if (config.Type == "Border")
                    decorated = new BorderDecorator(decorated, new Color(255, 0, 0));
                else if (config.Type == "Log")
                    decorated = new RenderLogDecorator(decorated);
                else if (config.Type == "Cache")
                    decorated = new CachedRenderDecorator(decorated);
            }
            root = (IContainerComponent)decorated;
        }

        ApplyGlobalTheme(theme);
        _rootTree = root;
        sw.Stop();
        _telemetry.LogOperation("Facade", "CreateDialog", sw.Elapsed, $"Title={title}, Theme={theme}");
        return root;
    }

    public void ApplyGlobalTheme(ThemeType theme)
    {
        var sw = System.Diagnostics.Stopwatch.StartNew();
        _currentStrategy = theme switch
        {
            ThemeType.Fluent => new RasterRenderingStrategy(),
            ThemeType.Cupertino => new VectorRenderingStrategy(),
            _ => throw new NotSupportedException($"Theme {theme} not supported.")
        };
        Console.WriteLine($"[Facade] Applied theme {theme}");
        sw.Stop();
        _telemetry.LogOperation("Facade", "ApplyGlobalTheme", sw.Elapsed, $"Theme={theme}");
    }

    public void RenderAllToContext(IRenderingContext ctx)
    {
        if (_rootTree == null)
        {
            Console.WriteLine("[Facade] No tree to render.");
            return;
        }
        var sw = System.Diagnostics.Stopwatch.StartNew();
        _rootTree.Render(ctx);
        sw.Stop();
        _telemetry.LogOperation("Facade", "RenderAllToContext", sw.Elapsed);
    }

    public void LogCurrentMetrics()
    {
        var metrics = _telemetry.GetOperationCounts();
        Console.WriteLine("[Facade] Current metrics:");
        foreach (var kvp in metrics)
            Console.WriteLine($"  {kvp.Key}: {kvp.Value}");
    }
}
