using System.ComponentModel.DataAnnotations;

namespace ReservaSalones.Domain.Entities;

public class Salon
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Nombre { get; set; } = string.Empty;
    public int Capacidad { get; set; }
    public string? Descripcion { get; set; }
    public bool Activo { get; set; }

    public ICollection<Reserva> Reservas { get; set; } = new List<Reserva>();
}