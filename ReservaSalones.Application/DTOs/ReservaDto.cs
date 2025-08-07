using ReservaSalones.Domain.Entities;

namespace ReservaSalones.Application.DTOs;

public class ReservaDto
{
    public int Id { get; set; }
    public int SalonId { get; set; }
    public string SalonNombre { get; set; } = string.Empty;
    public DateTime Fecha { get; set; }
    public TimeSpan HoraInicio { get; set; }
    public TimeSpan HoraFin { get; set; }
    public int ClienteId { get; set; }
    public string NombreCliente { get; set; }

    public ReservaDto() { }

    public ReservaDto(Reserva reserva)
    {
        Id = reserva.Id;
        SalonId = reserva.SalonId;
        SalonNombre = reserva.Salon?.Nombre ?? string.Empty;
        Fecha = reserva.Fecha;
        HoraInicio = reserva.HoraInicio;
        HoraFin = reserva.HoraFin;
        ClienteId = reserva.ClienteId;
        NombreCliente = reserva.Clientes?.Nombre;
    }
}