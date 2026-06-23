namespace CrossPlatformUISimulator.Behavioral.Interpreter;

public sealed partial class DslParser
{
    private sealed class CompositeExpression : IExpression
    {
        private readonly IExpression _select;
        private readonly IExpression _chain;

        public CompositeExpression(IExpression select, IExpression chain)
        {
            _select = select ?? throw new ArgumentNullException(nameof(select));
            _chain = chain ?? throw new ArgumentNullException(nameof(chain));
        }

        public void Interpret(UIInterpreterContext context)
        {
            _select.Interpret(context);
            _chain.Interpret(context);
        }
    }
}