using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.RegularExpressions;

namespace CrossPlatformUISimulator.Behavioral.Interpreter;

public sealed partial class DslParser
{
    public IExpression Parse(string script)
    {
        if (string.IsNullOrWhiteSpace(script))
            throw new ParseException("Script is empty", 0);

        var parts = script.Split(new[] { "->" }, StringSplitOptions.TrimEntries);
        if (parts.Length < 2)
            throw new ParseException("Invalid script format. Expected 'SELECT ... -> EXECUTE ...'", 0);

        // Парсим SELECT часть
        var selectPart = parts[0].Trim();
        var selectMatch = Regex.Match(selectPart, @"SELECT\s+<(\w+)>\s*(WHERE\s+(\w+)=(.+))?");
        if (!selectMatch.Success)
            throw new ParseException("Invalid SELECT clause", 0);

        var typeName = selectMatch.Groups[1].Value;
        var hasWhere = selectMatch.Groups[2].Success;
        var key = hasWhere ? selectMatch.Groups[3].Value : null;
        var value = hasWhere ? selectMatch.Groups[4].Value.Trim('"', '\'') : null;

        var typeSelector = new TypeSelectorExpression(typeName);
        PredicateExpression? predicate = hasWhere ? new PredicateExpression(key!, value!) : null;
        var selectExpr = new SelectExpression(typeSelector, predicate);

        // Парсим цепочку действий
        var actionParts = new List<IExpression>();
        bool executeFound = false;

        for (int i = 1; i < parts.Length; i++)
        {
            var actionPart = parts[i].Trim();
            if (!executeFound)
            {
                if (!actionPart.StartsWith("EXECUTE "))
                    throw new ParseException($"Expected 'EXECUTE' in part: {actionPart}", i);
                var actionContent = actionPart.Substring("EXECUTE ".Length).Trim();
                var actionMatch = Regex.Match(actionContent, @"(\w+)\(([^)]*)\)");
                if (!actionMatch.Success)
                    throw new ParseException($"Invalid action format: {actionContent}", i);
                var actionName = actionMatch.Groups[1].Value;
                var parameters = actionMatch.Groups[2].Value.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
                var actionExpr = new ActionExpression(actionName, parameters);
                actionParts.Add(actionExpr);
                executeFound = true;
            }
            else
            {
                // Действие без "EXECUTE"
                var actionMatch = Regex.Match(actionPart, @"(\w+)\(([^)]*)\)");
                if (!actionMatch.Success)
                    throw new ParseException($"Invalid action format: {actionPart}", i);
                var actionName = actionMatch.Groups[1].Value;
                var parameters = actionMatch.Groups[2].Value.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
                var actionExpr = new ActionExpression(actionName, parameters);
                actionParts.Add(actionExpr);
            }
        }

        if (!executeFound)
            throw new ParseException("No EXECUTE found in command chain.", 0);

        IExpression chain = actionParts.Count == 1
            ? new ExecuteExpression((ActionExpression)actionParts[0])
            : new ChainExpression(actionParts);

        return new CompositeExpression(selectExpr, chain);
    }
}