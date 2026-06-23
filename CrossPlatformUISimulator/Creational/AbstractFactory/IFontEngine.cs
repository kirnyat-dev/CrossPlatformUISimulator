using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CrossPlatformUISimulator.Common.Models;

namespace CrossPlatformUISimulator.Creational.AbstractFactory;

public interface IFontEngine
{
    FontMetrics GetFontMetrics(string fontFamily, int size);
}