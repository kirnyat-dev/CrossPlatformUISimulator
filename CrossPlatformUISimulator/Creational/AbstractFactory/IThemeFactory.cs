using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrossPlatformUISimulator.Creational.AbstractFactory;

public interface IThemeFactory
{
    IButton CreateButton();
    ICheckBox CreateCheckBox();
    IDialogRenderer CreateDialogRenderer();
    IFontEngine CreateFontEngine();
}
