using ReservaSalones.Domain.Entities;

namespace ReservaSalones.Application.DTOs;

public class ClienteDto
{
    public int Id { get; set; }
    public string Nombre { get; set; }
    public string Telefono { get; set; }
    public string Email { get; set; }
    public List<Reserva> Reservas { get; set; }

    public ClienteDto(Cliente cliente)
    {
        Id = cliente.Id;    
        Nombre = cliente.Nombre ?? string.Empty;
        Telefono = cliente.Telefono ?? string.Empty;
        Email = cliente.Email ?? string.Empty;
        Reservas = cliente.Reservas ?? new List<Reserva>();
    }
}

public class CrearClienteDto
{
    public int Id { get; set; }
    public string Nombre { get; set; }
    public string Telefono { get; set; }
    public string Email { get; set; }

    public CrearClienteDto()
    {
        
    }

    public CrearClienteDto(Cliente cliente)
    {
        Id = cliente.Id;
        Nombre = cliente.Nombre ?? string.Empty;
        Telefono = cliente.Telefono ?? string.Empty;
        Email = cliente.Email ?? string.Empty;
    }
}