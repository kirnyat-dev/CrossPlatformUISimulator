using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrossPlatformUISimulator.Behavioral.Interpreter;

public sealed class SelectExpression : IExpression
{
    private readonly TypeSelectorExpression _typeSelector;
    private readonly PredicateExpression? _predicate;

    public SelectExpression(TypeSelectorExpression typeSelector, PredicateExpression? predicate = null)
    {
        _typeSelector = typeSelector ?? throw new ArgumentNullException(nameof(typeSelector));
        _predicate = predicate;
    }

    public void Interpret(UIInterpreterContext context)
    {
        _typeSelector.Interpret(context);
        _predicate?.Interpret(context);

        // Выполняем обход дерева с фильтрацией
        Console.WriteLine("[Interpreter] Selecting components...");
        context.SelectComponents();
    }
}