using SqlBuilder.Models;

namespace SqlBuilder.Schema
{
    public static class Events
    {
        public static readonly Table Table = new Table("Events");

        public static readonly Column<object> Id = new Column<object>(Table, "Id");
        public static readonly Column<object> Name = new Column<object>(Table, "Name");
        public static readonly Column<object> Important = new Column<object>(Table, "Important");
    }
}
