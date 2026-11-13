using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.Base
{
    public static class PredicateBuilder
    {
        /// <summary>    
        /// Creates a predicate that evaluates to true.    
        /// </summary>    
        public static Expression<Func<T, bool>> True<T>() { return param => true; }

        /// <summary>    
        /// Creates a predicate that evaluates to false.    
        /// </summary>    
        public static Expression<Func<T, bool>> False<T>() { return param => false; }

        /// <summary>    
        /// Creates a predicate expression from the specified lambda expression.    
        /// </summary>    
        public static Expression<Func<T, bool>> Create<T>(Expression<Func<T, bool>> predicate) { return predicate; }

        /// <summary>    
        /// Combines the first predicate with the second using the logical "and".    
        /// </summary>    
        public static Expression<Func<T, bool>> And<T>(this Expression<Func<T, bool>> first, Expression<Func<T, bool>> second)
        {
            return first.Compose(second, Expression.AndAlso);
        }

        /// <summary>    
        /// Combines the first predicate with the second using the logical "or".    
        /// </summary>    
        public static Expression<Func<T, bool>> Or<T>(this Expression<Func<T, bool>> first, Expression<Func<T, bool>> second)
        {
            return first.Compose(second, Expression.OrElse);
        }

        /// <summary>    
        /// Negates the predicate.    
        /// </summary>    
        public static Expression<Func<T, bool>> Not<T>(this Expression<Func<T, bool>> expression)
        {
            var negated = Expression.Not(expression.Body);
            return Expression.Lambda<Func<T, bool>>(negated, expression.Parameters);
        }

        /// <summary>
        /// Tao dieu kien "cot bat dau bang mot trong cac tien to" duoi dang OR phang co bind.
        /// Khong dung list.Any(x => col.StartsWith(x)) vi EF sinh UNION ALL long N tang tu DUAL
        /// voi literal, Oracle hard parse rat lau (V_HIS_TREATMENT_1, 78 the BHYT ~ 44 giay/lan).
        /// Moi tien to la mot bien closure rieng -> EF sinh bind :p__linq__N.
        /// Cay OR duoc gop can bang de do sau ~log2(N), tranh tran stack khi dich bieu thuc.
        /// Danh sach rong (sau khi bo phan tu rong/trung) -> dieu kien false.
        /// </summary>
        public static Expression<Func<T, bool>> StartsWithAny<T>(Expression<Func<T, string>> selector, IEnumerable<string> prefixes)
        {
            Expression anyMatch = BuildStartsWithAnyBody(selector, prefixes);
            return Expression.Lambda<Func<T, bool>>(anyMatch ?? Expression.Constant(false), selector.Parameters);
        }

        /// <summary>
        /// Phu dinh cua StartsWithAny, giu dung ngu nghia cua code cu !list.Any(x => col.StartsWith(x)):
        /// ban ghi co cot NULL van duoc lay (NOT (NULL LIKE ...) trong Oracle la UNKNOWN nen phai them "cot IS NULL").
        /// Danh sach rong -> dieu kien true.
        /// </summary>
        public static Expression<Func<T, bool>> NotStartsWithAny<T>(Expression<Func<T, string>> selector, IEnumerable<string> prefixes)
        {
            Expression anyMatch = BuildStartsWithAnyBody(selector, prefixes);
            Expression body = anyMatch == null
                ? (Expression)Expression.Constant(true)
                : Expression.OrElse(Expression.Equal(selector.Body, Expression.Constant(null, typeof(string))), Expression.Not(anyMatch));
            return Expression.Lambda<Func<T, bool>>(body, selector.Parameters);
        }

        static Expression BuildStartsWithAnyBody<T>(Expression<Func<T, string>> selector, IEnumerable<string> prefixes)
        {
            List<Expression> conditions = new List<Expression>();
            if (prefixes != null)
            {
                System.Reflection.MethodInfo startsWith = typeof(string).GetMethod("StartsWith", new[] { typeof(string) });
                foreach (string prefix in prefixes.Where(o => !String.IsNullOrEmpty(o)).Distinct())
                {
                    string value = prefix;//bien rieng de EF tao tham so bind thay vi literal
                    Expression<Func<string>> valueExpr = () => value;
                    conditions.Add(Expression.Call(selector.Body, startsWith, valueExpr.Body));
                }
            }
            return conditions.Count > 0 ? CombineOrBalanced(conditions, 0, conditions.Count) : null;
        }

        static Expression CombineOrBalanced(List<Expression> conditions, int start, int count)
        {
            if (count == 1)
            {
                return conditions[start];
            }
            int half = count / 2;
            return Expression.OrElse(CombineOrBalanced(conditions, start, half), CombineOrBalanced(conditions, start + half, count - half));
        }

        /// <summary>    
        /// Combines the first expression with the second using the specified merge function.    
        /// </summary>    
        static Expression<T> Compose<T>(this Expression<T> first, Expression<T> second, Func<Expression, Expression, Expression> merge)
        {
            // zip parameters (map from parameters of second to parameters of first)    
            var map = first.Parameters
                .Select((f, i) => new { f, s = second.Parameters[i] })
                .ToDictionary(p => p.s, p => p.f);

            // replace parameters in the second lambda expression with the parameters in the first    
            var secondBody = ParameterRebinder.ReplaceParameters(map, second.Body);

            // create a merged lambda expression with parameters from the first expression    
            return Expression.Lambda<T>(merge(first.Body, secondBody), first.Parameters);
        }

        class ParameterRebinder : ExpressionVisitor
        {
            readonly Dictionary<ParameterExpression, ParameterExpression> map;

            ParameterRebinder(Dictionary<ParameterExpression, ParameterExpression> map)
            {
                this.map = map ?? new Dictionary<ParameterExpression, ParameterExpression>();
            }

            public static Expression ReplaceParameters(Dictionary<ParameterExpression, ParameterExpression> map, Expression exp)
            {
                return new ParameterRebinder(map).Visit(exp);
            }

            protected override Expression VisitParameter(ParameterExpression p)
            {
                ParameterExpression replacement;

                if (map.TryGetValue(p, out replacement))
                {
                    p = replacement;
                }

                return base.VisitParameter(p);
            }
        }
    }    
}
