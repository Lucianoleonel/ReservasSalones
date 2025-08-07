using ReservaSalones.Application.DTOs;
using ReservaSalones.Application.Interfaces;
using ReservaSalones.Application.Validation;
using ReservaSalones.Domain.Entities;
using ReservaSalones.Infrastructure.Interfaces;

public class ReservaService : IReservaService
{
    private readonly IReservaRepository _reservaRepository;
    private readonly IEnumerable<IReservaValidator> _validators;

    public ReservaService(IReservaRepository reservaRepository, IEnumerable<IReservaValidator> validators)
    {
        _reservaRepository = reservaRepository;
        _validators = validators;
    }

    #region Firma de Metodos de IReservaService
    public async Task<(bool IsSuccess, ReservaDto? Value, string? Error)> CrearReservaAsync(ReservaCreateDto dto)
    {
        #region Validaciones
        var (isValid, error) = await EjecutarValidacionesAsync(dto);
        if (!isValid)
            return (false, null, error);
        #endregion

        Reserva reserva = MapReservaDesdeDto(dto);

        await _reservaRepository.AddAsync(reserva);

        return (true, new ReservaDto(reserva), null);
    }
    

    public async Task<IEnumerable<ReservaDto>> ListarReservasPorFechaAsync(DateTime fecha)
    {
        var reservas = await _reservaRepository.GetReservasPorFechaAsync(fecha);
        return reservas.Select(r => new ReservaDto(r));
    }

    /// <summary>
    /// Ejecuta todas las validaciones definidas en los validadores registrados que heredan 
    /// de IReservaValidator.En este caso, se ejecutan validaciones como SuperposicionValidator, HoraValidaValidator y ClienteSalonValidator.
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    private async Task<(bool IsValid, string? Error)> EjecutarValidacionesAsync(ReservaCreateDto dto)
    {
        foreach (var validator in _validators)
        {
            var (isValid, error) = await validator.ValidateAsync(dto);
            if (!isValid)
                return (false, error);
        }
        return (true, null);
    }
     
    #endregion

    #region Mappers que incluso tienen que ir en otro archivo

    /// <summary>
    /// Estos mapeos podrian ser reemplazados por AutoMapper o similar para simplificar el código.
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    private Reserva MapReservaDesdeDto(ReservaCreateDto dto)
    {
        return new Reserva
        {
            SalonId = dto.SalonId,
            Fecha = dto.Fecha,
            HoraInicio = dto.HoraInicio,
            HoraFin = dto.HoraFin,
            ClienteId = dto.IdCliente
        };
    }

    /// <summary>
    /// Estos mapeos podrian ser reemplazados por AutoMapper o similar para simplificar el código.
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    private Reserva MapReservaDesdeDto(ReservaDto dto)
    {
        return new Reserva
        {
            Id = dto.Id,
            SalonId = dto.SalonId,
            Fecha = dto.Fecha,
            HoraInicio = dto.HoraInicio,
            HoraFin = dto.HoraFin,
            ClienteId = dto.ClienteId,
        };
    }
    #endregion

    #region Metodos ICrud se agrego para Emular funcionalidad de ICrud<ReservaDto, int>

    public async Task<IEnumerable<ReservaDto>> GetAllAsync()
        => await _reservaRepository.GetAllAsync()
            .ContinueWith(task => task.Result.Select(r => new ReservaDto(r)).ToList());
    

    public async Task<ReservaDto?> GetByIdAsync(int id)
        => await _reservaRepository.GetByIdAsync(id)
            .ContinueWith(task => task.Result is not null ? new ReservaDto(task.Result) : null);
    
    public Task<(bool IsSuccess, ReservaDto? Value, string? Error)> CreateAsync(ReservaDto dto)
        => Task.FromResult<(bool IsSuccess, ReservaDto? Value, string? Error)>(
            (false, null, "Este método no debe ser utilizado. Use CrearReservaAsync para crear reservas."));
    

    public Task<(bool IsSuccess, ReservaDto? Value, string? Error)> UpdateAsync(ReservaDto dto)
        => _reservaRepository.UpdateAsync(MapReservaDesdeDto(dto))
            .ContinueWith(task => (task.Result.IsSuccess, task.Result.Value is not null ? new ReservaDto(task.Result.Value) : null, task.Result.Error));
     

    public async Task<bool> DeleteAsync(int id)
        => await _reservaRepository.DeleteAsync(id);
      

    #endregion

}