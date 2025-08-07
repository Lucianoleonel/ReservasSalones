using Microsoft.EntityFrameworkCore;
using ReservaSalones.Domain.Entities;
using ReservaSalones.Infrastructure.Data;
using ReservaSalones.Infrastructure.Interfaces;

namespace ReservaSalones.Infrastructure.Repositories;

public class ReservaRepository : IReservaRepository
{
    #region Constantes
    const string Ocurrio_un_error_Crear_La_Reserva = "Ocurrio un Error al crear la Reserva";
    const string Se_creo_la_reserva_exitosamente = "Se creo la Reserva exitosamente";
    const string Se_actualizo_la_Reserva_exitosamente = "Se actualizo la Reserva exitosamente";
    const string Ocurrio_un_error_actualizar_la_Reserva = "Ocurrio un Error al actualizar la Reserva";
    #endregion

    private readonly AppDbContext _context;

    public ReservaRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(Reserva reserva)
    {
        _context.Reservas.Add(reserva);
        await _context.SaveChangesAsync();
    }

    #region Implementacion Metodos IReservaRepository

    /// <summary>
    /// Obtiene las reservas para una fecha específica.
    /// </summary>
    /// <param name="fecha"></param>
    /// <returns>Devuelve un Task de Lista de Reservas</returns>
    public async Task<List<Reserva>> GetReservasPorFechaAsync(DateTime fecha)
    {
        return await _context.Reservas
            .Include(r => r.Salon)
            .Where(r => r.Fecha.Date == fecha.Date)
            .ToListAsync();
    }

    /// <summary>
    /// Obtiene las reservas de un salón específico para una fecha dada.
    /// </summary>
    /// <param name="fecha"></param>
    /// <param name="salonId"></param>
    /// <returns>Devuelve un Task de Lista de Reservas</returns>
    public async Task<List<Reserva>> GetReservasPorFechaSalonAsync(DateTime fecha, int salonId)
    {
        return await _context.Reservas
            .Where(r => r.Fecha.Date == fecha.Date && r.SalonId == salonId)
            .ToListAsync();
    }

    /// <summary>
    /// Coteja si existe superposición de horarios para una reserva en un salón específico.
    /// </summary>
    /// <param name="dto"></param>
    /// <returns>Retorna un Task tipo Booleano</returns>
    public async Task<bool> ExisteSuperposicion(Reserva dto)
    {
        return await _context.Reservas
            .AnyAsync(r => r.SalonId == dto.SalonId &&
                          r.Fecha == dto.Fecha &&
                          ((r.HoraInicio < dto.HoraFin && r.HoraFin > dto.HoraInicio)));
    }

    #endregion

    #region Implementacion Metodos ICrud

    public Task<IEnumerable<Reserva>> GetAllAsync()
    {
        throw new NotImplementedException();
    }

    public async Task<Reserva?> GetByIdAsync(int id) 
        => await _context.Reservas.Where(c => c.Id == id).FirstOrDefaultAsync();

    public async Task<(bool IsSuccess, Reserva? Value, string? Error)> CreateAsync(Reserva dto)
    {
        _context.Reservas.Add(dto);
        bool result = await _context.SaveChangesAsync() > 0;

        return (result, await GetByIdAsync(dto.Id), $"{(result ? Se_creo_la_reserva_exitosamente : Ocurrio_un_error_Crear_La_Reserva)}");

    }

    public async Task<(bool IsSuccess, Reserva? Value, string? Error)> UpdateAsync(Reserva dto)
    {
        bool result = await _context.SaveChangesAsync() > 0;

        return (result, await GetByIdAsync(dto.Id), $"({(result ? Se_actualizo_la_Reserva_exitosamente : Ocurrio_un_error_actualizar_la_Reserva)}");

    }

    public async Task<bool> DeleteAsync(int id)
    {
        _context.Reservas.Add(await GetByIdAsync(id));
        return await _context.SaveChangesAsync() > 0;
    }


    #endregion


}