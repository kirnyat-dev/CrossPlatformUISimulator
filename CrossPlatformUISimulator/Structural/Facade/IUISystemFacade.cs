using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CrossPlatformUISimulator.Common.Interfaces;
using CrossPlatformUISimulator.Common.Models;

namespace CrossPlatformUISimulator.Structural.Facade;

public interface IUISystemFacade
{
    IContainerComponent CreateDialog(DialogPreset preset, ThemeType theme);
    void ApplyGlobalTheme(ThemeType theme);
    void RenderAllToContext(IRenderingContext ctx);
    void LogCurrentMetrics();
}