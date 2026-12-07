using EFCore_02.Data;
using EFCore_02.Models;

using Microsoft.EntityFrameworkCore;

using var db = new EventHubContext();

db.Database.Migrate();                        
Console.WriteLine("Database is ready.\n");

if (!db.Organizers.Any())
{
    var organizer = new Organizer
    {
        Name = "Ahmed Hassan",
        CompanyName = "Nile Events",
        IsVerified = true,
        Profile = new OrganizerProfile
        {
            Biography = "We organize tech meetups and conferences.",
            WebsiteUrl = "https://nileevents.example.com",
            LogoUrl = "logos/nile-events.png"
        }
    };
    organizer.Events.Add(new Event
    {
        Title = "Cairo .NET Meetup",
        Description = "An evening of talks about .NET and EF Core.",
        StartDate = new DateTime(2027, 1, 20, 18, 0, 0),
        EndDate = new DateTime(2027, 1, 20, 21, 0, 0),
        MaxAttendees = 150
    });
    db.Organizers.Add(organizer);

    db.Attendees.Add(new Attendee
    {
        FullName = "Mona Ali",
        Email = "mona.ali@example.com",
        Street = "12 Tahrir St",
        City = "Cairo",
        Country = "Egypt",
        PostalCode = "11511",
        Badge = new Badge
        {
            BadgeNumber = "B-0001",
            IssuedDate = DateTime.Today,
            Tier = BadgeTier.VIP
        }
    });

    db.SaveChanges();
}

var org = db.Organizers.Include(o => o.Profile).Include(o => o.Events).First();
Console.WriteLine($"Organizer: {org.Name} ({org.CompanyName}) verified={org.IsVerified}");
Console.WriteLine($"  Profile: {org.Profile?.WebsiteUrl}");
foreach (var ev in org.Events)
    Console.WriteLine($"  Event: {ev.Title}, max {ev.MaxAttendees}");

var att = db.Attendees.Include(a => a.Badge).First();
Console.WriteLine($"\nAttendee: {att.FullName} - {att.FullAddress}");
Console.WriteLine($"  Badge: {att.Badge?.BadgeNumber} / {att.Badge?.Tier} / {att.Badge?.IssuedDate:yyyy-MM-dd}\n");

PrintSchema(db);

static void PrintSchema(DbContext db)
{
    var conn = db.Database.GetDbConnection();
    conn.Open();
    using var cmd = conn.CreateCommand();
    cmd.CommandText = @"
        SELECT TABLE_NAME, COLUMN_NAME, DATA_TYPE,
               ISNULL(CAST(CHARACTER_MAXIMUM_LENGTH AS varchar(10)), '-') AS MaxLen,
               IS_NULLABLE
        FROM INFORMATION_SCHEMA.COLUMNS
        WHERE TABLE_NAME <> '__EFMigrationsHistory'
        ORDER BY TABLE_NAME, ORDINAL_POSITION";

    using var r = cmd.ExecuteReader();
    Console.WriteLine($"{"Table",-18}{"Column",-16}{"Type",-10}{"MaxLen",-8}Nullable");
    Console.WriteLine(new string('-', 60));
    while (r.Read())
        Console.WriteLine($"{r.GetString(0),-18}{r.GetString(1),-16}{r.GetString(2),-10}{r.GetString(3),-8}{r.GetString(4)}");
}
