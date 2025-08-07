using ReservaSalones.Domain.Entities;
using System.ComponentModel.DataAnnotations;

namespace ReservaSalones.Application.DTOs;

public class SalonDto
{
    public int id { get; set; }
    public string nombre { get; set; } = default!;
    public int capacidad { get; set; }
    public string descripcion { get; set; }
    public bool activo { get; set; }

    public SalonDto()
    {
            
    }

    public SalonDto(Salon salon)
    {
        id = salon.Id;    
        nombre = salon.Nombre ?? string.Empty;
        capacidad = salon.Capacidad;
        descripcion = salon.Descripcion ?? string.Empty;
        activo = salon.Activo;
    }

}

public class SalonConReservasDto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = default!; 
    public List<Reserva> Reservas { get; set; }
}