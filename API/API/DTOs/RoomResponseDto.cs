namespace ConferenceBooking.API.DTOs
{
    public class RoomResponseDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Capacity { get; set; }
        public decimal BasePricePerHour { get; set; }
        public List<string> Services { get; set; } = new List<string>(); // Повертаємо назви послуг, а не просто ID
    }
}