namespace ConferenceBooking.API.DTOs
{
    public class CreateRoomDto
    {
        public string Name { get; set; } = string.Empty;
        public int Capacity { get; set; }
        public decimal BasePricePerHour { get; set; }
        public List<int> ServiceIds { get; set; } = new List<int>(); // ID послуг (Проєктор, Wi-Fi тощо)
    }
}