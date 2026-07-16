namespace ConferenceBooking.API.Services
{
    public interface IPricingService
    {
        decimal CalculateRentalPrice(decimal basePricePerHour, DateTime startTime, DateTime endTime);
    }
}