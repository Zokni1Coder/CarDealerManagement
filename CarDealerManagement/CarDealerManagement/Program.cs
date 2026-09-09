using Entities;
using Entities.DTOs;
using Microsoft.EntityFrameworkCore;
using RepositoryContracts;
using Repositories;
using ServiceContracts;
using Services;

var builder = WebApplication.CreateBuilder(args);

// Register application services.
builder.Services.AddScoped<ICarService, CarService>();
builder.Services.AddScoped<ICustomerService, CustomerService>();
builder.Services.AddScoped<IReservationService, ReservationService>();

// Register repositories.
builder.Services.AddScoped<ICarRepository, CarRepository>();
builder.Services.AddScoped<ICustomerRepository, CustomerRepository>();
builder.Services.AddScoped<IReservationRepository, ReservationRepository>();

// Register MVC controllers.
builder.Services.AddControllersWithViews();

// Configure the database context.
builder.Services.AddDbContext<CarDealerDbContext>(
    options =>
    {
        options.UseSqlServer(
            builder.Configuration.GetValue<string>("ConnectionString"));
    });

var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseStaticFiles();
app.MapControllers();

app.Run();