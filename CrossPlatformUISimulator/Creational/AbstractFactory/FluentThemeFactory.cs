using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrossPlatformUISimulator.Creational.AbstractFactory;

public sealed partial class FluentThemeFactory : IThemeFactory
{
    public IButton CreateButton()
    {
        return new FluentButton();
    }

    public ICheckBox CreateCheckBox()
    {
        return new FluentCheckBox();
    }

    public IDialogRenderer CreateDialogRenderer()
    {
        return new FluentDialogRenderer();
    }

    public IFontEngine CreateFontEngine()
    {
        return new FluentFontEngine();
    }
}