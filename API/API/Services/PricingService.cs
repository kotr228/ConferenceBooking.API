namespace ConferenceBooking.API.Services
{
    public class PricingService : IPricingService
    {
        public decimal CalculateRentalPrice(decimal basePricePerHour, DateTime startTime, DateTime endTime)
        {
            decimal totalPrice = 0;

            // Йдемо циклом по кожній годині бронювання
            var currentTime = startTime;
            while (currentTime < endTime)
            {
                var hour = currentTime.Hour;
                decimal hourlyMultiplier = 1.0m; // Стандартний множник (базова ціна)

                if (hour >= 6 && hour < 9)
                {
                    hourlyMultiplier = 0.9m; // Ранкові години: знижка 10%
                }
                else if (hour >= 12 && hour < 14)
                {
                    hourlyMultiplier = 1.15m; // Пікові години: націнка 15%
                }
                else if (hour >= 18 && hour < 23)
                {
                    hourlyMultiplier = 0.8m; // Вечірні години: знижка 20%
                }
                // Всі інші години (включаючи 09:00-12:00 та 14:00-18:00) залишаються стандартними (1.0m)

                totalPrice += basePricePerHour * hourlyMultiplier;

                currentTime = currentTime.AddHours(1);
            }

            return totalPrice;
        }
    }
}