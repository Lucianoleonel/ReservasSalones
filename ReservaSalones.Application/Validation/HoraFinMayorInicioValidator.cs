using ReservaSalones.Application.DTOs;

namespace ReservaSalones.Application.Validation
{

    public class HoraFinMayorInicioValidator : IReservaValidator
    {
        const string ErrorHoraFinMenorOIgualHoraInicio = "La hora de fin debe ser mayor a la de inicio";

        /// <summary>
        /// Función para validar el horario de una reserva.
        /// </summary>
        /// <param name="dto"></param>
        /// <returns>Retorna una Task de Tupla con un bool y un string</returns>
        public Task<(bool IsValid, string? Error)> ValidateAsync(ReservaCreateDto dto)
        {            
            if (dto.HoraFin <= dto.HoraInicio)
                return Task.FromResult((false, ErrorHoraFinMenorOIgualHoraInicio));
            return Task.FromResult((true, (string?)null));
        }
    }
}
