using System;
using System.Linq.Expressions;

namespace Reflection.Differentiation
{
    public class Algebra
    {
        public static Expression<Func<double, double>> Differentiate(Expression<Func<double, double>> func)
        {
            return Expression.Lambda<Func<double, double>>(
                DifferentiateExpression(func.Body),
                func.Parameters);
        }

        public static Expression DifferentiateExpression(Expression expression)
        {
            AlgebraVisitor visitor = new AlgebraVisitor();

            return visitor.Visit(expression);
        }
    }

    public class AlgebraVisitor : ExpressionVisitor
    {
        protected override Expression VisitConstant(ConstantExpression expression)
        {
            return Expression.Constant(0.0);
        }

        protected override Expression VisitParameter(ParameterExpression expression)
        {
            return Expression.Constant(1.0);
        }

        protected override Expression VisitMethodCall(MethodCallExpression expression)
        {
            Expression result = null;

            if (expression.Method.Name == "Cos")
            {
                 result = Expression.Multiply(
                   Expression.Negate(Expression.Call(
                           typeof(Math).GetMethod("Sin", new[] { typeof(double) }),
                           expression.Arguments)),
                   Algebra.DifferentiateExpression(expression.Arguments[0])
                   );
            }

            if (expression.Method.Name == "Sin")
            {
                result = Expression.Multiply(Expression.Call(
                        typeof(Math).GetMethod("Cos", new[] { typeof(double) }),
                        expression.Arguments),
                    Algebra.DifferentiateExpression(expression.Arguments[0])
                );
            }

            if (result == null)
                throw new ArgumentException($"I don't know how to diff {expression.Method.Name} method");

            return result;
        }

        protected override Expression VisitBinary(BinaryExpression expression)
        {
            ExpressionType operation = expression.NodeType;

            Expression result = null;

            if (operation == ExpressionType.Add)
            {
                result = Expression.Add(
                    Algebra.DifferentiateExpression(expression.Left),
                    Algebra.DifferentiateExpression(expression.Right)
               );
            }

            if (operation == ExpressionType.Multiply)
            {
                result = Expression.Add(
                    Expression.Multiply(expression.Left,
                       Algebra.DifferentiateExpression(expression.Right)),
                    Expression.Multiply(expression.Right,
                       Algebra.DifferentiateExpression(expression.Left)));
            }

            return result;
        }
    }
}
