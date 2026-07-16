namespace ConferenceBooking.API.DTOs
{
    public class BookingResponseDto
    {
        public int BookingId { get; set; }
        public string RoomName { get; set; } = string.Empty;
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public decimal RoomPrice { get; set; }
        public decimal ServicesPrice { get; set; }
        public decimal TotalPrice { get; set; }
        public List<string> AppliedServices { get; set; } = new List<string>();
    }
}