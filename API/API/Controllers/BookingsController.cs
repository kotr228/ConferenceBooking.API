using ConferenceBooking.API.Data;
using ConferenceBooking.API.Data.Entities;
using ConferenceBooking.API.DTOs;
using ConferenceBooking.API.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ConferenceBooking.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BookingsController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IPricingService _pricingService;

        public BookingsController(AppDbContext context, IPricingService pricingService)
        {
            _context = context;
            _pricingService = pricingService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateBooking([FromBody] CreateBookingDto request)
        {
            // 1. Базова валідація
            if (request.DurationInHours <= 0)
                return BadRequest(new { Message = "Тривалість має бути мінімум 1 година." });

            if (request.StartTime < DateTime.Now)
                return BadRequest(new { Message = "Неможливо створити бронювання в минулому." });

            var endTime = request.StartTime.AddHours(request.DurationInHours);

            // 2. Перевірка залу та наявності в ньому потрібних послуг
            var room = await _context.Rooms
                .Include(r => r.AvailableServices)
                .FirstOrDefaultAsync(r => r.Id == request.RoomId);

            if (room == null)
                return NotFound(new { Message = "Зал не знайдено." });

            // 3. Перевірка на перетин часу (чи не зайнятий зал)
            var isBusy = await _context.Bookings.AnyAsync(b =>
                b.RoomId == request.RoomId &&
                b.StartTime < endTime &&
                b.EndTime > request.StartTime);

            if (isBusy)
                return Conflict(new { Message = "Зал вже заброньовано на обраний час." });

            // 4. Робота з послугами
            var selectedServices = new List<Service>();
            decimal servicesPrice = 0;

            if (request.ServiceIds.Any())
            {
                // Перевіряємо, чи всі запрошені послуги доступні в цьому залі
                var roomServiceIds = room.AvailableServices.Select(s => s.Id).ToList();
                var unavailableServices = request.ServiceIds.Except(roomServiceIds).ToList();

                if (unavailableServices.Any())
                {
                    return BadRequest(new { Message = "Деякі з обраних послуг недоступні для цього залу." });
                }

                selectedServices = room.AvailableServices
                    .Where(s => request.ServiceIds.Contains(s.Id))
                    .ToList();

                // Припускаємо, що ціна послуги вказана за все бронювання, а не по годинах
                servicesPrice = selectedServices.Sum(s => s.Price);
            }

            // 5. Розрахунок вартості самого залу
            var roomPrice = _pricingService.CalculateRentalPrice(room.BasePricePerHour, request.StartTime, endTime);
            var totalPrice = roomPrice + servicesPrice;

            // 6. Збереження в базу
            var booking = new Booking
            {
                RoomId = room.Id,
                StartTime = request.StartTime,
                EndTime = endTime,
                TotalPrice = totalPrice,
                SelectedServices = selectedServices
            };

            _context.Bookings.Add(booking);
            await _context.SaveChangesAsync();

            // 7. Формування чеку (Response)
            var response = new BookingResponseDto
            {
                BookingId = booking.Id,
                RoomName = room.Name,
                StartTime = booking.StartTime,
                EndTime = booking.EndTime,
                RoomPrice = roomPrice,
                ServicesPrice = servicesPrice,
                TotalPrice = totalPrice,
                AppliedServices = selectedServices.Select(s => s.Name).ToList()
            };

            return Ok(response);
        }
    }
}