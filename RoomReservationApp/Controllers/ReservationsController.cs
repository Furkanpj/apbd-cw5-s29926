using Microsoft.AspNetCore.Mvc;
using RoomReservationApp.Data;
using RoomReservationApp.Models;

namespace RoomReservationApp.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReservationsController : ControllerBase
{
    [HttpGet]
    public ActionResult<IEnumerable<Reservation>> GetAll(
        [FromQuery] DateOnly? date,
        [FromQuery] string? status,
        [FromQuery] int? roomId)
    {
        var reservations = InMemoryData.Reservations.AsEnumerable();

        if (date.HasValue)
            reservations = reservations.Where(r => r.Date == date.Value);

        if (!string.IsNullOrEmpty(status))
            reservations = reservations.Where(r => r.Status == status);

        if (roomId.HasValue)
            reservations = reservations.Where(r => r.RoomId == roomId.Value);

        return Ok(reservations.ToList());
    }

    [HttpGet("{id}")]
    public ActionResult<Reservation> GetById(int id)
    {
        var reservation = InMemoryData.Reservations.FirstOrDefault(r => r.Id == id);
        if (reservation is null) return NotFound();
        return Ok(reservation);
    }

    [HttpPost]
    public ActionResult<Reservation> Create([FromBody] Reservation reservation)
    {
        var room = InMemoryData.Rooms.FirstOrDefault(r => r.Id == reservation.RoomId);
        if (room is null)
            return NotFound("Room not found.");

        if (!room.IsActive)
            return BadRequest("Room is not active.");

        var overlaps = InMemoryData.Reservations.Any(r =>
            r.RoomId == reservation.RoomId &&
            r.Date == reservation.Date &&
            r.StartTime < reservation.EndTime &&
            reservation.StartTime < r.EndTime);

        if (overlaps)
            return Conflict("Reservation overlaps with an existing one for this room.");

        reservation.Id = InMemoryData.NextReservationId();
        InMemoryData.Reservations.Add(reservation);
        return CreatedAtAction(nameof(GetById), new { id = reservation.Id }, reservation);
    }

    [HttpPut("{id}")]
    public ActionResult<Reservation> Update(int id, [FromBody] Reservation updated)
    {
        var existing = InMemoryData.Reservations.FirstOrDefault(r => r.Id == id);
        if (existing is null) return NotFound();

        existing.RoomId = updated.RoomId;
        existing.OrganizerName = updated.OrganizerName;
        existing.Topic = updated.Topic;
        existing.Date = updated.Date;
        existing.StartTime = updated.StartTime;
        existing.EndTime = updated.EndTime;
        existing.Status = updated.Status;

        return Ok(existing);
    }

    [HttpDelete("{id}")]
    public ActionResult Delete(int id)
    {
        var reservation = InMemoryData.Reservations.FirstOrDefault(r => r.Id == id);
        if (reservation is null) return NotFound();

        InMemoryData.Reservations.Remove(reservation);
        return NoContent();
    }
}
