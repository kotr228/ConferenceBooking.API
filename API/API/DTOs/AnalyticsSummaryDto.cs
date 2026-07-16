namespace ConferenceBooking.API.DTOs
{
    public class AnalyticsSummaryDto
    {
        public decimal TotalOverallRevenue { get; set; } // Дохід з усіх залів
        public int TotalOverallBookings { get; set; }
        public List<RoomAnalyticsDto> RoomStats { get; set; } = new List<RoomAnalyticsDto>();
    }
}