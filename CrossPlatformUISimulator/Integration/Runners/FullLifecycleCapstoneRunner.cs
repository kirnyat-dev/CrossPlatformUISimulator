using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CrossPlatformUISimulator.Behavioral.ChainOfResponsibility;
using CrossPlatformUISimulator.Behavioral.Command;
using CrossPlatformUISimulator.Behavioral.Interpreter;
using CrossPlatformUISimulator.Behavioral.Iterator;
using CrossPlatformUISimulator.Behavioral.Mediator;
using CrossPlatformUISimulator.Behavioral.Memento;
using CrossPlatformUISimulator.Behavioral.Observer;
using CrossPlatformUISimulator.Behavioral.State;
using CrossPlatformUISimulator.Behavioral.Strategy;
using CrossPlatformUISimulator.Behavioral.TemplateMethod;
using CrossPlatformUISimulator.Behavioral.Visitor;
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
using CrossPlatformUISimulator.Structural.Facade;
using CrossPlatformUISimulator.Structural.Flyweight;
using CrossPlatformUISimulator.Structural.Proxy;

namespace CrossPlatformUISimulator.Integration.Runners;

public sealed class FullLifecycleCapstoneRunner
{
    public void Run()
    {
        Console.WriteLine("=== CrossPlatformUISimulator Capstone Runner ===\n");

        var telemetry = ApplicationTelemetrySingleton.Instance;
        telemetry.ResetForTesting();

        var themeFactory = new FluentThemeFactory();
        var widgetFactory = new StandardWidgetFactory();
        var flyweightFactory = new FlyweightFactory();

        IUISystemFacade facade = new UISystemFacade(themeFactory, widgetFactory, flyweightFactory, telemetry);

        var preset = new DialogPreset("MainWindow", new Size(1024, 768), ThemeType.Fluent,
            new[] { new DecoratorConfig("Border", null), new DecoratorConfig("Log", null) });

        var dialog = facade.CreateDialog(preset, ThemeType.Fluent);
        Console.WriteLine($"[Runner] Dialog created with ID: {dialog.Id}");

        var builder = new DialogBuilder();
        builder.SetTitle("Custom Dialog")
               .SetSize(new Size(800, 600))
               .AddChild(widgetFactory.CreateWidget(new WidgetConfig(WidgetType.Slider, "slider1", new Rectangle(50, 50, 200, 30))))
               .AddChild(widgetFactory.CreateWidget(new WidgetConfig(WidgetType.TextBox, "text1", new Rectangle(50, 100, 200, 30))));

        var customDialog = builder.Build();

        IUIComponent decoratedDialog = new BorderDecorator(customDialog, new Color(0, 255, 0));
        decoratedDialog = new RenderLogDecorator(decoratedDialog);
        decoratedDialog = new CachedRenderDecorator(decoratedDialog);

        Console.WriteLine("[Runner] Decorators applied.");

        var proxy = new VirtualProxy(decoratedDialog);
        Console.WriteLine($"[Runner] Proxy created. IsMaterialized: {proxy.IsMaterialized}");

        var stateManager = new StateManager(proxy, new NormalState());
        stateManager.TransitionTo(new LoadingState());
        stateManager.TransitionTo(new NormalState());
        stateManager.TransitionTo(new ErrorState("Network failure"));

        var observer = new TelemetryObserver(telemetry);
        var subject = new SafeObserverSubject();
        subject.Attach(observer);
        subject.Notify(proxy, new UIStateChangeData("State", "Normal", "Error", DateTime.UtcNow));

        var mediator = new EventDrivenMediator();
        var componentId = Guid.NewGuid();
        mediator.Subscribe(componentId, e => e.EventType == "Click", (comp, ev) =>
            Console.WriteLine($"[Mediator] Component {comp.Id} received click event."));

        var clickEvent = new UIEvent("Click", proxy.Id, null);
        mediator.Notify(clickEvent);

        var handlerChain = new ValidationHandler();
        handlerChain.SetNext(new ThrottlingHandler(TimeSpan.FromMilliseconds(50)))
                    .SetNext(new RoutingHandler(facade))
                    .SetNext(new FallbackHandler(telemetry));

        var event1 = new UIEvent("Move", proxy.Id, new { X = 100, Y = 200 });
        var event2 = new UIEvent("Click", proxy.Id, null);

        Console.WriteLine("\n[Runner] Processing event 1:");
        handlerChain.Handle(event1);

        Console.WriteLine("\n[Runner] Processing event 2:");
        handlerChain.Handle(event2);

        var commandManager = new CommandManager(telemetry);
        var moveCommand = new MoveComponentCommand(proxy, new Point(300, 400));
        var themeCommand = new ApplyThemeCommand(proxy, new StyleKey("Arial", 16, new ColorPalette(new Color(0, 0, 0), new Color(255, 255, 255), new Color(200, 200, 200))));

        commandManager.Execute(moveCommand);
        commandManager.Execute(themeCommand);

        Console.WriteLine("\n[Runner] Undo last command:");
        commandManager.Undo();

        var macro = new MacroCommand(new IUICommand[]
        {
            new MoveComponentCommand(proxy, new Point(500, 500)),
            new ApplyThemeCommand(proxy, new StyleKey("Times New Roman", 20, new ColorPalette(new Color(255,0,0), new Color(255,255,255), new Color(100,100,100))))
        });
        commandManager.Execute(macro);
        commandManager.Undo();

        var mementoManager = new UIMementoManager(10);
        if (proxy is IOriginator originator)
        {
            var memento = originator.CreateMemento();
            mementoManager.SaveCheckpoint("v1.0", memento);
            Console.WriteLine("[Runner] Checkpoint saved.");

            if (mementoManager.TryRestore("v1.0", out var restored))
            {
                originator.Restore(restored!);
                Console.WriteLine("[Runner] Checkpoint restored.");
            }
        }

        Console.WriteLine("\n[Runner] Depth-first traversal of dialog tree:");
        var iterator = new DepthFirstIterator(customDialog);
        while (iterator.MoveNext())
        {
            var comp = iterator.Current;
            Console.WriteLine($"  - {comp.Id} ({comp.GetType().Name})");
        }
        iterator.Dispose();

        Console.WriteLine("\n[Runner] DSL Interpreter:");
        var parser = new DslParser();
        var script = "SELECT <Button> WHERE Visible=true -> EXECUTE ApplyTheme('Fluent') -> SetPosition(10,20)";
        var expression = parser.Parse(script);
        var interpreterContext = new UIInterpreterContext(facade, commandManager, telemetry);
        expression.Interpret(interpreterContext);

        Console.WriteLine("\n[Runner] Layout strategies:");
        var layoutContext = new LayoutContext(10, 5, new Size(800, 600), 1.0f);
        var stackStrategy = new StackLayoutStrategy(Orientation.Vertical);
        var bounds = stackStrategy.CalculateBounds(customDialog, layoutContext);
        Console.WriteLine($"  Stack layout calculated {bounds.Count} bounds");

        var gridStrategy = new GridLayoutStrategy(3, 2);
        bounds = gridStrategy.CalculateBounds(customDialog, layoutContext);
        Console.WriteLine($"  Grid layout calculated {bounds.Count} bounds");

        Console.WriteLine("\n[Runner] Template Method lifecycle:");
        var lifecycle = new StandardComponentLifecycle();
        lifecycle.ExecuteLifecycle(new UIContext(null));

        var complexLifecycle = new ComplexContainerLifecycle();
        complexLifecycle.ExecuteLifecycle(new UIContext(null));

        Console.WriteLine("\n[Runner] Visitor metrics:");
        var visitor = new MetricsCollectorVisitor();
        visitor.Visit(customDialog);
        var report = visitor.GetReport();
        Console.WriteLine($"  Node count: {report.NodeCount}");
        Console.WriteLine($"  Render time: {report.RenderTimeMs:F2}ms");

        Console.WriteLine("\n[Runner] Accessibility tree:");
        var accessibilityVisitor = new AccessibilityTreeVisitor();
        accessibilityVisitor.Visit(customDialog);
        foreach (var node in accessibilityVisitor.GetTree())
            Console.WriteLine($"  - {node.Id} ({node.Role})");

        Console.WriteLine("\n[Runner] Dependency validation:");
        var validator = new DependencyValidatorVisitor();
        validator.Visit(customDialog);
        foreach (var violation in validator.GetViolations())
            Console.WriteLine($"  Violation: {violation.Message}");

        Console.WriteLine("\n[Runner] Adapter test:");
        var legacyEngine = new LegacyGraphicsEngine();
        IRenderingStrategy adapter = new LegacyEngineRenderingAdapter(legacyEngine);
        adapter.DrawBackground(new Rectangle(0, 0, 100, 100), new Color(255, 255, 255));

        Console.WriteLine("\n[Runner] Bridge strategies:");
        var raster = new RasterRenderingStrategy();
        raster.DrawText("Hello", new FontMetrics("Arial", 12), new Point(10, 10), new Color(0, 0, 0));

        var vector = new VectorRenderingStrategy();
        vector.DrawText("Hello", new FontMetrics("Arial", 12), new Point(10, 10), new Color(0, 0, 0));

        Console.WriteLine("\n[Runner] Final metrics:");
        facade.LogCurrentMetrics();

        Console.WriteLine("\n=== Capstone completed successfully ===");
    }
}