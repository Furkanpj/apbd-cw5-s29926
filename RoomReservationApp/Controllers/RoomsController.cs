using Microsoft.AspNetCore.Mvc;
using RoomReservationApp.Data;
using RoomReservationApp.Models;

namespace RoomReservationApp.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RoomsController : ControllerBase
{
    [HttpGet]
    public ActionResult<IEnumerable<Room>> GetAll(
        [FromQuery] int? minCapacity,
        [FromQuery] bool? hasProjector,
        [FromQuery] bool? activeOnly)
    {
        var rooms = InMemoryData.Rooms.AsEnumerable();

        if (minCapacity.HasValue)
            rooms = rooms.Where(r => r.Capacity >= minCapacity.Value);

        if (hasProjector.HasValue)
            rooms = rooms.Where(r => r.HasProjector == hasProjector.Value);

        if (activeOnly.HasValue && activeOnly.Value)
            rooms = rooms.Where(r => r.IsActive);

        return Ok(rooms.ToList());
    }

    [HttpGet("{id}")]
    public ActionResult<Room> GetById(int id)
    {
        var room = InMemoryData.Rooms.FirstOrDefault(r => r.Id == id);
        if (room is null) return NotFound();
        return Ok(room);
    }

    [HttpGet("building/{buildingCode}")]
    public ActionResult<IEnumerable<Room>> GetByBuilding(string buildingCode)
    {
        var rooms = InMemoryData.Rooms.Where(r => r.BuildingCode == buildingCode).ToList();
        return Ok(rooms);
    }

    [HttpPost]
    public ActionResult<Room> Create([FromBody] Room room)
    {
        room.Id = InMemoryData.NextRoomId();
        InMemoryData.Rooms.Add(room);
        return CreatedAtAction(nameof(GetById), new { id = room.Id }, room);
    }

    [HttpPut("{id}")]
    public ActionResult<Room> Update(int id, [FromBody] Room updated)
    {
        var existing = InMemoryData.Rooms.FirstOrDefault(r => r.Id == id);
        if (existing is null) return NotFound();

        existing.Name = updated.Name;
        existing.BuildingCode = updated.BuildingCode;
        existing.Floor = updated.Floor;
        existing.Capacity = updated.Capacity;
        existing.HasProjector = updated.HasProjector;
        existing.IsActive = updated.IsActive;

        return Ok(existing);
    }

    [HttpDelete("{id}")]
    public ActionResult Delete(int id)
    {
        var room = InMemoryData.Rooms.FirstOrDefault(r => r.Id == id);
        if (room is null) return NotFound();

        var hasReservations = InMemoryData.Reservations.Any(res => res.RoomId == id);
        if (hasReservations)
            return Conflict("Cannot delete room with existing reservations.");

        InMemoryData.Rooms.Remove(room);
        return NoContent();
    }
}
