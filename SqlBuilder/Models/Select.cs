namespace SqlBuilder.Models
{
    public static class Select
    {
        public static SelectQuery From(Table table)
        {
            return new SelectQuery(table);
        }
    }
}
