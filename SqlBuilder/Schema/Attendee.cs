using SqlBuilder.Models;

namespace SqlBuilder.Schema
{
    public static class Attendee
    {
        public static readonly Table Table = new Table("Attendee");

        public static readonly Column<object> Id = new Column<object>(Table, "Id");
        public static readonly Column<object> Name = new Column<object>(Table, "Name");
    }
}
