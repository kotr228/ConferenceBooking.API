using ConferenceBooking.API.Data;
using ConferenceBooking.API.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ConferenceBooking.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AnalyticsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AnalyticsController(AppDbContext context)
        {
            _context = context;
        }

        // Отримання звіту про доходи та популярність залів
        [HttpGet("revenue-report")]
        public async Task<IActionResult> GetRevenueReport([FromQuery] DateTime? startDate, [FromQuery] DateTime? endDate)
        {
            // 1. Починаємо формувати запит до бази
            var query = _context.Bookings.Include(b => b.Room).AsQueryable();

            // 2. Якщо передано дати, фільтруємо бронювання
            if (startDate.HasValue)
            {
                query = query.Where(b => b.StartTime >= startDate.Value);
            }
            if (endDate.HasValue)
            {
                query = query.Where(b => b.EndTime <= endDate.Value);
            }

            var bookings = await query.ToListAsync();

            // 3. Групуємо дані по кожному залу за допомогою LINQ
            var roomStats = bookings
                .GroupBy(b => b.Room.Name)
                .Select(g => new RoomAnalyticsDto
                {
                    RoomName = g.Key,
                    BookingsCount = g.Count(),
                    TotalRevenue = g.Sum(b => b.TotalPrice)
                })
                // Сортуємо від найприбутковішого до найменш прибутковішого
                .OrderByDescending(r => r.TotalRevenue)
                .ToList();

            // 4. Формуємо загальний звіт
            var report = new AnalyticsSummaryDto
            {
                TotalOverallRevenue = roomStats.Sum(r => r.TotalRevenue),
                TotalOverallBookings = roomStats.Sum(r => r.BookingsCount),
                RoomStats = roomStats
            };

            return Ok(report);
        }
    }
}