namespace ConferenceBooking.API.DTOs
{
    public class CreateBookingDto
    {
        public int RoomId { get; set; }
        public DateTime StartTime { get; set; }
        public int DurationInHours { get; set; } // Тривалість у годинах
        public List<int> ServiceIds { get; set; } = new List<int>(); // Обрані послуги (наприклад, тільки Wi-Fi)
    }
}