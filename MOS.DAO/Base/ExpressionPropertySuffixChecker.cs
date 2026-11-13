using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

public class ExpressionPropertySuffixChecker : ExpressionVisitor
{
    private readonly string _suffix;
    private bool _found;
    public readonly static long NEGATIVE_ID = -1;

    private ExpressionPropertySuffixChecker(string suffix)
    {
        if (string.IsNullOrWhiteSpace(suffix))
            throw new ArgumentNullException(suffix);
         _found = false;
        _suffix = suffix;
       
    }

    public static bool HasPropertyWithSuffix<T>(Expression<Func<T, bool>> expression, string suffix)
    {
        var checker = new ExpressionPropertySuffixChecker(suffix);
        checker.Visit(expression);
        return checker._found;
    }

    public static bool AnyExpressionHasSuffix<T>(IEnumerable<Expression<Func<T, bool>>> expressions, string suffix)
    {
        return expressions.Any(expr => HasPropertyWithSuffix(expr, suffix));
    }

    public static bool AnyExpressionHasSuffix<T>(IEnumerable<Expression<Func<T, bool>>> expressions)
    {
        if (expressions.Any(expr => HasPropertyWithSuffix(expr, "ID")) || expressions.Any(expr => HasPropertyWithSuffix(expr, "IDs")) || expressions.Any(expr => HasPropertyWithSuffix(expr, "_EXACT")) || expressions.Any(expr => HasPropertyWithSuffix(expr, "_CODE")) || expressions.Any(expr => HasPropertyWithSuffix(expr, "_TIME")) || expressions.Any(expr => HasPropertyWithSuffix(expr, "_DATE")) || expressions.Any(expr => HasPropertyWithSuffix(expr, "_MONTH")))
        {
            return true;
        }
        return false;
    }

    protected override Expression VisitMember(MemberExpression node)
    {
        if (node.Member.Name != null && node.Member.Name.EndsWith(_suffix, StringComparison.OrdinalIgnoreCase))
        {
            _found = true;
        }
        return base.VisitMember(node);
    }
}
