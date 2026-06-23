using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrossPlatformUISimulator.Creational.Prototype;

public static class PrototypeExtensions
{
    public static T DeepClone<T>(this T source) where T : class, IPrototype<T>
    {
        return source.Clone();
    }
}
