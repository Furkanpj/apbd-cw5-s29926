using RoomReservationApp.Models;

namespace RoomReservationApp.Data;

public static class InMemoryData
{
    public static List<Room> Rooms { get; } = new()
    {
        new Room { Id = 1, Name = "Sala A1", BuildingCode = "A", Floor = 1, Capacity = 30, HasProjector = true, IsActive = true },
        new Room { Id = 2, Name = "Sala A2", BuildingCode = "A", Floor = 1, Capacity = 15, HasProjector = false, IsActive = true },
        new Room { Id = 3, Name = "Lab B1", BuildingCode = "B", Floor = 0, Capacity = 20, HasProjector = true, IsActive = true },
        new Room { Id = 4, Name = "Lab B2", BuildingCode = "B", Floor = 2, Capacity = 24, HasProjector = true, IsActive = false },
        new Room { Id = 5, Name = "Sala C1", BuildingCode = "C", Floor = 3, Capacity = 50, HasProjector = true, IsActive = true },
    };

    public static List<Reservation> Reservations { get; } = new()
    {
        new Reservation { Id = 1, RoomId = 1, OrganizerName = "Jan Kowalski", Topic = "Intro to REST", Date = new DateOnly(2026, 5, 10), StartTime = new TimeOnly(8, 0), EndTime = new TimeOnly(10, 0), Status = "confirmed" },
        new Reservation { Id = 2, RoomId = 1, OrganizerName = "Maria Nowak", Topic = "ASP.NET Workshop", Date = new DateOnly(2026, 5, 10), StartTime = new TimeOnly(11, 0), EndTime = new TimeOnly(13, 0), Status = "planned" },
        new Reservation { Id = 3, RoomId = 2, OrganizerName = "Piotr Wiśniewski", Topic = "Docker Basics", Date = new DateOnly(2026, 5, 12), StartTime = new TimeOnly(9, 0), EndTime = new TimeOnly(11, 30), Status = "confirmed" },
        new Reservation { Id = 4, RoomId = 3, OrganizerName = "Anna Kowalska", Topic = "HTTP and REST Workshop", Date = new DateOnly(2026, 5, 10), StartTime = new TimeOnly(10, 0), EndTime = new TimeOnly(12, 30), Status = "confirmed" },
        new Reservation { Id = 5, RoomId = 5, OrganizerName = "Tomasz Lewandowski", Topic = "Agile Standup", Date = new DateOnly(2026, 5, 15), StartTime = new TimeOnly(14, 0), EndTime = new TimeOnly(15, 0), Status = "planned" },
        new Reservation { Id = 6, RoomId = 5, OrganizerName = "Karolina Zając", Topic = "Code Review Session", Date = new DateOnly(2026, 5, 20), StartTime = new TimeOnly(10, 0), EndTime = new TimeOnly(12, 0), Status = "cancelled" },
    };

    private static int _nextRoomId = 6;
    private static int _nextReservationId = 7;

    public static int NextRoomId() => _nextRoomId++;
    public static int NextReservationId() => _nextReservationId++;
}
