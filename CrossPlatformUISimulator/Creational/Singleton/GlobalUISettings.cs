using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrossPlatformUISimulator.Creational.Singleton;

public sealed record GlobalUISettings(string Theme, int MaxHistorySize);
