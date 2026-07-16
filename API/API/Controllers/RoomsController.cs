using ConferenceBooking.API.Data;
using ConferenceBooking.API.Data.Entities;
using ConferenceBooking.API.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ConferenceBooking.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RoomsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public RoomsController(AppDbContext context)
        {
            _context = context;
        }

        // 1. Додавання конференц-залу
        [HttpPost]
        public async Task<IActionResult> CreateRoom([FromBody] CreateRoomDto request)
        {
            var room = new Room
            {
                Name = request.Name,
                Capacity = request.Capacity,
                BasePricePerHour = request.BasePricePerHour
            };

            if (request.ServiceIds != null && request.ServiceIds.Any())
            {
                var services = await _context.Services
                    .Where(s => request.ServiceIds.Contains(s.Id))
                    .ToListAsync();
                room.AvailableServices = services;
            }

            _context.Rooms.Add(room);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetRoomById), new { id = room.Id }, new { Message = "Зал успішно створено", RoomId = room.Id });
        }

        // 2. Редагування інформації про зал
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateRoom(int id, [FromBody] UpdateRoomDto request)
        {
            var room = await _context.Rooms
                .Include(r => r.AvailableServices)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (room == null) return NotFound("Зал не знайдено");

            if (request.Name != null) room.Name = request.Name;
            if (request.Capacity.HasValue) room.Capacity = request.Capacity.Value;
            if (request.BasePricePerHour.HasValue) room.BasePricePerHour = request.BasePricePerHour.Value;

            // Оновлення списку послуг (якщо передано)
            if (request.ServiceIds != null)
            {
                room.AvailableServices.Clear();
                var newServices = await _context.Services
                    .Where(s => request.ServiceIds.Contains(s.Id))
                    .ToListAsync();

                foreach (var service in newServices)
                {
                    room.AvailableServices.Add(service);
                }
            }

            await _context.SaveChangesAsync();
            return Ok(new { Message = "Інформацію про зал успішно оновлено" });
        }

        // 3. Видалення конференц-залу
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteRoom(int id)
        {
            var room = await _context.Rooms.FindAsync(id);
            if (room == null) return NotFound("Зал не знайдено");

            _context.Rooms.Remove(room);
            await _context.SaveChangesAsync();

            return Ok(new { Message = "Зал успішно видалено" });
        }

        // 4. Пошук доступних залів
        [HttpGet("available")]
        public async Task<IActionResult> GetAvailableRooms([FromQuery] SearchRoomsRequestDto request)
        {
            // Базова валідація
            if (request.StartTime < DateTime.Now)
            {
                return BadRequest(new { Message = "Неможливо шукати зали в минулому часі." });
            }

            if (request.StartTime >= request.EndTime)
            {
                return BadRequest(new { Message = "Час початку має бути раніше часу завершення." });
            }

            if (request.Capacity <= 0)
            {
                return BadRequest(new { Message = "Місткість повинна бути більше нуля." });
            }

            // Entity Framework: Фільтруємо зали
            var availableRooms = await _context.Rooms
                .Include(r => r.AvailableServices)
                // 1. Відсіюємо за місткістю
                .Where(r => r.Capacity >= request.Capacity)
                // 2. Відсіюємо ті, у яких Є бронювання, що перетинається з нашим часом
                .Where(r => !r.Bookings.Any(b => b.StartTime < request.EndTime && b.EndTime > request.StartTime))
                .ToListAsync();

            // Мапимо результат у DTO, щоб не віддавати сирі дані бази
            var response = availableRooms.Select(room => new RoomResponseDto
            {
                Id = room.Id,
                Name = room.Name,
                Capacity = room.Capacity,
                BasePricePerHour = room.BasePricePerHour,
                Services = room.AvailableServices.Select(s => s.Name).ToList()
            }).ToList();

            return Ok(response);
        }

        // Допоміжний метод для отримання залу за ID (використовується в CreateRoom)
        [HttpGet("{id}")]
        public async Task<IActionResult> GetRoomById(int id)
        {
            var room = await _context.Rooms
                .Include(r => r.AvailableServices)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (room == null) return NotFound();

            var response = new RoomResponseDto
            {
                Id = room.Id,
                Name = room.Name,
                Capacity = room.Capacity,
                BasePricePerHour = room.BasePricePerHour,
                Services = room.AvailableServices.Select(s => s.Name).ToList()
            };

            return Ok(response);
        }
    }
}