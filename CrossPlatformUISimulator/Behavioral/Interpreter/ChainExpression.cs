namespace CrossPlatformUISimulator.Behavioral.Interpreter;

public sealed class ChainExpression : IExpression
{
    private readonly List<IExpression> _expressions = new();

    public ChainExpression(IEnumerable<IExpression> expressions)
    {
        _expressions.AddRange(expressions ?? throw new ArgumentNullException(nameof(expressions)));
    }

    public void Interpret(UIInterpreterContext context)
    {
        Console.WriteLine($"[Interpreter] Executing chain of {_expressions.Count} expressions...");
        foreach (var expr in _expressions)
            expr.Interpret(context);
    }
}
