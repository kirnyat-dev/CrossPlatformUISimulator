using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CrossPlatformUISimulator.Common.Interfaces;

namespace CrossPlatformUISimulator.Creational.AbstractFactory;

public interface IDialogRenderer
{
    void RenderDialog(IContainerComponent dialog);
}
