namespace ConferenceBooking.API.Data.Entities
{
    public class Room
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Capacity { get; set; }
        public decimal BasePricePerHour { get; set; }

        // Навігаційні властивості
        public ICollection<Service> AvailableServices { get; set; } = new List<Service>();
        public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    }
}