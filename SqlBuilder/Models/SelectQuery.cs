using System.Collections.Generic;

namespace SqlBuilder.Models
{
    public class SelectQuery
    {
        public Table FromTable { get; }
        public List<Join> Joins { get; } = new List<Join>();
        public List<Column<object>> SelectedColumns { get; } = new List<Column<object>>();
        public Condition WhereCondition { get; private set; }

        public SelectQuery(Table from)
        {
            FromTable = from;
        }

        public SelectQuery Select(params Column<object>[] columns)
        {
            SelectedColumns.AddRange(columns);
            return this;
        }

        public SelectQuery Where(Condition condition)
        {
            WhereCondition = condition;
            return this;
        }

        public SelectQuery InnerJoin(Table from, Table to, Condition on)
        {
            Joins.Add(new Join(JoinType.Inner, from, to, on));
            return this;
        }

        public SelectQuery LeftJoin(Table from, Table to, Condition on)
        {
            Joins.Add(new Join(JoinType.LeftOuter, from, to, on));
            return this;
        }
    }
}
