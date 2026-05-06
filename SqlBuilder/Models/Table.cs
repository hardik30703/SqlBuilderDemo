namespace SqlBuilder.Models
{
    public class Table
    {
        public string Name { get; }
        public string Alias { get; }

        public Table(string name, string alias = null)
        {
            Name = name;
            Alias = alias;
        }

        public Table As(string alias)
        {
            return new Table(Name, alias);
        }
    }
}
