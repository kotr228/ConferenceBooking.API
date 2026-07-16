using ConferenceBooking.API.Data;
using ConferenceBooking.API.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Реєструємо AppDbContext для роботи з базою даних SQLite
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// Реєстрація бізнес-сервісів
builder.Services.AddScoped<IPricingService, PricingService>();

// Додаємо підтримку контролерів (для нашого API)
builder.Services.AddControllers();

// Додаємо Swagger для документації
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Налаштовуємо пайплайн запитів (Middleware)
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();