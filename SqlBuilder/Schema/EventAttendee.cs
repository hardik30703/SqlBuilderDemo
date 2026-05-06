using SqlBuilder.Models;

namespace SqlBuilder.Schema
{
    public static class EventAttendee
    {
        public static readonly Table Table = new Table("EventAttendee");

        public static readonly Column<object> EventId = new Column<object>(Table, "EventId");
        public static readonly Column<object> AttendeeId = new Column<object>(Table, "AttendeeId");
    }
}
