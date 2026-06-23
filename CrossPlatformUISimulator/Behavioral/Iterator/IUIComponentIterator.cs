using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CrossPlatformUISimulator.Common.Interfaces;

namespace CrossPlatformUISimulator.Behavioral.Iterator;

public interface IUIComponentIterator : IEnumerator<IUIComponent>
{
    // Наследует IEnumerator<T>
}
