using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Concurrent;

namespace CrossPlatformUISimulator.Creational.Singleton;

public sealed class ApplicationTelemetrySingleton : IApplicationTelemetry
{
    private static readonly Lazy<ApplicationTelemetrySingleton> _instance =
        new(() => new ApplicationTelemetrySingleton(), LazyThreadSafetyMode.ExecutionAndPublication);

    public static ApplicationTelemetrySingleton Instance => _instance.Value;

    private readonly ConcurrentDictionary<string, int> _counts = new();
    private GlobalUISettings _settings = new("Default", 100);

    private ApplicationTelemetrySingleton() { }

    public void LogOperation(string category, string action, TimeSpan duration, string? metadata = null)
    {
        var key = $"{category}:{action}";
        _counts.AddOrUpdate(key, 1, (_, v) => v + 1);
        Console.WriteLine($"[Telemetry] {category} | {action} | {duration.TotalMilliseconds:F2}ms | {metadata}");
    }

    public IReadOnlyDictionary<string, int> GetOperationCounts() => _counts;

    public GlobalUISettings GetCurrentSettings() => _settings;

    public void ResetForTesting()
    {
        _counts.Clear();
        _settings = new GlobalUISettings("Default", 100);
    }
}
