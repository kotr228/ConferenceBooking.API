namespace ConferenceBooking.API.DTOs
{
    public class RoomAnalyticsDto
    {
        public string RoomName { get; set; } = string.Empty;
        public int BookingsCount { get; set; } // Кількість бронювань
        public decimal TotalRevenue { get; set; } // Загальний дохід з цього залу
    }
}