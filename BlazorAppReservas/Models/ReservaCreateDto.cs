namespace Reservas.Front.Models
{
    public class ReservaCreateDto
    {
        public int Id { get; set; }
        public int SalonId { get; set; }
        public DateTime Fecha { get; set; }
        public TimeSpan HoraInicio { get; set; }
        public TimeSpan HoraFin { get; set; }
        public int IdCliente { get; set; }
        public string NombreCliente { get; set; } = string.Empty;
    }
}