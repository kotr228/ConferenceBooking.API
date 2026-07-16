namespace ConferenceBooking.API.DTOs
{
    public class UpdateRoomDto
    {
        public string? Name { get; set; }
        public int? Capacity { get; set; }
        public decimal? BasePricePerHour { get; set; }
        public List<int>? ServiceIds { get; set; } // Якщо передано список, він замінить поточні послуги
    }
}