using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrossPlatformUISimulator.Creational.Prototype;

public interface IPrototype<out T> where T : class
{
    T Clone();
}
