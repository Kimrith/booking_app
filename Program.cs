using booking_app.Common.Behaviors;
using booking_app.Common.Database;
using booking_app.Common.Security;
using FluentValidation;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using System.Data;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);
var assembly = typeof(Program).Assembly;

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' was not found.");

builder.Services.AddScoped<IDbConnection>(_ => new SqlConnection(connectionString));
builder.Services.AddSingleton<SqlConnectionFactory>();
builder.Services.AddOpenApi();

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower;
    });

// Remove this if you only use SqlConnectionFactory / stored procedures and not EF Core
builder.Services.AddDbContext<BookingDbContext>(options =>
    options.UseSqlServer(connectionString)
        .UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking));

// Single auto-registration for all MediatR handlers + ValidationBehavior
builder.Services.AddMediatR(cfg =>
{
    cfg.RegisterServicesFromAssembly(assembly);
    cfg.AddOpenBehavior(typeof(ValidationBehavior<,>));
});

// Single auto-registration for all FluentValidation validators
builder.Services.AddValidatorsFromAssembly(assembly);

// JWT authentication, password hashing and token service
builder.Services.AddAuthModule(builder.Configuration);

var app = builder.Build();
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference(options => options.WithTitle("Booking API"));
}

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.Run();