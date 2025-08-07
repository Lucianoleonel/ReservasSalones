using ReservaSalones.Application.Interfaces;
using ReservaSalones.Domain.Entities;

namespace ReservaSalones.Infrastructure.Interfaces;

public interface IReservaRepository : ICrud<Reserva, int>
{
    Task AddAsync(Reserva reserva);
    Task<List<Reserva>> GetReservasPorFechaAsync(DateTime fecha);
    Task<List<Reserva>> GetReservasPorFechaSalonAsync(DateTime fecha, int salonId);
    Task<bool> ExisteSuperposicion(Reserva dto);
}