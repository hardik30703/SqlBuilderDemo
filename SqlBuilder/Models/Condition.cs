using System;

namespace SqlBuilder.Models
{
    public abstract class Condition
    {
        public Condition And(Condition other)
        {
            return new AndCondition(this, other);
        }

        public Condition Or(Condition other)
        {
            return new OrCondition(this, other);
        }
    }

    public class ComparisonCondition : Condition
    {
        public Column<object> Left { get; }
        public string Operator { get; }
        public object Right { get; }

        public ComparisonCondition(Column<object> left, string op, object right)
        {
            Left = left;
            Operator = op;
            Right = right;
        }
    }

    public class AndCondition : Condition
    {
        public Condition Left { get; }
        public Condition Right { get; }

        public AndCondition(Condition left, Condition right)
        {
            Left = left;
            Right = right;
        }
    }

    public class OrCondition : Condition
    {
        public Condition Left { get; }
        public Condition Right { get; }

        public OrCondition(Condition left, Condition right)
        {
            Left = left;
            Right = right;
        }
    }

    public static class ConditionExtensions
    {
        public static Condition Equal(this Column<object> column, object value)
        {
            return new ComparisonCondition(column, "=", value);
        }

        public static Condition Equal(this Column<object> left, Column<object> right)
        {
            return new ComparisonCondition(left, "=", right);
        }
    }
}
