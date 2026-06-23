using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrossPlatformUISimulator.Behavioral.Interpreter;

public interface IExpression
{
    void Interpret(UIInterpreterContext context);
}
