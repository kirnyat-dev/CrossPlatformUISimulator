using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrossPlatformUISimulator.Behavioral.Observer;

public sealed record UIStateChangeData(string StateType, object? OldValue, object? NewValue, DateTime Timestamp);
