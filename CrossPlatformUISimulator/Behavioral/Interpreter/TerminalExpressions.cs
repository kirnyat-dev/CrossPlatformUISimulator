using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrossPlatformUISimulator.Behavioral.Interpreter;

public sealed record TypeSelectorExpression(string TypeName) : IExpression
{
    public void Interpret(UIInterpreterContext context)
    {
        context.SetCurrentSelector(this);
        Console.WriteLine($"[Interpreter] TypeSelector: {TypeName}");
    }
}

public sealed record PredicateExpression(string Key, string Value) : IExpression
{
    public void Interpret(UIInterpreterContext context)
    {
        context.SetCurrentPredicate(this);
        Console.WriteLine($"[Interpreter] Predicate: {Key} = {Value}");
    }
}

public sealed record ActionExpression(string ActionName, string[] Parameters) : IExpression
{
    public void Interpret(UIInterpreterContext context)
    {
        context.SetCurrentAction(this);
        Console.WriteLine($"[Interpreter] Action: {ActionName} with params {string.Join(", ", Parameters)}");
    }
}
