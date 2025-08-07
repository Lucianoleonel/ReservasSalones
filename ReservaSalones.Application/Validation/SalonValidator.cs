using System.Threading.Tasks;
using ReservaSalones.Application.DTOs;

namespace ReservaSalones.Application.Validation
{
    // Validación de Salón
    public class SalonValidator : IReservaValidator
    {   
        const string ErrorSalonNoSeleccionado = "Debe seleccionar un salón.";

        /// <summary>
        /// Esta es una función que valida si el salon
        /// claramente deberia hacerse la valicion contra la base de datos pero como los metodos no estan
        /// implementedos se aplico asi
        /// </summary>
        /// <param name="dto"></param>
        /// <returns>Retorna una tupla con un Bool y un String</returns>
        public Task<(bool IsValid, string? Error)> ValidateAsync(ReservaCreateDto dto)
        {
            return Task.FromResult(
                dto.SalonId == 0 ? (false, ErrorSalonNoSeleccionado) : (true, null)
            );
        }
    }
}