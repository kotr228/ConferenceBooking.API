namespace ConferenceBooking.API.DTOs
{
    public class SearchRoomsRequestDto
    {
        // Використовуємо DateTime, щоб передавати і дату, і час одним полем
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public int Capacity { get; set; }
    }
}