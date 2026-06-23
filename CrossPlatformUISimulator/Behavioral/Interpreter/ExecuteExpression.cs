namespace CrossPlatformUISimulator.Behavioral.Interpreter;

public sealed class ExecuteExpression : IExpression
{
    private readonly ActionExpression _action;

    public ExecuteExpression(ActionExpression action)
    {
        _action = action ?? throw new ArgumentNullException(nameof(action));
    }

    public void Interpret(UIInterpreterContext context)
    {
        _action.Interpret(context);
        Console.WriteLine("[Interpreter] Executing action...");
        context.ExecuteAction();
    }
}
