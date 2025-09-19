using MediatR;
using Microsoft.EntityFrameworkCore;
using OrderService.DataAccess;
using OrderServiceApi.Services;
/// <summary>
/// Точка входа приложения OrderService
/// </summary>
var builder = WebApplication.CreateBuilder(args);

// Конфигурация DbContext из переменной окружения или appsettings
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// Регистрируем KafkaProducerService
builder.Services.AddScoped<IKafkaProducerService, KafkaProducerService>();

// Проброс интерфейса IDbContext
builder.Services.AddScoped<IDbContext>(provider => provider.GetRequiredService<AppDbContext>());

// MediatR
builder.Services.AddMediatR(typeof(Program));

// Swagger и контроллеры
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();
// Включаем авторизацию (если требуется)
app.UseAuthorization();
// Регистрируем маршруты контроллеров
app.MapControllers();
// Запуск приложения
app.Run();
