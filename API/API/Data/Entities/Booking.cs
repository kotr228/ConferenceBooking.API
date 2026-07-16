namespace ConferenceBooking.API.Data.Entities
{
    public class Booking
    {
        public int Id { get; set; }

        public int RoomId { get; set; }
        public Room Room { get; set; } = null!; // Зв'язок один-до-багатьох (в одному залі багато бронювань)

        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }

        public decimal TotalPrice { get; set; } // Зафіксована ціна на момент бронювання

        public ICollection<Service> SelectedServices { get; set; } = new List<Service>();
    }
}