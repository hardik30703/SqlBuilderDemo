namespace SqlBuilder.Models
{
    public class Join
    {
        public JoinType Type { get; }
        public Table From { get; }
        public Table To { get; }
        public Condition OnCondition { get; }

        public Join(JoinType type, Table from, Table to, Condition on)
        {
            Type = type;
            From = from;
            To = to;
            OnCondition = on;
        }
    }
}
