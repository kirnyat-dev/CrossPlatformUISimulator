using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrossPlatformUISimulator.Common.Models;

public sealed record UIEvent(
    string EventType,
    string TargetComponentId,
    object? Payload,
    DateTime Timestamp = default)
{
    public UIEvent(string eventType, string targetComponentId, object? payload)
        : this(eventType, targetComponentId, payload, DateTime.UtcNow) { }
}
