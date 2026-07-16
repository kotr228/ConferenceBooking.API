using ConferenceBooking.API.Data.Entities;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;

namespace ConferenceBooking.API.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Room> Rooms { get; set; }
        public DbSet<Service> Services { get; set; }
        public DbSet<Booking> Bookings { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Seed Data - Початкові дані з ТЗ
            var projectorId = 1;
            var wifiId = 2;
            var soundId = 3;

            modelBuilder.Entity<Service>().HasData(
                new Service { Id = projectorId, Name = "Проєктор", Price = 500m },
                new Service { Id = wifiId, Name = "Wi-Fi", Price = 300m },
                new Service { Id = soundId, Name = "Звук", Price = 700m }
            );

            var roomAId = 1;
            var roomBId = 2;
            var roomCId = 3;

            modelBuilder.Entity<Room>().HasData(
                new Room { Id = roomAId, Name = "Зал А", Capacity = 50, BasePricePerHour = 2000m },
                new Room { Id = roomBId, Name = "Зал B", Capacity = 100, BasePricePerHour = 3500m },
                new Room { Id = roomCId, Name = "Зал C", Capacity = 30, BasePricePerHour = 1500m }
            );

            // Зв'язуємо зали та послуги через проміжну таблицю за замовчуванням
            // Оскільки HasData для Many-to-Many в EF Core вимагає ручного вказування проміжної таблиці, 
            // ми налаштуємо це на рівні Dictionary
            modelBuilder.Entity("RoomService").HasData(
                new { RoomsId = roomAId, AvailableServicesId = projectorId },
                new { RoomsId = roomAId, AvailableServicesId = wifiId },

                new { RoomsId = roomBId, AvailableServicesId = projectorId },
                new { RoomsId = roomBId, AvailableServicesId = wifiId },
                new { RoomsId = roomBId, AvailableServicesId = soundId },

                new { RoomsId = roomCId, AvailableServicesId = wifiId }
            );
        }
    }
}