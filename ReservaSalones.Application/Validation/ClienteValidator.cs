using System.Threading.Tasks;
using ReservaSalones.Application.DTOs;

namespace ReservaSalones.Application.Validation
{
    public class ClienteValidator : IReservaValidator
    {
        const string ErrorClienteNoSeleccionado = "Debe seleccionar un cliente.";

        /// <summary>
        /// Esta es una función que valida si el cliente
        /// claramente deberia hacerse la valicion contra la base de datos pero como los metodos no estan
        /// implementedos se aplico asi
        /// </summary>
        /// <param name="dto"></param>
        /// <returns>Retorna una tupla con un Bool y un String</returns>
        public Task<(bool IsValid, string? Error)> ValidateAsync(ReservaCreateDto dto)
        {
            return Task.FromResult(
                dto.IdCliente == 0 ? (false, ErrorClienteNoSeleccionado) : (true, null)
            );
        }
    }
}