using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using ReservaSalones.Application.Interfaces;
using ReservaSalones.Application.Validation;
using ReservaSalones.Infrastructure.Data;
using ReservaSalones.Infrastructure.Interfaces;
using ReservaSalones.Infrastructure.Repositories;

#region Builder

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Registrar AppDbContext con EF Core SQL Server
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("ConnectionDB")));

#region IoC

builder.Services.AddScoped<IReservaService,ReservaService>();
builder.Services.AddScoped<IReservaRepository,ReservaRepository>();
/* Validaciones que se ejecutan en ReservaService */
builder.Services.AddScoped<IReservaValidator, HorarioValidator>();
builder.Services.AddScoped<IReservaValidator, ClienteValidator>();
builder.Services.AddScoped<IReservaValidator, SuperposicionValidator>();
builder.Services.AddScoped<IReservaValidator, ClienteValidator>();
builder.Services.AddScoped<IReservaValidator, SalonValidator>();
builder.Services.AddScoped<IReservaValidator, HoraFinMayorInicioValidator>();
#endregion


#endregion

#region App
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

#region Configuracion para iniciar aplicacion
app.UseStaticFiles(); 

#endregion

app.Run();

#endregion
