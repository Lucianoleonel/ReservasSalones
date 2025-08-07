using ReservaSalones.Application.DTOs;
using ReservaSalones.Domain.Entities;
using ReservaSalones.Infrastructure.Interfaces;

namespace ReservaSalones.Application.Validation
{
    /*
        El patrón Chain of Responsibility para abstraer y desacoplar la lógica de validación en el método CrearReservaAsync de ReservaService.
        Este patrón te permite encadenar validadores independientes, cada uno responsable de una regla de negocio, haciendo el código más limpio, extensible y testeable. 
    */
    public class SuperposicionValidator : IReservaValidator
    {
        const string ErrorMessage = "Conflicto de horario o no hay 30 minutos de acondicionamiento";

        private readonly IReservaRepository _reservaRepository;

        public SuperposicionValidator(IReservaRepository reservaRepository)
        {
            _reservaRepository = reservaRepository;
        }

        public async Task<(bool IsValid, string? Error)> ValidateAsync(ReservaCreateDto dto)
        {
            List<Reserva> reservas = await _reservaRepository.GetReservasPorFechaSalonAsync(dto.Fecha, dto.SalonId);
            foreach (Reserva r in reservas)
            {
                if (!(dto.HoraFin.Add(TimeSpan.FromMinutes(30)) <= r.HoraInicio ||
                      dto.HoraInicio >= r.HoraFin.Add(TimeSpan.FromMinutes(30))))
                {
                    return (false, ErrorMessage);
                }
            }
            return (true, null);
        }
    }
}
