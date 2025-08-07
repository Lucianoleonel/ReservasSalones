using ReservaSalones.Application.DTOs;

namespace ReservaSalones.Application.Validation
{

    public class HorarioValidator : IReservaValidator
    {
        const string ErrorHorarioFueraDeRango = "Horario fuera de rango (9:00-18:00)";
        
        /// <summary>
        /// Función para validar el horario de una reserva.
        /// </summary>
        /// <param name="dto"></param>
        /// <returns>Retorna una Task de Tupla con un bool y un string</returns>
        public Task<(bool IsValid, string? Error)> ValidateAsync(ReservaCreateDto dto)
        {
            if (dto.HoraInicio < TimeSpan.FromHours(9) || dto.HoraFin > TimeSpan.FromHours(18))
                return Task.FromResult((false, ErrorHorarioFueraDeRango));

            return Task.FromResult((true, (string?)null));
        }
    }
}
