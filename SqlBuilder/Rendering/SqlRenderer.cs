using System;
using System.Linq;
using System.Text;
using SqlBuilder.Models;

namespace SqlBuilder.Rendering
{
    public static class SqlRenderer
    {
        public static string ToSql(SelectQuery query)
        {
            var sb = new StringBuilder();

            // SELECT
            sb.Append("SELECT ");
            if (query.SelectedColumns.Count == 0)
            {
                sb.Append("*");
            }
            else
            {
                sb.Append(string.Join(", ",
                    query.SelectedColumns.Select(RenderColumn)));
            }

            // FROM
            sb.Append(" FROM ");
            sb.Append(RenderTable(query.FromTable));

            // JOINS
            foreach (var join in query.Joins)
            {
                sb.Append(join.Type == JoinType.Inner
                    ? " INNER JOIN "
                    : " LEFT OUTER JOIN ");

                sb.Append(RenderTable(join.To));
                sb.Append(" ON ");
                sb.Append(RenderCondition(join.OnCondition));
            }

            // WHERE
            if (query.WhereCondition != null)
            {
                sb.Append(" WHERE ");
                sb.Append(RenderCondition(query.WhereCondition));
            }

            return sb.ToString();
        }

        private static string RenderTable(Table table)
        {
            return table.Alias == null
                ? table.Name
                : $"{table.Name} {table.Alias}";
        }

        private static string RenderColumn(Column<object> col)
        {
            var alias = col.Table.Alias ?? col.Table.Name;
            return $"{alias}.{col.Name}";
        }

        private static string RenderCondition(Condition condition)
        {
            switch (condition)
            {
                case ComparisonCondition cmp:
                    if (cmp.Right is Column<object> col)
                    {
                        return $"{RenderColumn(cmp.Left)} {cmp.Operator} {RenderColumn(col)}";
                    }
                    else
                    {
                        return $"{RenderColumn(cmp.Left)} {cmp.Operator} {FormatValue(cmp.Right)}";
                    }

                case AndCondition and:
                    return $"({RenderCondition(and.Left)} AND {RenderCondition(and.Right)})";

                case OrCondition or:
                    return $"({RenderCondition(or.Left)} OR {RenderCondition(or.Right)})";

                default:
                    throw new Exception("Unknown condition type");
            }
        }


        private static string FormatValue(object value)
        {
            return value switch
            {
                string s => $"'{s}'",
                bool b => b ? "1" : "0",
                null => "NULL",
                _ => value.ToString()
            };
        }
    }
}
