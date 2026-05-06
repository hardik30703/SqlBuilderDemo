using System;
using SqlBuilder.Models;
using SqlBuilder.Schema;
using SqlBuilder.Rendering;

namespace SqlBuilderDemo
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== SQL Builder Demo ===");

            // Aliased tables
            var e = Events.Table.As("e");
            var ea = EventAttendee.Table.As("ea");
            var a = Attendee.Table.As("a");

            // Aliased columns
            var e_Id = new Column<object>(e, "Id");
            var e_Important = new Column<object>(e, "Important");

            var ea_EventId = new Column<object>(ea, "EventId");
            var ea_AttendeeId = new Column<object>(ea, "AttendeeId");

            var a_Id = new Column<object>(a, "Id");
            var a_Name = new Column<object>(a, "Name");

            // Query
            var query =
                Select.From(e)
                      .InnerJoin(
                          e,
                          ea,
                          e_Id.Equal(ea_EventId)
                      )
                      .InnerJoin(
                          ea,
                          a,
                          ea_AttendeeId.Equal(a_Id)
                      )
                      .Where(
                          a_Name.Equal("bob")
                                .Or(e_Important.Equal(1))
                      )
                      .Select(
                          e_Id,
                          a_Name
                      );

            // Render SQL
            var sql = SqlRenderer.ToSql(query);

            Console.WriteLine();
            Console.WriteLine("Generated SQL:");
            Console.WriteLine(sql);

            Console.WriteLine();
            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
    }
}
