using ReservaSalones.Application.DTOs;

namespace ReservaSalones.Application.Interfaces;

public interface IReservaService : ICrud<ReservaDto, int>
{
    Task<(bool IsSuccess, ReservaDto? Value, string? Error)> CrearReservaAsync(ReservaCreateDto dto);
    Task<IEnumerable<ReservaDto>> ListarReservasPorFechaAsync(DateTime fecha);
}