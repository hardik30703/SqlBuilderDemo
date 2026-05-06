namespace SqlBuilder.Models
{
    public class Column<T>
    {
        public Table Table { get; }
        public string Name { get; }

        public Column(Table table, string name)
        {
            Table = table;
            Name = name;
        }
    }
}
