using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CrossPlatformUISimulator.Common.Interfaces;

namespace CrossPlatformUISimulator.Behavioral.State;

public interface IComponentState
{
    string StateName { get; }
    void Enter(IUIComponent context);
    void Exit(IUIComponent context);
    void HandleClick(IUIComponent context);
    void HandleRender(IUIComponent context, IRenderingContext ctx);
}
